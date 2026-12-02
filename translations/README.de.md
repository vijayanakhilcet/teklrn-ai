<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | Deutsch | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">Der Open-Source-Coding-Agent zum Entwickeln mit KI in VS Code, JetBrains oder der CLI.</p>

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

Teklrn AI ist ein KI-Coding-Agent, der Ã¼berall dort arbeitet, wo du arbeitest: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) und die [CLI](https://teklrn.ai/cli). Es ist Open Source mit transparenter Preisgestaltung. Du wÃ¤hlst aus Ã¼ber 500 Modellen, wechselst sie mitten in einer Aufgabe und zahlst den Tarif des Modellanbieters ohne Aufschlag. Zum Start sind keine API-SchlÃ¼ssel erforderlich.

### Installation

WÃ¤hle aus, wo du Teklrn ausfÃ¼hren mÃ¶chtest.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Installiere die [Teklrn AI-Erweiterung](vscode:extension/kilocode.kilo-code) direkt oder lade sie aus dem [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Erstelle ein Konto und erhalte Zugriff auf Ã¼ber 500 Modelle, darunter GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 und Gemini 3.1 Pro Preview, alle zu Anbieterpreisen.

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

FÃ¼hre anschlieÃŸend `teklrn` in einem beliebigen Projektverzeichnis aus.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Installiere das [Teklrn AI-Plugin](https://plugins.jetbrains.com/plugin/28350-kilo-code) aus dem JetBrains Marketplace oder suche in einer JetBrains-IDE unter `Settings â†’ Plugins` nach "Teklrn AI".

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

FÃ¼hre Teklrn im Web aus, ohne lokalen Rechner, unter [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Code Reviews</strong></summary>

<br>

Richte automatisierte KI-Code-Reviews fÃ¼r deine Pull Requests unter [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews) ein.

</details>

<details>
<summary>CLI aus GitHub Releases installieren (BinÃ¤rdateien)</summary>

Lade die neueste BinÃ¤rdatei von der [Releases-Seite](https://github.com/Teklrn-Org/kilocode/releases) herunter.

| Plattform | Asset |
|---|---|
| Windows (die meisten PCs) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Hinweise: `x64-baseline` ist ein KompatibilitÃ¤ts-Build fÃ¼r Ã¤ltere CPUs ohne AVX. `musl` ist der statisch gelinkte Build fÃ¼r Alpine oder minimale Docker-Images ohne glibc. `teklrn-vscode-*.vsix` ist das VS Code-Erweiterungspaket, nicht die CLI. `Source code`-Archive dienen dem Bauen aus dem Quellcode.

</details>

### Agents

Teklrn wird mit spezialisierten Agents ausgeliefert, zwischen denen du je nach Aufgabe wechselst. Du kannst auch eigene Agents erstellen.

- **Code** - Standard. Implementiert und bearbeitet Code aus natÃ¼rlicher Sprache.
- **Plan** - Entwirft Architektur und schreibt ImplementierungsplÃ¤ne, bevor Code geschrieben wird.
- **Ask** - Beantwortet Fragen zu deiner Codebasis, ohne Dateien zu Ã¤ndern.
- **Debug** - Untersucht und verfolgt Probleme.
- **Review** - PrÃ¼ft deine Ã„nderungen und findet Probleme bei Performance, Sicherheit, Stil und Testabdeckung.

Mehr erfahren Ã¼ber [Agents und benutzerdefinierte Agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### Funktionen

- **Codegenerierung** aus natÃ¼rlicher Sprache Ã¼ber mehrere Dateien hinweg.
- **Inline-Autocomplete** mit Ghost-Text-VorschlÃ¤gen und Tab zum Ãœbernehmen.
- **SelbstprÃ¼fung**, damit der Agent seine eigene Arbeit prÃ¼ft und korrigiert.
- **Terminal- und Browsersteuerung**, um Befehle auszufÃ¼hren und das Web zu automatisieren.
- **MCP-Marktplatz**, um MCP-Server zu finden und einzubinden, die den Agent erweitern.
- **Ãœber 500 Modelle** mit Wechsel wÃ¤hrend einer Aufgabe, damit du Latenz, Kosten und Reasoning passend zur Aufgabe wÃ¤hlst.

### Autonomer Modus (CI/CD)

FÃ¼hre `kilo run` mit `--auto` fÃ¼r vollstÃ¤ndig autonomen Betrieb ohne Prompts aus, geeignet fÃ¼r CI/CD-Pipelines:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` deaktiviert alle Berechtigungsabfragen und erlaubt dem Agent, jede Aktion ohne BestÃ¤tigung auszufÃ¼hren. Verwende es nur in vertrauenswÃ¼rdigen Umgebungen.

### Dokumentation

FÃ¼r Konfiguration und alles Weitere lies die [Dokumentation](https://teklrn.ai/docs).

### Mitwirken

BeitrÃ¤ge von Entwicklerinnen, Autoren und allen anderen sind willkommen. Beginne mit dem [Contributing Guide](/CONTRIBUTING.md) fÃ¼r Einrichtung, Coding-Standards und Pull Requests. Siehe [RELEASING.md](../RELEASING.md) fÃ¼r den Release-Prozess der VS Code-Erweiterung und CLI sowie [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) fÃ¼r das JetBrains-Plugin.

Bitte lies unseren [Code of Conduct](/CODE_OF_CONDUCT.md), bevor du mitwirkst.

### Lizenz

MIT. Du darfst diesen Code verwenden, Ã¤ndern und verbreiten, auch kommerziell, solange du die Attribution und Lizenzhinweise beibehÃ¤ltst. Siehe [License](/LICENSE).

### FAQ

<details>
<summary>Woher stammt Teklrn CLI?</summary>

Teklrn CLI ist ein Fork von [OpenCode](https://github.com/anomalyco/opencode), erweitert fÃ¼r die Teklrn-Agentic-Engineering-Plattform.

</details>

---

**Tritt der Community bei** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
