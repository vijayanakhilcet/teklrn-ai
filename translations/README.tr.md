<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | TÃ¼rkÃ§e | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">VS Code, JetBrains veya CLI'de AI ile geliÅŸtirme yapmak iÃ§in aÃ§Ä±k kaynak kodlama ajanÄ±.</p>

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

Teklrn AI, Ã§alÄ±ÅŸtÄ±ÄŸÄ±nÄ±z her yerde size eÅŸlik eden bir AI kodlama ajanÄ±dÄ±r: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) ve [CLI](https://teklrn.ai/cli). AÃ§Ä±k kaynaktÄ±r ve aÃ§Ä±k fiyatlandÄ±rma sunar. 500'den fazla model arasÄ±ndan seÃ§im yapabilir, gÃ¶rev sÄ±rasÄ±nda model deÄŸiÅŸtirebilir ve hiÃ§bir ek Ã¼cret olmadan model saÄŸlayÄ±cÄ±sÄ±nÄ±n fiyatÄ±nÄ± Ã¶dersiniz. BaÅŸlamak iÃ§in API anahtarÄ± gerekmez.

### Kurulum

Teklrn'yu nerede Ã§alÄ±ÅŸtÄ±rmak istediÄŸinizi seÃ§in.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

[Teklrn AI uzantÄ±sÄ±nÄ±](vscode:extension/kilocode.kilo-code) doÄŸrudan kurun veya [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code) Ã¼zerinden edinin. Bir hesap oluÅŸturduÄŸunuzda GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 ve Gemini 3.1 Pro Preview dahil 500'den fazla modele saÄŸlayÄ±cÄ± fiyatÄ±yla eriÅŸebilirsiniz.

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

ArdÄ±ndan baÅŸlamak iÃ§in herhangi bir proje dizininde `teklrn` Ã§alÄ±ÅŸtÄ±rÄ±n.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

[Teklrn AI eklentisini](https://plugins.jetbrains.com/plugin/28350-kilo-code) JetBrains Marketplace'ten kurun veya herhangi bir JetBrains IDE iÃ§inde `Settings â†’ Plugins` bÃ¶lÃ¼mÃ¼nde "Teklrn AI" arayÄ±n.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Teklrn'yu yerel makine gerekmeden web Ã¼zerinden [app.kilo.ai/cloud](https://app.kilo.ai/cloud) adresinde Ã§alÄ±ÅŸtÄ±rÄ±n.

</details>

<details>
<summary><strong>Kod Ä°ncelemeleri</strong></summary>

<br>

Pull request'leriniz iÃ§in otomatik AI kod incelemelerini [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews) adresinde ayarlayÄ±n.

</details>

<details>
<summary>CLI'yi GitHub Releases Ã¼zerinden kurun (ikili dosyalar)</summary>

En son ikili dosyayÄ± [Releases sayfasÄ±ndan](https://github.com/Teklrn-Org/kilocode/releases) indirin.

| Platform | Asset |
|---|---|
| Windows (Ã§oÄŸu PC) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Notlar: `x64-baseline`, AVX olmayan eski CPU'lar iÃ§in uyumluluk derlemesidir. `musl`, Alpine veya glibc olmayan minimal Docker imajlarÄ± iÃ§in statik baÄŸlÄ± derlemedir. `teklrn-vscode-*.vsix` CLI deÄŸil VS Code uzantÄ± paketidir. `Source code` arÅŸivleri kaynaktan derlemek iÃ§indir.

</details>

### Agents

Teklrn, gÃ¶reve gÃ¶re aralarÄ±nda geÃ§iÅŸ yapabileceÄŸiniz Ã¶zelleÅŸmiÅŸ agents ile gelir. Kendi Ã¶zel agents'larÄ±nÄ±zÄ± da oluÅŸturabilirsiniz.

- **Code** - VarsayÄ±lan. DoÄŸal dilden kod uygular ve dÃ¼zenler.
- **Plan** - Kod yazÄ±lmadan Ã¶nce mimari tasarlar ve uygulama planlarÄ± yazar.
- **Ask** - Dosyalara dokunmadan kod tabanÄ±nÄ±z hakkÄ±nda sorularÄ± yanÄ±tlar.
- **Debug** - SorunlarÄ± giderir ve izler.
- **Review** - DeÄŸiÅŸikliklerinizi inceler ve performans, gÃ¼venlik, stil ve test kapsamÄ± sorunlarÄ±nÄ± ortaya Ã§Ä±karÄ±r.

[Agents ve Ã¶zel agents](https://teklrn.ai/docs/code-with-ai/agents/using-agents) hakkÄ±nda daha fazla bilgi edinin.

### Ne yapar

- Birden Ã§ok dosyada doÄŸal dilden **kod Ã¼retimi**.
- Ghost-text Ã¶nerileri ve kabul etmek iÃ§in Tab ile **satÄ±r iÃ§i otomatik tamamlama**.
- AjanÄ±n kendi Ã§alÄ±ÅŸmasÄ±nÄ± inceleyip dÃ¼zeltmesi iÃ§in **Ã¶z denetim**.
- Komut Ã§alÄ±ÅŸtÄ±rmak ve web'i otomatikleÅŸtirmek iÃ§in **terminal ve tarayÄ±cÄ± kontrolÃ¼**.
- AjanÄ±n yapabileceklerini geniÅŸleten MCP sunucularÄ±nÄ± bulmak ve baÄŸlamak iÃ§in **MCP marketplace**.
- Gecikme, maliyet ve akÄ±l yÃ¼rÃ¼tmeyi iÅŸe uygun seÃ§mek iÃ§in gÃ¶rev sÄ±rasÄ±nda geÃ§iÅŸ destekli **500'den fazla model**.

### Otonom Mod (CI/CD)

CI/CD pipeline'larÄ± iÃ§in prompts olmadan tamamen otonom Ã§alÄ±ÅŸtÄ±rmak Ã¼zere `kilo run` komutunu `--auto` ile Ã§alÄ±ÅŸtÄ±rÄ±n:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` tÃ¼m izin istemlerini devre dÄ±ÅŸÄ± bÄ±rakÄ±r ve ajanÄ±n herhangi bir iÅŸlemi onay olmadan yÃ¼rÃ¼tmesine izin verir. YalnÄ±zca gÃ¼venilir ortamlarda kullanÄ±n.

### DokÃ¼mantasyon

YapÄ±landÄ±rma ve diÄŸer her ÅŸey iÃ§in [dokÃ¼mantasyona](https://teklrn.ai/docs) bakÄ±n.

### KatkÄ±da bulunma

GeliÅŸtiricilerden, yazarlardan ve herkesten katkÄ± bekliyoruz. Ortam kurulumu, kodlama standartlarÄ± ve pull request aÃ§ma hakkÄ±nda bilgi iÃ§in [Contributing Guide](/CONTRIBUTING.md) ile baÅŸlayÄ±n. VS Code uzantÄ±sÄ± ve CLI yayÄ±n sÃ¼reci iÃ§in [RELEASING.md](../RELEASING.md), JetBrains eklentisi iÃ§in [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) dosyasÄ±na bakÄ±n.

KatÄ±lmadan Ã¶nce lÃ¼tfen [Code of Conduct](/CODE_OF_CONDUCT.md) belgemizi okuyun.

### Lisans

MIT. AtÄ±f ve lisans bildirimlerini koruduÄŸunuz sÃ¼rece bu kodu ticari olarak da kullanabilir, deÄŸiÅŸtirebilir ve daÄŸÄ±tabilirsiniz. Bkz. [License](/LICENSE).

### FAQ

<details>
<summary>Teklrn CLI nereden geldi?</summary>

Teklrn CLI, Teklrn agentic engineering platformunda Ã§alÄ±ÅŸacak ÅŸekilde geliÅŸtirilmiÅŸ bir [OpenCode](https://github.com/anomalyco/opencode) fork'udur.

</details>

---

**TopluluÄŸa katÄ±lÄ±n** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
