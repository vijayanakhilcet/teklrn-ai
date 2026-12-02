# Dedicated Output Channel

**Priority:** P2

Agent Manager has its own output channel. No general "Teklrn AI" output channel exists.

## Remaining Work

- Create `vscode.window.createOutputChannel("Teklrn AI")` during activation
- Centralized logging utility with log levels (debug, info, warn, error)
- Route all `[Teklrn New]` log messages to this channel
- Dispose on deactivation
- Migrate existing `console.log("[Teklrn New] ...")` calls to the logger
