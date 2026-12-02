using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace TeklrnAI.VsExtension.Client;

/// <summary>
/// Connection settings for the teklrn backend.
/// </summary>
public sealed record BackendOptions
{
    /// <summary>Base URL, e.g. http://127.0.0.1:4096.</summary>
    public string BaseUrl { get; init; } = "http://127.0.0.1:4096";

    /// <summary>Optional password for Basic auth (username is always "teklrn").</summary>
    public string? Password { get; init; }

    /// <summary>Working directory sent as x-teklrn-directory.</summary>
    public string Directory { get; init; } = Directory.GetCurrentDirectory();

    /// <summary>Path to the teklrn binary. When set, the client spawns it.</summary>
    public string? TeklrnBinaryPath { get; init; }

    /// <summary>Port the spawned server should listen on (0 = OS-assigned).</summary>
    public int Port { get; init; }
}

/// <summary>
/// Talks to a running (or spawned) teklrn backend over HTTP + SSE.
/// </summary>
public sealed class BackendClient : IAsyncDisposable
{
    private readonly BackendOptions options;
    private readonly HttpClient http;
    private Process? server;
    private bool ownsServer;

    public BackendClient(BackendOptions options)
    {
        this.options = options;
        http = new HttpClient { BaseAddress = new Uri(options.BaseUrl) };
        if (!string.IsNullOrEmpty(options.Password))
        {
            var raw = $"teklrn:{options.Password}";
            var b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", b64);
        }
    }

    public string Directory => options.Directory;

    /// <summary>Starts the backend if a binary path was provided.</summary>
    public async Task EnsureStartedAsync(CancellationToken ct = default)
    {
        if (options.TeklrnBinaryPath is not { } bin)
            return;

        var port = options.Port;
        var psi = new ProcessStartInfo
        {
            FileName = bin,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        psi.ArgumentList.Add("serve");
        psi.ArgumentList.Add("--port");
        psi.ArgumentList.Add(port.ToString());
        psi.ArgumentList.Add("--hostname");
        psi.ArgumentList.Add("127.0.0.1");

        server = Process.Start(psi);
        ownsServer = true;

        var url = await WaitForListenAsync(server, ct).ConfigureAwait(false);
        options = options with { BaseUrl = url };
        http.BaseAddress = new Uri(url);
    }

    private static async Task<string> WaitForListenAsync(Process proc, CancellationToken ct)
    {
        var sb = new StringBuilder();
        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < deadline)
        {
            var line = await proc.StandardOutput.ReadLineAsync(ct).ConfigureAwait(false);
            if (line is null)
                break;
            sb.AppendLine(line);
            var match = System.Text.RegularExpressions.Regex.Match(
                line, "listening on http://[^:]+:[0-9]+");
            if (match.Success)
                return match.Value.Replace("listening on ", "");
        }
        throw new InvalidOperationException(
            $"Backend did not report a listen address.\n{sb}");
    }

    /// <summary>POST /session â€” creates a new session, returns its id.</summary>
    public async Task<string> CreateSessionAsync(CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "session")
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json"),
        };
        req.Headers.Add("x-teklrn-directory", options.Directory);
        using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
        var body = await res.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("id").GetString()!;
    }

    /// <summary>POST /session/{id}/prompt_async â€” fire-and-forget a user message.</summary>
    public async Task SendAsync(string session, string text, CancellationToken ct = default)
    {
        var payload = new
        {
            parts = new[] { new { type = "text", text } },
        };
        var json = JsonSerializer.Serialize(payload);
        using var req = new HttpRequestMessage(
            HttpMethod.Post, $"session/{session}/prompt_async")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
        req.Headers.Add("x-teklrn-directory", options.Directory);
        using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
    }

    /// <summary>POST /session/{id}/abort â€” cancels the in-flight prompt.</summary>
    public async Task AbortAsync(string session, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(
            HttpMethod.Post, $"session/{session}/abort");
        req.Headers.Add("x-teklrn-directory", options.Directory);
        using var res = await http.SendAsync(req, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Streams global SSE events. Each event payload is delivered as a JSON string.
    /// </summary>
    public async IAsyncEnumerable<string> StreamEventsAsync(
        [System.Runtime.CompilerServicesEnumeratorCancellation] CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "global/event");
        req.Headers.Add("x-teklrn-directory", options.Directory);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

        using var res = await http.SendAsync(
            req, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        res.EnsureSuccessStatusCode();

        using var stream = await res.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync(ct).ConfigureAwait(false);
            if (line is null)
                break;
            if (!line.StartsWith("data:", StringComparison.Ordinal))
                continue;
            yield return line[5..].Trim();
        }
    }

    public async ValueTask DisposeAsync()
    {
        http.Dispose();
        if (ownsServer && server is { HasExited: false })
        {
            try { server.Kill(true); } catch (Exception) { }
            server.Dispose();
        }
    }
}