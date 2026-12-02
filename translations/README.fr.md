<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | FranÃ§ais | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">L'agent de codage open source pour construire avec l'IA dans VS Code, JetBrains ou la CLI.</p>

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

Teklrn AI est un agent de codage avec IA qui vous accompagne partout oÃ¹ vous travaillez : [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) et la [CLI](https://teklrn.ai/cli). Il est open source avec une tarification ouverte. Vous choisissez parmi plus de 500 modÃ¨les, vous pouvez en changer en cours de tÃ¢che et vous payez le tarif du fournisseur du modÃ¨le sans majoration. Aucune clÃ© API n'est nÃ©cessaire pour commencer.

### Installation

Choisissez oÃ¹ vous voulez exÃ©cuter Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Installez directement l'[extension Teklrn AI](vscode:extension/kilocode.kilo-code), ou rÃ©cupÃ©rez-la sur le [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). CrÃ©ez un compte et vous aurez accÃ¨s Ã  plus de 500 modÃ¨les, dont GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 et Gemini 3.1 Pro Preview, tous au prix fournisseur.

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

ExÃ©cutez ensuite `teklrn` dans n'importe quel rÃ©pertoire de projet pour commencer.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Installez le [plugin Teklrn AI](https://plugins.jetbrains.com/plugin/28350-kilo-code) depuis JetBrains Marketplace, ou recherchez "Teklrn AI" dans `Settings â†’ Plugins` dans n'importe quel IDE JetBrains.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

ExÃ©cutez Teklrn depuis le web, sans machine locale, sur [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Revues de code</strong></summary>

<br>

Configurez des revues de code IA automatisÃ©es sur vos pull requests Ã  l'adresse [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Installer la CLI depuis GitHub Releases (binaires)</summary>

TÃ©lÃ©chargez le dernier binaire depuis la [page des releases](https://github.com/Teklrn-Org/kilocode/releases).

| Plateforme | Fichier |
|---|---|
| Windows (la plupart des PC) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Notes : `x64-baseline` est une build de compatibilitÃ© pour les anciens processeurs sans AVX. `musl` est la build liÃ©e statiquement pour Alpine ou les images Docker minimales sans glibc. `teklrn-vscode-*.vsix` est le paquet de l'extension VS Code, pas la CLI. Les archives `Source code` servent Ã  compiler depuis les sources.

</details>

### Agents

Teklrn inclut des agents spÃ©cialisÃ©s entre lesquels vous pouvez basculer selon la tÃ¢che. Vous pouvez aussi crÃ©er vos propres agents personnalisÃ©s.

- **Code** - Par dÃ©faut. ImplÃ©mente et modifie le code Ã  partir du langage naturel.
- **Plan** - ConÃ§oit l'architecture et rÃ©dige des plans d'implÃ©mentation avant l'Ã©criture du code.
- **Ask** - RÃ©pond aux questions sur votre base de code sans modifier les fichiers.
- **Debug** - Diagnostique et trace les problÃ¨mes.
- **Review** - Examine vos changements et signale les problÃ¨mes de performance, sÃ©curitÃ©, style et couverture de tests.

En savoir plus sur les [agents et agents personnalisÃ©s](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### FonctionnalitÃ©s

- **GÃ©nÃ©ration de code** en langage naturel, sur plusieurs fichiers.
- **AutocomplÃ©tion en ligne** avec suggestions ghost-text et Tab pour accepter.
- **Auto-vÃ©rification** pour que l'agent relise et corrige son propre travail.
- **ContrÃ´le du terminal et du navigateur** pour exÃ©cuter des commandes et automatiser le web.
- **Marketplace MCP** pour trouver et connecter des serveurs MCP qui Ã©tendent les capacitÃ©s de l'agent.
- **Plus de 500 modÃ¨les** avec changement en cours de tÃ¢che, pour adapter latence, coÃ»t et raisonnement au travail.

### Mode autonome (CI/CD)

ExÃ©cutez `kilo run` avec `--auto` pour un fonctionnement entiÃ¨rement autonome sans prompts, conÃ§u pour les pipelines CI/CD :

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` dÃ©sactive toutes les demandes d'autorisation et permet Ã  l'agent d'exÃ©cuter n'importe quelle action sans confirmation. Utilisez-le uniquement dans des environnements de confiance.

### Documentation

Pour la configuration et tout le reste, consultez la [documentation](https://teklrn.ai/docs).

### Contribuer

Les contributions des dÃ©veloppeurs, rÃ©dacteurs et de toute personne intÃ©ressÃ©e sont les bienvenues. Commencez par le [guide de contribution](/CONTRIBUTING.md) pour la configuration de l'environnement, les standards de code et l'ouverture d'une pull request. Consultez [RELEASING.md](../RELEASING.md) pour le processus de release de l'extension VS Code et de la CLI, et [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) pour le plugin JetBrains.

Veuillez lire notre [Code de conduite](/CODE_OF_CONDUCT.md) avant de participer.

### Licence

MIT. Vous pouvez utiliser, modifier et distribuer ce code, y compris commercialement, tant que vous conservez les mentions d'attribution et de licence. Voir [License](/LICENSE).

### FAQ

<details>
<summary>D'oÃ¹ vient Teklrn CLI ?</summary>

Teklrn CLI est un fork d'[OpenCode](https://github.com/anomalyco/opencode), amÃ©liorÃ© pour fonctionner au sein de la plateforme d'ingÃ©nierie agentique Teklrn.

</details>

---

**Rejoindre la communautÃ©** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
