using Microsoft.VisualStudio.Extensibility;

namespace TeklrnAI.VsExtension;

/// <summary>
/// Extension entry point. Registers menu placement for the chat command.
/// </summary>
[VisualStudioContribution]
internal sealed class ExtensionEntrypoint : Extension
{
    public override ExtensionConfiguration Configuration => new()
    {
        DisplayName = "Teklrn AI Chat",
        Description = "AI coding chat powered by the Teklrn AI backend.",
    };

    public override void Initialize()
    {
        base.Initialize();
    }
}