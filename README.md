# Important: `main` is not accepting new features

All new feature pull requests must target the `v2` branch. Bug fixes for the current release may still go to `main`.

<p align="center">
  English | <a href="translations/README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="translations/README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="translations/README.ko.md">í•œêµ­ì–´</a> | <a href="translations/README.de.md">Deutsch</a> | <a href="translations/README.es.md">EspaÃ±ol</a> | <a href="translations/README.fr.md">FranÃ§ais</a> | <a href="translations/README.it.md">Italiano</a> | <a href="translations/README.da.md">Dansk</a> | <a href="translations/README.ja.md">æ—¥æœ¬èªž</a> | <a href="translations/README.pl.md">Polski</a> | <a href="translations/README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="translations/README.bs.md">Bosanski</a> | <a href="translations/README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="translations/README.no.md">Norsk</a> | <a href="translations/README.br.md">PortuguÃªs (Brasil)</a> | <a href="translations/README.th.md">à¹„à¸—à¸¢</a> | <a href="translations/README.tr.md">TÃ¼rkÃ§e</a> | <a href="translations/README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="translations/README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="translations/README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="translations/README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">The open source coding agent for building with AI in VS Code, JetBrains, or the CLI.</p>

<p align="center">
  <a href="https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code"><img src="https://raster.shields.io/badge/VS_Code_Marketplace-007ACC?style=flat&logo=visualstudiocode&logoColor=white" alt="VS Code Marketplace" height="20"></a>
  <a href="https://www.npmjs.com/package/@kilocode/cli"><img alt="npm" src="https://raster.shields.io/npm/v/@kilocode/cli?style=flat" height="20" /></a>
  <a href="https://x.com/kilocode"><img src="https://raster.shields.io/badge/kilocode-000000?style=flat&logo=x&logoColor=white" alt="X (Twitter)" height="20"></a>
  <a href="https://blog.kilo.ai"><img src="https://raster.shields.io/badge/Blog-555?style=flat&logo=substack&logoColor=white" alt="Blog" height="20"></a>
  <a href="https://teklrn.ai/discord"><img src="https://raster.shields.io/badge/Join%20Discord-5865F2?style=flat&logo=discord&logoColor=white" alt="Discord" height="20"></a>
  <a href="https://www.reddit.com/r/kilocode/"><img src="https://raster.shields.io/badge/Join%20r%2Fkilocode-D84315?style=flat&logo=reddit&logoColor=white" alt="Reddit" height="20"></a>
</p>

![Teklrn-in-VS-Code-and-CLI](https://github.com/user-attachments/assets/0536ca59-ed81-4512-9e05-d186187a1b52)

---

Teklrn AI is an AI coding agent that meets you everywhere you work: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native), and the [CLI](https://teklrn.ai/cli). It's open source with open pricing. You pick from 500+ models, switch between them mid-task, and pay the model provider's rate with zero markup. No API keys required to start.

### Installation

Pick where you want to run Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Install the [Teklrn AI extension](vscode:extension/kilocode.kilo-code) directly, or grab it from the [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Create an account and you'll have access to 500+ models including GPT-6 Astra, Claude Fable 5.1, Gemini 3.8 Flash, Grok 4.6, and DeepSeek V4.1 Flash, all at provider pricing.

</details>

<details open>
<summary><strong>CLI</strong></summary>

<br>

```bash
# npm
npm install -g @kilocode/cli

# curl
curl -fsSL https://teklrn.ai/cli/install | bash

# pnpm
pnpm add -g @kilocode/cli

# bun
bun add -g @kilocode/cli

# Homebrew (macOS / Linux)
brew install Teklrn-Org/tap/teklrn

# Arch Linux (AUR)
paru -S teklrn-bin
```

Then run `teklrn` in any project directory to start.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Install the [Teklrn AI plugin](https://plugins.jetbrains.com/plugin/28350-kilo-code) from the JetBrains Marketplace, or search "Teklrn AI" in `Settings â†’ Plugins` inside any JetBrains IDE.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Run Teklrn from the web, no local machine needed, at [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Code Reviews</strong></summary>

<br>

Set up automated AI code reviews on your pull requests at [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Install the CLI from GitHub Releases (binaries)</summary>

Download the latest binary from the [Releases page](https://github.com/Teklrn-Org/kilocode/releases).

| Platform | Asset |
|---|---|
| Windows (most PCs) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Notes: `x64-baseline` is a compatibility build for older CPUs without AVX. `musl` is the statically linked build for Alpine or minimal Docker images without glibc. `teklrn-vscode-*.vsix` is the VS Code extension package, not the CLI. `Source code` archives are for building from source.

</details>

### Agents

Teklrn ships with specialized agents you switch between depending on the task. You can also build your own custom agents.

- **Code** - The default. Implements and edits code from natural language.
- **Plan** - Designs architecture and writes implementation plans before any code gets written.
- **Ask** - Answers questions about your codebase without touching any files.
- **Debug** - Troubleshoots and traces issues.

Learn more about [agents and custom agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### What it does

- **Code generation** from natural language, across multiple files.
- **Inline autocomplete** with ghost-text suggestions and tab to accept.
- **Self-checking** so the agent reviews and corrects its own work.
- **Terminal and browser control** to run commands and automate the web.
- **Teklrn Marketplace** to install agents, skills, MCP servers, and plugins that extend what the agent can do.
- **500+ models** with mid-task switching, so you can match latency, cost, and reasoning to the job.

### Autonomous Mode (CI/CD)

Run `kilo run` with `--auto` for fully autonomous operation with no prompts, built for CI/CD pipelines:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` auto-approves permission prompts unless a rule explicitly denies the action. Only use it in trusted environments.

### Documentation

For configuration and everything else, [head over to the docs](https://teklrn.ai/docs).

### Contributing

Contributions are welcome from developers, writers, and everyone in between. Start with the [Contributing Guide](/CONTRIBUTING.md) for environment setup, coding standards, and how to open a pull request. See [RELEASING.md](RELEASING.md) for the VS Code extension and CLI release process, and [packages/teklrn-jetbrains/RELEASING.md](packages/teklrn-jetbrains/RELEASING.md) for the JetBrains plugin.

Please review our [Code of Conduct](/CODE_OF_CONDUCT.md) before getting involved.

### License

MIT. You're free to use, modify, and distribute this code, including commercially, as long as you keep the attribution and license notices. See [License](/LICENSE).

### FAQ

<details>
<summary>Where did Teklrn CLI come from?</summary>

Teklrn CLI is a fork of [OpenCode](https://github.com/anomalyco/opencode), enhanced to work within the Teklrn agentic engineering platform.

</details>

---

**Join the community** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
