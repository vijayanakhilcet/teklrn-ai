using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Commands;
using TeklrnAI.VsExtension.ToolWindow;

namespace TeklrnAI.VsExtension;

/// <summary>
/// Opens the Teklrn AI chat tool window.
/// </summary>
[VisualStudioContribution]
internal sealed class OpenChatCommand : Command
{
    public override CommandConfiguration Configuration => new("%TeklrnAI.VsExtension.OpenChatCommand.DisplayName%")
    {
        Icon = new(Image moniker: KnownMonikers.Chat, 16, 16),
    };

    public override async Task ExecuteCommandAsync(
        CommandContext context, CancellationToken ct)
    {
        var window = await context.Extensibility
            .ToolWindows()
            .ShowAsync<ChatToolWindow>(activate: true, ct);
        _ = window;
    }
}