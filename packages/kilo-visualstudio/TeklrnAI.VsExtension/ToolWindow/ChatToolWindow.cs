using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.ToolWindows;

namespace TeklrnAI.VsExtension.ToolWindow;

/// <summary>
/// Tool window that hosts the Teklrn AI chat surface.
/// </summary>
[VisualStudioContribution]
internal sealed class ChatToolWindow : ToolWindow
{
    public override string Title => "Teklrn AI Chat";

    public override object Content => new ChatControl(new ChatViewModel(ClientHost.Client));
}