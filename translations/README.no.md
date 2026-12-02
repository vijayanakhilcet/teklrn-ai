<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | Norsk | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">Den Ã¥pne kildekodeagenten for Ã¥ bygge med AI i VS Code, JetBrains eller CLI.</p>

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

Teklrn AI er en AI-kodeagent som mÃ¸ter deg overalt du jobber: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) og [CLI](https://teklrn.ai/cli). Den er Ã¥pen kildekode med Ã¥pen prising. Du velger blant mer enn 500 modeller, bytter mellom dem midt i en oppgave og betaler modellleverandÃ¸rens pris uten pÃ¥slag. Ingen API-nÃ¸kler kreves for Ã¥ starte.

### Installasjon

Velg hvor du vil kjÃ¸re Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Installer [Teklrn AI-utvidelsen](vscode:extension/kilocode.kilo-code) direkte, eller hent den fra [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Opprett en konto, og du fÃ¥r tilgang til mer enn 500 modeller, inkludert GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 og Gemini 3.1 Pro Preview, alle til leverandÃ¸rpris.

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

KjÃ¸r deretter `teklrn` i en prosjektmappe for Ã¥ starte.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Installer [Teklrn AI-pluginen](https://plugins.jetbrains.com/plugin/28350-kilo-code) fra JetBrains Marketplace, eller sÃ¸k etter "Teklrn AI" i `Settings â†’ Plugins` i en JetBrains IDE.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

KjÃ¸r Teklrn fra nettet, uten lokal maskin, pÃ¥ [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Kodegjennomganger</strong></summary>

<br>

Sett opp automatiske AI-kodegjennomganger pÃ¥ pull requestene dine pÃ¥ [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Installer CLI fra GitHub Releases (binÃ¦rfiler)</summary>

Last ned den nyeste binÃ¦rfilen fra [Releases-siden](https://github.com/Teklrn-Org/kilocode/releases).

| Plattform | Asset |
|---|---|
| Windows (de fleste PC-er) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Merknader: `x64-baseline` er en kompatibilitetsbygg for eldre CPU-er uten AVX. `musl` er den statisk lenkede byggen for Alpine eller minimale Docker-bilder uten glibc. `teklrn-vscode-*.vsix` er VS Code-utvidelsespakken, ikke CLI-en. `Source code`-arkiver er for bygging fra kildekode.

</details>

### Agents

Teklrn leveres med spesialiserte agents du kan bytte mellom avhengig av oppgaven. Du kan ogsÃ¥ bygge dine egne egendefinerte agents.

- **Code** - Standard. Implementerer og redigerer kode fra naturlig sprÃ¥k.
- **Plan** - Designer arkitektur og skriver implementeringsplaner fÃ¸r kode skrives.
- **Ask** - Svarer pÃ¥ spÃ¸rsmÃ¥l om kodebasen uten Ã¥ endre filer.
- **Debug** - FeilsÃ¸ker og sporer problemer.
- **Review** - GjennomgÃ¥r endringene dine og finner problemer med ytelse, sikkerhet, stil og testdekning.

Les mer om [agents og egendefinerte agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### Hva den gjÃ¸r

- **Kodegenerering** fra naturlig sprÃ¥k, pÃ¥ tvers av flere filer.
- **Inline-autofullfÃ¸ring** med ghost-text-forslag og Tab for Ã¥ godta.
- **Selvsjekking** slik at agenten vurderer og retter sitt eget arbeid.
- **Terminal- og nettleserkontroll** for Ã¥ kjÃ¸re kommandoer og automatisere nettet.
- **MCP-markedsplass** for Ã¥ finne og koble til MCP-servere som utvider hva agenten kan gjÃ¸re.
- **Mer enn 500 modeller** med bytte midt i oppgaven, slik at du kan matche latenstid, kostnad og resonnering til jobben.

### Autonom modus (CI/CD)

KjÃ¸r `kilo run` med `--auto` for helt autonom drift uten spÃ¸rsmÃ¥l, bygget for CI/CD-pipelines:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` deaktiverer alle tillatelsesspÃ¸rsmÃ¥l og lar agenten utfÃ¸re enhver handling uten bekreftelse. Bruk det bare i betrodde miljÃ¸er.

### Dokumentasjon

For konfigurasjon og alt annet, se [dokumentasjonen](https://teklrn.ai/docs).

### Bidra

Bidrag er velkomne fra utviklere, skribenter og alle andre. Start med [Contributing Guide](/CONTRIBUTING.md) for miljÃ¸oppsett, kodestandarder og hvordan du Ã¥pner en pull request. Se [RELEASING.md](../RELEASING.md) for releaseprosessen for VS Code-utvidelsen og CLI-en, og [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) for JetBrains-pluginen.

Les vÃ¥r [Code of Conduct](/CODE_OF_CONDUCT.md) fÃ¸r du deltar.

### Lisens

MIT. Du kan bruke, endre og distribuere denne koden, ogsÃ¥ kommersielt, sÃ¥ lenge du beholder attribusjons- og lisensmerknadene. Se [License](/LICENSE).

### FAQ

<details>
<summary>Hvor kommer Teklrn CLI fra?</summary>

Teklrn CLI er en fork av [OpenCode](https://github.com/anomalyco/opencode), forbedret for Ã¥ fungere i Teklrn agentic engineering-plattformen.

</details>

---

**Bli med i fellesskapet** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
