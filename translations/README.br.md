<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | <a href="README.es.md">EspaÃ±ol</a> | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | PortuguÃªs (Brasil) | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">O agente de programaÃ§Ã£o open source para criar com IA no VS Code, JetBrains ou CLI.</p>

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

Teklrn AI Ã© um agente de programaÃ§Ã£o com IA que acompanha vocÃª em todos os lugares onde trabalha: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) e [CLI](https://teklrn.ai/cli). Ã‰ open source e tem preÃ§os abertos. VocÃª escolhe entre mais de 500 modelos, alterna entre eles no meio da tarefa e paga a tarifa do provedor do modelo sem acrÃ©scimo. NÃ£o sÃ£o necessÃ¡rias chaves de API para comeÃ§ar.

### InstalaÃ§Ã£o

Escolha onde vocÃª quer executar o Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Instale a [extensÃ£o Teklrn AI](vscode:extension/kilocode.kilo-code) diretamente ou baixe pelo [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Crie uma conta e vocÃª terÃ¡ acesso a mais de 500 modelos, incluindo GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 e Gemini 3.1 Pro Preview, todos com preÃ§o do provedor.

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

Depois execute `teklrn` em qualquer diretÃ³rio de projeto para comeÃ§ar.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Instale o [plugin Teklrn AI](https://plugins.jetbrains.com/plugin/28350-kilo-code) pelo JetBrains Marketplace ou procure por "Teklrn AI" em `Settings â†’ Plugins` dentro de qualquer IDE JetBrains.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Execute o Teklrn pela web, sem mÃ¡quina local, em [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>RevisÃµes de cÃ³digo</strong></summary>

<br>

Configure revisÃµes automÃ¡ticas de cÃ³digo com IA nos seus pull requests em [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Instalar a CLI pelo GitHub Releases (binÃ¡rios)</summary>

Baixe o binÃ¡rio mais recente na [pÃ¡gina de Releases](https://github.com/Teklrn-Org/kilocode/releases).

| Plataforma | Asset |
|---|---|
| Windows (a maioria dos PCs) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Notas: `x64-baseline` Ã© uma build de compatibilidade para CPUs antigas sem AVX. `musl` Ã© a build com link estÃ¡tico para Alpine ou imagens Docker mÃ­nimas sem glibc. `teklrn-vscode-*.vsix` Ã© o pacote da extensÃ£o VS Code, nÃ£o a CLI. Arquivos `Source code` sÃ£o para compilar a partir do cÃ³digo-fonte.

</details>

### Agents

Teklrn vem com agents especializados para vocÃª alternar dependendo da tarefa. VocÃª tambÃ©m pode criar seus prÃ³prios agents personalizados.

- **Code** - O padrÃ£o. Implementa e edita cÃ³digo a partir de linguagem natural.
- **Plan** - Desenha a arquitetura e escreve planos de implementaÃ§Ã£o antes de qualquer cÃ³digo ser escrito.
- **Ask** - Responde perguntas sobre sua base de cÃ³digo sem tocar nos arquivos.
- **Debug** - Soluciona e rastreia problemas.
- **Review** - Revisa suas mudanÃ§as e aponta problemas de performance, seguranÃ§a, estilo e cobertura de testes.

Saiba mais sobre [agents e agents personalizados](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### O que ele faz

- **GeraÃ§Ã£o de cÃ³digo** a partir de linguagem natural, em vÃ¡rios arquivos.
- **Autocomplete inline** com sugestÃµes ghost-text e Tab para aceitar.
- **AutoverificaÃ§Ã£o** para que o agente revise e corrija o prÃ³prio trabalho.
- **Controle de terminal e navegador** para executar comandos e automatizar a web.
- **Marketplace MCP** para encontrar e conectar servidores MCP que ampliam o que o agente pode fazer.
- **Mais de 500 modelos** com alternÃ¢ncia no meio da tarefa, para combinar latÃªncia, custo e raciocÃ­nio com o trabalho.

### Modo autÃ´nomo (CI/CD)

Execute `kilo run` com `--auto` para operaÃ§Ã£o totalmente autÃ´noma e sem prompts, criada para pipelines CI/CD:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` desativa todos os prompts de permissÃ£o e permite que o agente execute qualquer aÃ§Ã£o sem confirmaÃ§Ã£o. Use apenas em ambientes confiÃ¡veis.

### DocumentaÃ§Ã£o

Para configuraÃ§Ã£o e todo o resto, consulte a [documentaÃ§Ã£o](https://teklrn.ai/docs).

### Contribuindo

ContribuiÃ§Ãµes sÃ£o bem-vindas de desenvolvedores, escritores e qualquer pessoa. Comece pelo [Contributing Guide](/CONTRIBUTING.md) para configurar o ambiente, conhecer os padrÃµes de cÃ³digo e abrir um pull request. Consulte [RELEASING.md](../RELEASING.md) para o processo de release da extensÃ£o VS Code e da CLI, e [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) para o plugin JetBrains.

Leia nosso [Code of Conduct](/CODE_OF_CONDUCT.md) antes de participar.

### LicenÃ§a

MIT. VocÃª pode usar, modificar e distribuir este cÃ³digo, inclusive comercialmente, desde que mantenha os avisos de atribuiÃ§Ã£o e licenÃ§a. Consulte [License](/LICENSE).

### FAQ

<details>
<summary>De onde veio o Teklrn CLI?</summary>

Teklrn CLI Ã© um fork do [OpenCode](https://github.com/anomalyco/opencode), aprimorado para funcionar dentro da plataforma de engenharia agÃªntica da Teklrn.

</details>

---

**Participe da comunidade** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
