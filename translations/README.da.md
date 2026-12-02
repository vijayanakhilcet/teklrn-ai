<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | Dansk | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">Den open source-kodeagent til at bygge med AI i VS Code, JetBrains eller CLI.</p>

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

Teklrn AI er en AI-kodeagent, der mÃ¸der dig overalt, hvor du arbejder: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) og [CLI](https://teklrn.ai/cli). Den er open source med Ã¥ben prissÃ¦tning. Du vÃ¦lger mellem mere end 500 modeller, skifter mellem dem midt i en opgave og betaler modeludbyderens pris uden tillÃ¦g. Ingen API-nÃ¸gler krÃ¦ves for at komme i gang.

### Installation

VÃ¦lg, hvor du vil kÃ¸re Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Installer [Teklrn AI-udvidelsen](vscode:extension/kilocode.kilo-code) direkte, eller hent den fra [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Opret en konto, og du fÃ¥r adgang til mere end 500 modeller, herunder GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 og Gemini 3.1 Pro Preview, alle til udbyderpris.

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

KÃ¸r derefter `teklrn` i en vilkÃ¥rlig projektmappe for at starte.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Installer [Teklrn AI-pluginet](https://plugins.jetbrains.com/plugin/28350-kilo-code) fra JetBrains Marketplace, eller sÃ¸g efter "Teklrn AI" i `Settings â†’ Plugins` i en JetBrains IDE.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

KÃ¸r Teklrn fra webben, uden lokal maskine, pÃ¥ [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Kodegennemgange</strong></summary>

<br>

OpsÃ¦t automatiske AI-kodegennemgange pÃ¥ dine pull requests pÃ¥ [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Installer CLI fra GitHub Releases (binÃ¦re filer)</summary>

Download den nyeste binÃ¦re fil fra [Releases-siden](https://github.com/Teklrn-Org/kilocode/releases).

| Platform | Asset |
|---|---|
| Windows (de fleste pc'er) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

BemÃ¦rk: `x64-baseline` er en kompatibilitetsbuild til Ã¦ldre CPU'er uden AVX. `musl` er den statisk linkede build til Alpine eller minimale Docker-images uden glibc. `teklrn-vscode-*.vsix` er VS Code-udvidelsespakken, ikke CLI'en. `Source code`-arkiver er til at bygge fra kildekode.

</details>

### Agents

Teklrn leveres med specialiserede agents, som du kan skifte mellem afhÃ¦ngigt af opgaven. Du kan ogsÃ¥ bygge dine egne brugerdefinerede agents.

- **Code** - Standard. Implementerer og redigerer kode fra naturligt sprog.
- **Plan** - Designer arkitektur og skriver implementeringsplaner, fÃ¸r der skrives kode.
- **Ask** - Besvarer spÃ¸rgsmÃ¥l om din kodebase uden at Ã¦ndre filer.
- **Debug** - Fejlfinder og sporer problemer.
- **Review** - GennemgÃ¥r dine Ã¦ndringer og finder problemer med ydeevne, sikkerhed, stil og testdÃ¦kning.

LÃ¦s mere om [agents og brugerdefinerede agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### Hvad den gÃ¸r

- **Kodegenerering** fra naturligt sprog pÃ¥ tvÃ¦rs af flere filer.
- **Inline-autocomplete** med ghost-text-forslag og Tab for at acceptere.
- **Selvkontrol**, sÃ¥ agenten gennemgÃ¥r og retter sit eget arbejde.
- **Terminal- og browserkontrol** til at kÃ¸re kommandoer og automatisere webben.
- **MCP-markedsplads** til at finde og tilslutte MCP-servere, der udvider agentens muligheder.
- **Mere end 500 modeller** med skift midt i opgaven, sÃ¥ du kan matche latenstid, pris og rÃ¦sonnement til arbejdet.

### Autonom tilstand (CI/CD)

KÃ¸r `kilo run` med `--auto` for fuldt autonom drift uden prompts, bygget til CI/CD-pipelines:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` deaktiverer alle tilladelsesprompts og lader agenten udfÃ¸re enhver handling uden bekrÃ¦ftelse. Brug det kun i betroede miljÃ¸er.

### Dokumentation

For konfiguration og alt andet, se [dokumentationen](https://teklrn.ai/docs).

### Bidrag

Bidrag er velkomne fra udviklere, forfattere og alle andre. Start med [Contributing Guide](/CONTRIBUTING.md) for miljÃ¸opsÃ¦tning, kodestandarder og hvordan du Ã¥bner en pull request. Se [RELEASING.md](../RELEASING.md) for releaseprocessen for VS Code-udvidelsen og CLI'en, og [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) for JetBrains-pluginet.

LÃ¦s venligst vores [Code of Conduct](/CODE_OF_CONDUCT.md), fÃ¸r du deltager.

### Licens

MIT. Du kan bruge, Ã¦ndre og distribuere denne kode, ogsÃ¥ kommercielt, sÃ¥ lÃ¦nge du beholder attribution og licensmeddelelser. Se [License](/LICENSE).

### FAQ

<details>
<summary>Hvor kommer Teklrn CLI fra?</summary>

Teklrn CLI er en fork af [OpenCode](https://github.com/anomalyco/opencode), forbedret til at fungere i Teklrn agentic engineering-platformen.

</details>

---

**Deltag i fÃ¦llesskabet** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
