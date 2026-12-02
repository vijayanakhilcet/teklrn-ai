<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | Bosanski | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">Open source agent za kodiranje s AI-jem u VS Codeu, JetBrainsu ili CLI-ju.</p>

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

Teklrn AI je AI agent za kodiranje koji vas prati svugdje gdje radite: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) i [CLI](https://teklrn.ai/cli). Open source je i ima otvorene cijene. Birate izmeÄ‘u viÅ¡e od 500 modela, mijenjate ih usred zadatka i plaÄ‡ate cijenu pruÅ¾aoca modela bez dodatne marÅ¾e. API kljuÄevi nisu potrebni za poÄetak.

### Instalacija

Odaberite gdje Å¾elite pokrenuti Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Instalirajte [Teklrn AI ekstenziju](vscode:extension/kilocode.kilo-code) direktno ili je preuzmite sa [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Kreirajte raÄun i imat Ä‡ete pristup za viÅ¡e od 500 modela, ukljuÄujuÄ‡i GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 i Gemini 3.1 Pro Preview, sve po cijenama pruÅ¾aoca.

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

Zatim pokrenite `teklrn` u bilo kojem direktoriju projekta.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Instalirajte [Teklrn AI plugin](https://plugins.jetbrains.com/plugin/28350-kilo-code) sa JetBrains Marketplacea ili potraÅ¾ite "Teklrn AI" u `Settings â†’ Plugins` unutar bilo kojeg JetBrains IDE-a.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Pokrenite Teklrn s weba, bez lokalne maÅ¡ine, na [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Pregledi koda</strong></summary>

<br>

Postavite automatske AI preglede koda na svojim pull requestovima na [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Instalirajte CLI iz GitHub Releases (binarne datoteke)</summary>

Preuzmite najnoviju binarnu datoteku sa [Releases stranice](https://github.com/Teklrn-Org/kilocode/releases).

| Platforma | Asset |
|---|---|
| Windows (veÄ‡ina PC raÄunara) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Napomene: `x64-baseline` je kompatibilna verzija za starije CPU-e bez AVX-a. `musl` je statiÄki linkovana verzija za Alpine ili minimalne Docker slike bez glibc-a. `teklrn-vscode-*.vsix` je paket VS Code ekstenzije, ne CLI. `Source code` arhive sluÅ¾e za build iz izvornog koda.

</details>

### Agents

Teklrn dolazi sa specijaliziranim agents koje mijenjate zavisno od zadatka. MoÅ¾ete napraviti i vlastite prilagoÄ‘ene agents.

- **Code** - Zadani. Implementira i ureÄ‘uje kod iz prirodnog jezika.
- **Plan** - Dizajnira arhitekturu i piÅ¡e implementacijske planove prije pisanja koda.
- **Ask** - Odgovara na pitanja o codebaseu bez mijenjanja datoteka.
- **Debug** - RjeÅ¡ava i prati probleme.
- **Review** - Pregleda vaÅ¡e promjene i pronalazi probleme u performansama, sigurnosti, stilu i pokrivenosti testovima.

Saznajte viÅ¡e o [agents i prilagoÄ‘enim agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### Å ta radi

- **Generisanje koda** iz prirodnog jezika, kroz viÅ¡e datoteka.
- **Inline autocomplete** sa ghost-text prijedlozima i Tab za prihvatanje.
- **Samoprovjera** kako bi agent pregledao i ispravio vlastiti rad.
- **Kontrola terminala i browsera** za pokretanje komandi i automatizaciju weba.
- **MCP marketplace** za pronalaÅ¾enje i povezivanje MCP servera koji proÅ¡iruju moguÄ‡nosti agenta.
- **ViÅ¡e od 500 modela** sa prebacivanjem usred zadatka, da uskladite latenciju, cijenu i rezonovanje s poslom.

### Autonomni naÄin rada (CI/CD)

Pokrenite `kilo run` s `--auto` za potpuno autonoman rad bez promptova, napravljen za CI/CD pipelineove:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` iskljuÄuje sve upite za dozvole i dopuÅ¡ta agentu da izvrÅ¡i bilo koju radnju bez potvrde. Koristite samo u pouzdanim okruÅ¾enjima.

### Dokumentacija

Za konfiguraciju i sve ostalo posjetite [dokumentaciju](https://teklrn.ai/docs).

### Doprinos

Doprinosi su dobrodoÅ¡li od developera, pisaca i svih ostalih. PoÄnite sa [Contributing Guide](/CONTRIBUTING.md) za podeÅ¡avanje okruÅ¾enja, standarde kodiranja i otvaranje pull requesta. Pogledajte [RELEASING.md](../RELEASING.md) za proces izdavanja VS Code ekstenzije i CLI-ja, te [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) za JetBrains plugin.

Prije ukljuÄivanja proÄitajte naÅ¡ [Code of Conduct](/CODE_OF_CONDUCT.md).

### Licenca

MIT. MoÅ¾ete koristiti, mijenjati i distribuirati ovaj kod, ukljuÄujuÄ‡i komercijalno, dok god zadrÅ¾ite atribuciju i obavijesti o licenci. Pogledajte [License](/LICENSE).

### FAQ

<details>
<summary>Odakle dolazi Teklrn CLI?</summary>

Teklrn CLI je fork [OpenCode](https://github.com/anomalyco/opencode), poboljÅ¡an za rad unutar Teklrn agentic engineering platforme.

</details>

---

**PridruÅ¾ite se zajednici** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
