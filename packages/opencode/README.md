# Teklrn AI CLI

The AI coding agent built for the terminal. Generate code from natural language, automate tasks, and run terminal commands -- powered by 500+ AI models.

![Teklrn CLI showing code edits in a terminal](https://raw.githubusercontent.com/Teklrn-Org/kilocode/main/packages/teklrn-docs/public/img/npm-package-readme/teklrn-cli.png)

Teklrn is the all-in-one agentic engineering platform. Build, ship, and iterate faster with the most popular open source coding agent.

[Website](https://teklrn.ai) Â· [Install](https://teklrn.ai/install) Â· [IDE](https://teklrn.ai/landing/vs-code) Â· [CLI](https://teklrn.ai/cli) Â· [Docs](https://teklrn.ai/docs) Â· [Models](https://teklrn.ai/leaderboard) Â· [Gateway](https://teklrn.ai/gateway) Â· [Pricing](https://teklrn.ai/pricing) Â· [Teklrn Pass](https://teklrn.ai/pricing/teklrn-pass)

[500+ models](https://teklrn.ai/leaderboard). One open source agent in [VS Code](https://teklrn.ai/vscode-marketplace), [JetBrains](https://plugins.jetbrains.com/plugin/27133-kilo-code), [CLI](https://www.npmjs.com/package/@kilocode/cli), [Slack](https://teklrn.ai/slack), and [Cloud](https://teklrn.ai/cloud).

## Install

```bash
npm install -g @kilocode/cli
```

Or run directly with npx:

```bash
npx --package @kilocode/cli teklrn
```

## Getting Started

Run `teklrn` in any project directory to launch the interactive TUI:

```bash
teklrn
```

Run a one-off task:

```bash
kilo run "add input validation to the signup form"
```

## Features

- **Code generation** -- describe what you want in natural language
- **Terminal commands** -- the agent can run shell commands on your behalf
- **500+ AI models** -- use models from OpenAI, Anthropic, Google, and more
- **MCP servers** -- extend agent capabilities with the Model Context Protocol
- **Multiple modes** -- Plan with Architect, code with Coder, debug with Debugger, or create your own
- **Sessions** -- resume previous conversations and export transcripts
- **API keys optional** -- bring your own keys or use Teklrn credits

## Commands

| Command               | Description                |
| --------------------- | -------------------------- |
| `teklrn`                | Launch interactive TUI     |
| `kilo run "<task>"`   | Run a one-off task         |
| `teklrn auth`           | Manage authentication      |
| `teklrn models`         | List available models      |
| `teklrn mcp`            | Manage MCP servers         |
| `teklrn session list`   | List sessions              |
| `teklrn session delete` | Delete a session           |
| `teklrn export`         | Export session transcripts |

Run `teklrn --help` for the full list.

## Alternative Installation

### Homebrew (macOS/Linux)

```bash
brew install Teklrn-Org/tap/teklrn
```

### GitHub Releases

Download pre-built binaries from the [Releases page](https://github.com/Teklrn-Org/kilocode/releases).

## Documentation

- [Docs](https://teklrn.ai/docs)
- [Getting Started](https://teklrn.ai/docs/getting-started)

## Links

- [GitHub](https://github.com/Teklrn-Org/kilocode)
- [Discord](https://teklrn.ai/discord)
- [VS Code Extension](https://teklrn.ai/vscode-marketplace)
- [Website](https://teklrn.ai)

## License

MIT
