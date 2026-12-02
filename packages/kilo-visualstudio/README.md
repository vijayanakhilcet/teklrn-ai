# Teklrn AI â€” Visual Studio Extension

A Visual Studio 2022 (17.x) extension that adds a **Teklrn AI Chat** tool window
powered by the [`teklrn`](../opencode) backend over HTTP + SSE.

## Features

- Chat tool window (**View â†’ Teklrn AI â†’ Open Chat**) with a streaming transcript.
- Connects to a running `kilo serve`, or spawns the binary itself.
- Streams assistant output live via the backend's global event (SSE) endpoint.
- Cancel an in-flight prompt.

## Prerequisites

- Visual Studio 2022 17.14+ (any edition), **with the "Visual Studio extension
  development" workload** installed.
- .NET 8 SDK.
- A `teklrn` binary (built from this repo or installed) for the backend.

## Build

```powershell
# from packages/teklrn-visualstudio
dotnet build TeklrnAI.VsExtension.sln -c Release
```

The build produces `TeklrnAI.VsExtension/bin/Release/TeklrnAI.VsExtension.vsix`.

## Run (experimental instance)

Press **F5** in Visual Studio with the solution open, or:

```powershell
# launch the experimental hive
& "$env:VISTADebug" /rootsuffix Exp
```

Then open the chat window from **View â†’ Teklrn AI â†’ Open Chat**.

## Install the VSIX

Double-click the `.vsix`, or:

```powershell
VSIXInstaller.exe TeklrnAI.VsExtension.vsix
```

## Configuration

The extension reads these environment variables (set them in the experimental
instance or your shell before launching VS):

| Variable | Purpose | Default |
|---|---|---|
| `TEKLN_BASE_URL` | Backend base URL | `http://127.0.0.1:4096` |
| `TEKLN_PASSWORD` | Basic-auth password (user `teklrn`) | none |
| `TEKLN_KILO_BIN` | Path to `teklrn` binary to spawn | none (connect only) |
| `TEKLN_PORT` | Port for a spawned server (`0` = OS-assigned) | `0` |

If `TEKLN_KILO_BIN` is set, the extension starts `kilo serve --port <port>
--hostname 127.0.0.1` and waits for the listen address. Otherwise it connects to
`TEKLN_BASE_URL`.

## Architecture

| File | Role |
|---|---|
| `Client/BackendClient.cs` | Process spawn, HTTP calls, SSE stream |
| `ToolWindow/ChatViewModel.cs` | Transcript state + event pump |
| `ToolWindow/ChatControl.xaml` | WPF chat surface |
| `ToolWindow/ChatToolWindow.cs` | Tool window registration |
| `OpenChatCommand.cs` | Menu command |
| `ExtensionEntrypoint.cs` | Extension entry point |

## Notes

- This is a fresh scaffold; the chat surface is intentionally minimal. The full
  VS Code feature set (agent manager, diffs, MCP, autocomplete) is not ported.
- Protocol details: see [`../../TESTING.md`](../../TESTING.md).