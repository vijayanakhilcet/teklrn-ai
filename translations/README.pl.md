<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | Polski | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">Open source'owy agent kodujÄ…cy do pracy z AI w VS Code, JetBrains lub CLI.</p>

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

Teklrn AI to agent kodujÄ…cy z AI, ktÃ³ry dziaÅ‚a wszÄ™dzie tam, gdzie pracujesz: w [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) i [CLI](https://teklrn.ai/cli). Jest open source i ma otwarte ceny. Wybierasz spoÅ›rÃ³d ponad 500 modeli, przeÅ‚Ä…czasz siÄ™ miÄ™dzy nimi w trakcie zadania i pÅ‚acisz stawkÄ™ dostawcy modelu bez narzutÃ³w. Do rozpoczÄ™cia nie sÄ… wymagane klucze API.

### Instalacja

Wybierz, gdzie chcesz uruchomiÄ‡ Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Zainstaluj bezpoÅ›rednio [rozszerzenie Teklrn AI](vscode:extension/kilocode.kilo-code) albo pobierz je z [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). UtwÃ³rz konto, a otrzymasz dostÄ™p do ponad 500 modeli, w tym GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 i Gemini 3.1 Pro Preview, wszystkie w cenach dostawcÃ³w.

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

NastÄ™pnie uruchom `teklrn` w dowolnym katalogu projektu.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Zainstaluj [plugin Teklrn AI](https://plugins.jetbrains.com/plugin/28350-kilo-code) z JetBrains Marketplace albo wyszukaj "Teklrn AI" w `Settings â†’ Plugins` w dowolnym IDE JetBrains.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Uruchom Teklrn z poziomu przeglÄ…darki, bez lokalnej maszyny, na [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>PrzeglÄ…dy kodu</strong></summary>

<br>

Skonfiguruj automatyczne przeglÄ…dy kodu AI dla swoich pull requestÃ³w na [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Zainstaluj CLI z GitHub Releases (pliki binarne)</summary>

Pobierz najnowszy plik binarny ze [strony Releases](https://github.com/Teklrn-Org/kilocode/releases).

| Platforma | ZasÃ³b |
|---|---|
| Windows (wiÄ™kszoÅ›Ä‡ PC) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Uwagi: `x64-baseline` to build zgodnoÅ›ci dla starszych CPU bez AVX. `musl` to statycznie linkowany build dla Alpine lub minimalnych obrazÃ³w Docker bez glibc. `teklrn-vscode-*.vsix` to pakiet rozszerzenia VS Code, nie CLI. Archiwa `Source code` sÅ‚uÅ¼Ä… do budowania ze ÅºrÃ³deÅ‚.

</details>

### Agents

Teklrn zawiera wyspecjalizowane agents, miÄ™dzy ktÃ³rymi moÅ¼esz przeÅ‚Ä…czaÄ‡ siÄ™ zaleÅ¼nie od zadania. MoÅ¼esz teÅ¼ tworzyÄ‡ wÅ‚asne niestandardowe agents.

- **Code** - DomyÅ›lny. Implementuje i edytuje kod z jÄ™zyka naturalnego.
- **Plan** - Projektuje architekturÄ™ i pisze plany implementacji przed napisaniem kodu.
- **Ask** - Odpowiada na pytania o bazÄ™ kodu bez modyfikowania plikÃ³w.
- **Debug** - Diagnozuje i Å›ledzi problemy.
- **Review** - PrzeglÄ…da zmiany i wykrywa problemy z wydajnoÅ›ciÄ…, bezpieczeÅ„stwem, stylem i pokryciem testami.

Dowiedz siÄ™ wiÄ™cej o [agents i niestandardowych agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### Co robi

- **Generowanie kodu** z jÄ™zyka naturalnego, w wielu plikach.
- **AutouzupeÅ‚nianie inline** z sugestiami ghost-text i akceptacjÄ… przez Tab.
- **Samokontrola**, dziÄ™ki ktÃ³rej agent sprawdza i poprawia wÅ‚asnÄ… pracÄ™.
- **Sterowanie terminalem i przeglÄ…darkÄ…** do uruchamiania poleceÅ„ i automatyzacji webu.
- **Marketplace MCP** do znajdowania i podÅ‚Ä…czania serwerÃ³w MCP rozszerzajÄ…cych moÅ¼liwoÅ›ci agenta.
- **Ponad 500 modeli** z przeÅ‚Ä…czaniem w trakcie zadania, aby dopasowaÄ‡ opÃ³Åºnienie, koszt i rozumowanie do pracy.

### Tryb autonomiczny (CI/CD)

Uruchom `kilo run` z `--auto`, aby dziaÅ‚aÄ‡ w peÅ‚ni autonomicznie bez promptÃ³w, z myÅ›lÄ… o pipeline'ach CI/CD:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` wyÅ‚Ä…cza wszystkie pytania o uprawnienia i pozwala agentowi wykonywaÄ‡ dowolne dziaÅ‚ania bez potwierdzenia. UÅ¼ywaj tylko w zaufanych Å›rodowiskach.

### Dokumentacja

KonfiguracjÄ™ i wszystko inne znajdziesz w [dokumentacji](https://teklrn.ai/docs).

### WkÅ‚ad

Zapraszamy do wkÅ‚adu programistÃ³w, autorÃ³w i wszystkich innych. Zacznij od [Contributing Guide](/CONTRIBUTING.md), aby skonfigurowaÄ‡ Å›rodowisko, poznaÄ‡ standardy kodowania i sposÃ³b otwierania pull requestÃ³w. Zobacz [RELEASING.md](../RELEASING.md) dla procesu wydawania rozszerzenia VS Code i CLI oraz [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) dla pluginu JetBrains.

Przed zaangaÅ¼owaniem przeczytaj nasz [Code of Conduct](/CODE_OF_CONDUCT.md).

### Licencja

MIT. MoÅ¼esz uÅ¼ywaÄ‡, modyfikowaÄ‡ i dystrybuowaÄ‡ ten kod, rÃ³wnieÅ¼ komercyjnie, o ile zachowasz informacje o autorstwie i licencji. Zobacz [License](/LICENSE).

### FAQ

<details>
<summary>SkÄ…d pochodzi Teklrn CLI?</summary>

Teklrn CLI jest forkiem [OpenCode](https://github.com/anomalyco/opencode), rozszerzonym do dziaÅ‚ania w platformie agentic engineering Teklrn.

</details>

---

**DoÅ‚Ä…cz do spoÅ‚ecznoÅ›ci** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
