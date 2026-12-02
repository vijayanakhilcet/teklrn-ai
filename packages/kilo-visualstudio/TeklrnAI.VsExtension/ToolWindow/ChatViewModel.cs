using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using TeklrnAI.VsExtension.Client;

namespace TeklrnAI.VsExtension.ToolWindow;

public enum Role { User, Assistant, System }

public sealed record ChatTurn(Role Role, string Text)
{
    public Role Role { get; init; } = Role;
    public string Text { get; init; } = Text;
}

/// <summary>
/// Drives the chat tool window: owns the backend client, the SSE pump,
/// and the observable transcript.
/// </summary>
public sealed class ChatViewModel : INotifyPropertyChanged
{
    private readonly BackendClient client;
    private readonly Dispatcher ui;
    private string? session;
    private CancellationTokenSource? pump;
    private bool busy;

    public ChatViewModel(BackendClient client)
    {
        this.client = client;
        ui = Dispatcher.CurrentDispatcher;
        Transcript = new ObservableCollection<ChatTurn>();
    }

    public ObservableCollection<ChatTurn> Transcript { get; }

    public bool Busy
    {
        get => busy;
        private set { busy = value; OnPropertyChanged(); }
    }

    public string Status
    {
        get => status;
        private set { status = value; OnPropertyChanged(); }
    }
    private string status = "Connecting...";

    /// <summary>Connect, create a session, and start the event pump.</summary>
    public async Task InitializeAsync()
    {
        try
        {
            await client.EnsureStartedAsync().ConfigureAwait(false);
            session = await client.CreateSessionAsync().ConfigureAwait(false);
            Status = "Ready";
            pump = CancellationTokenSource.CreateLinkedTokenSource(
                CancellationTokenSource.Token);
            _ = PumpAsync(pump.Token);
        }
        catch (Exception ex)
        {
            Status = "Connection failed";
            Append(Role.System, ex.Message);
        }
    }

    public async Task SendAsync(string text)
    {
        if (busy || string.IsNullOrWhiteSpace(text) || session is null)
            return;

        Append(Role.User, text);
        Busy = true;
        Status = "Thinking...";
        try
        {
            await client.SendAsync(session, text).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Append(Role.System, ex.Message);
            Busy = false;
            Status = "Error";
        }
    }

    public async Task CancelAsync()
    {
        if (session is null)
            return;
        try { await client.AbortAsync(session).ConfigureAwait(false); }
        catch (Exception ex) { Append(Role.System, ex.Message); }
        Busy = false;
        Status = "Ready";
    }

    private async Task PumpAsync(CancellationToken ct)
    {
        var partial = new StringBuilder();
        try
        {
            await foreach (var data in client.StreamEventsAsync(ct).ConfigureAwait(false))
            {
                using var doc = JsonDocument.Parse(data);
                var root = doc.RootElement;
                if (!root.TryGetProperty("payload", out var payload))
                    continue;
                var type = payload.TryGetProperty("type", out var t)
                    ? t.GetString() : null;

                switch (type)
                {
                    case "message.part.updated":
                        HandlePart(payload, ref partial);
                        break;
                    case "session.idle":
                        ui.Invoke(() => { Busy = false; Status = "Ready"; });
                        break;
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex)
        {
            ui.Invoke(() => Append(Role.System, ex.Message));
        }
    }

    private void HandlePart(JsonElement payload, ref StringBuilder partial)
    {
        if (!payload.TryGetProperty("properties", out var props))
            return;
        if (!props.TryGetProperty("part", out var part))
            return;
        var kind = part.TryGetProperty("type", out var k) ? k.GetString() : null;
        if (kind != "text")
            return;
        var text = part.TryGetProperty("text", out var tx) ? tx.GetString() : null;
        if (text is null)
            return;

        ui.Invoke(() =>
        {
            var last = Transcript.LastOrDefault();
            if (last is { Role: Role.Assistant })
            {
                Transcript.Remove(last);
                Transcript.Add(last with { Text = text });
            }
            else
            {
                Transcript.Add(new ChatTurn(Role.Assistant, text));
            }
        });
    }

    private void Append(Role role, string text) =>
        ui.Invoke(() => Transcript.Add(new ChatTurn(role, text)));

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}