using TeklrnAI.VsExtension.Client;

namespace TeklrnAI.VsExtension;

/// <summary>
/// Lazily creates the shared backend client for the extension.
/// </summary>
internal static class ClientHost
{
    private static readonly Lazy<BackendClient> lazy = new(Create);

    public static BackendClient Client => lazy.Value;

    private static BackendClient Create()
    {
        var dir = System.ComponentModel.DesignerProperties.GetIsInDesignMode
            ? "" : Microsoft.VisualStudio.Shell.Environment.CurrentDirectory;

        var opts = new BackendOptions
        {
            BaseUrl = Environment.GetEnvironmentVariable("TEKLN_BASE_URL")
                ?? "http://127.0.0.1:4096",
            Password = Environment.GetEnvironmentVariable("TEKLN_PASSWORD"),
            Directory = string.IsNullOrEmpty(dir)
                ? Directory.GetCurrentDirectory() : dir,
            TeklrnBinaryPath = Environment.GetEnvironmentVariable("TEKLN_KILO_BIN"),
            Port = int.TryParse(
                Environment.GetEnvironmentVariable("TEKLN_PORT"), out var p)
                ? p : 0,
        };
        return new BackendClient(opts);
    }
}