<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | Italiano | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">L'agente di coding open source per creare con l'IA in VS Code, JetBrains o nella CLI.</p>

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

Teklrn AI Ã¨ un agente di coding con IA che ti segue ovunque lavori: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) e la [CLI](https://teklrn.ai/cli). Ãˆ open source con prezzi trasparenti. Puoi scegliere tra oltre 500 modelli, passare da uno all'altro durante un'attivitÃ  e pagare la tariffa del provider del modello senza ricarichi. Non servono chiavi API per iniziare.

### Installazione

Scegli dove vuoi eseguire Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Installa direttamente l'[estensione Teklrn AI](vscode:extension/kilocode.kilo-code), oppure scaricala dal [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Crea un account e avrai accesso a oltre 500 modelli, inclusi GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 e Gemini 3.1 Pro Preview, tutti al prezzo del provider.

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

Poi esegui `teklrn` in qualsiasi directory di progetto per iniziare.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Installa il [plugin Teklrn AI](https://plugins.jetbrains.com/plugin/28350-kilo-code) dal JetBrains Marketplace, oppure cerca "Teklrn AI" in `Settings â†’ Plugins` dentro qualsiasi IDE JetBrains.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Esegui Teklrn dal web, senza una macchina locale, su [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Revisioni del codice</strong></summary>

<br>

Configura revisioni automatiche del codice con IA sulle tue pull request su [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Installare la CLI da GitHub Releases (binari)</summary>

Scarica il binario piÃ¹ recente dalla [pagina Releases](https://github.com/Teklrn-Org/kilocode/releases).

| Piattaforma | Asset |
|---|---|
| Windows (la maggior parte dei PC) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Note: `x64-baseline` Ã¨ una build di compatibilitÃ  per CPU piÃ¹ vecchie senza AVX. `musl` Ã¨ la build collegata staticamente per Alpine o immagini Docker minimali senza glibc. `teklrn-vscode-*.vsix` Ã¨ il pacchetto dell'estensione VS Code, non la CLI. Gli archivi `Source code` servono per compilare dai sorgenti.

</details>

### Agents

Teklrn include agents specializzati tra cui puoi passare in base all'attivitÃ . Puoi anche creare agents personalizzati.

- **Code** - Predefinito. Implementa e modifica codice da linguaggio naturale.
- **Plan** - Progetta l'architettura e scrive piani di implementazione prima che venga scritto codice.
- **Ask** - Risponde a domande sulla tua codebase senza modificare file.
- **Debug** - Risolve e traccia problemi.
- **Review** - Revisiona le modifiche e segnala problemi di performance, sicurezza, stile e copertura dei test.

Scopri di piÃ¹ su [agents e agents personalizzati](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### Cosa fa

- **Generazione di codice** da linguaggio naturale, su piÃ¹ file.
- **Autocompletamento inline** con suggerimenti ghost-text e Tab per accettare.
- **Autoverifica** cosÃ¬ l'agente rivede e corregge il proprio lavoro.
- **Controllo di terminale e browser** per eseguire comandi e automatizzare il web.
- **Marketplace MCP** per trovare e collegare server MCP che estendono ciÃ² che l'agente puÃ² fare.
- **Oltre 500 modelli** con cambio durante l'attivitÃ , per adattare latenza, costo e ragionamento al lavoro.

### ModalitÃ  autonoma (CI/CD)

Esegui `kilo run` con `--auto` per un funzionamento completamente autonomo senza prompt, pensato per pipeline CI/CD:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` disabilita tutti i prompt di autorizzazione e consente all'agente di eseguire qualsiasi azione senza conferma. Usalo solo in ambienti attendibili.

### Documentazione

Per configurazione e tutto il resto, consulta la [documentazione](https://teklrn.ai/docs).

### Contribuire

Sono benvenuti contributi da sviluppatori, autori e chiunque altro. Inizia dalla [Guida al contributo](/CONTRIBUTING.md) per configurazione dell'ambiente, standard di codice e apertura di una pull request. Consulta [RELEASING.md](../RELEASING.md) per il processo di rilascio dell'estensione VS Code e della CLI, e [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) per il plugin JetBrains.

Leggi il nostro [Codice di condotta](/CODE_OF_CONDUCT.md) prima di partecipare.

### Licenza

MIT. Puoi usare, modificare e distribuire questo codice, anche commercialmente, purchÃ© mantieni le note di attribuzione e licenza. Vedi [License](/LICENSE).

### FAQ

<details>
<summary>Da dove viene Teklrn CLI?</summary>

Teklrn CLI Ã¨ un fork di [OpenCode](https://github.com/anomalyco/opencode), migliorato per funzionare nella piattaforma di ingegneria agentica Teklrn.

</details>

---

**Unisciti alla community** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
