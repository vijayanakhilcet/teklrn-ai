<p align="center">
  <a href="../README.md">English</a> | <a href="README.zh.md">ç®€ä½“ä¸­æ–‡</a> | <a href="README.zht.md">ç¹é«”ä¸­æ–‡</a> | <a href="README.ko.md">í•œêµ­ì–´</a> | <a href="README.de.md">Deutsch</a> | EspaÃ±ol | <a href="README.fr.md">FranÃ§ais</a> | <a href="README.it.md">Italiano</a> | <a href="README.da.md">Dansk</a> | <a href="README.ja.md">æ—¥æœ¬èªž</a> | <a href="README.pl.md">Polski</a> | <a href="README.ru.md">Ð ÑƒÑÑÐºÐ¸Ð¹</a> | <a href="README.bs.md">Bosanski</a> | <a href="README.ar.md">Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©</a> | <a href="README.no.md">Norsk</a> | <a href="README.br.md">PortuguÃªs (Brasil)</a> | <a href="README.th.md">à¹„à¸—à¸¢</a> | <a href="README.tr.md">TÃ¼rkÃ§e</a> | <a href="README.uk.md">Ð£ÐºÑ€Ð°Ñ—Ð½ÑÑŒÐºÐ°</a> | <a href="README.bn.md">à¦¬à¦¾à¦‚à¦²à¦¾</a> | <a href="README.gr.md">Î•Î»Î»Î·Î½Î¹ÎºÎ¬</a> | <a href="README.vi.md">Tiáº¿ng Viá»‡t</a>
</p>

<p align="center">
  <a href="https://teklrn.ai"><img width="250" alt="Teklrn AI logo" src="https://github.com/user-attachments/assets/bdb0c174-b9fd-40ad-a47b-f3aab9b54e8d" /></a>
</p>

<p align="center">El agente de programaciÃ³n de cÃ³digo abierto para construir con IA en VS Code, JetBrains o la CLI.</p>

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

Teklrn AI es un agente de programaciÃ³n con IA que te acompaÃ±a en todos los lugares donde trabajas: [VS Code](https://teklrn.ai/landing/vs-code), [JetBrains](https://teklrn.ai/features/jetbrains-native) y la [CLI](https://teklrn.ai/cli). Es de cÃ³digo abierto y tiene precios abiertos. Puedes elegir entre mÃ¡s de 500 modelos, cambiar entre ellos a mitad de una tarea y pagar la tarifa del proveedor del modelo sin recargos. No necesitas claves de API para empezar.

### InstalaciÃ³n

Elige dÃ³nde quieres ejecutar Teklrn.

<details open>
<summary><strong>VS Code</strong></summary>

<br>

Instala directamente la [extensiÃ³n Teklrn AI](vscode:extension/kilocode.kilo-code), o descÃ¡rgala desde [VS Code Marketplace](https://marketplace.visualstudio.com/items?itemName=kilocode.Teklrn-Code). Crea una cuenta y tendrÃ¡s acceso a mÃ¡s de 500 modelos, incluidos GPT-5.5, Claude Opus 4.7, Claude Sonnet 4.6 y Gemini 3.1 Pro Preview, todos con precios del proveedor.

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

Luego ejecuta `teklrn` en cualquier directorio de proyecto para empezar.

</details>

<details>
<summary><strong>JetBrains</strong></summary>

<br>

Instala el [plugin Teklrn AI](https://plugins.jetbrains.com/plugin/28350-kilo-code) desde JetBrains Marketplace, o busca "Teklrn AI" en `Settings â†’ Plugins` dentro de cualquier IDE de JetBrains.

</details>

<details>
<summary><strong>Cloud Agent</strong></summary>

<br>

Ejecuta Teklrn desde la web, sin necesitar una mÃ¡quina local, en [app.kilo.ai/cloud](https://app.kilo.ai/cloud).

</details>

<details>
<summary><strong>Revisiones de cÃ³digo</strong></summary>

<br>

Configura revisiones automÃ¡ticas de cÃ³digo con IA en tus pull requests en [app.kilo.ai/code-reviews](https://app.kilo.ai/code-reviews).

</details>

<details>
<summary>Instalar la CLI desde GitHub Releases (binarios)</summary>

Descarga el binario mÃ¡s reciente desde la [pÃ¡gina de Releases](https://github.com/Teklrn-Org/kilocode/releases).

| Plataforma | Recurso |
|---|---|
| Windows (la mayorÃ­a de PCs) | `teklrn-windows-x64.zip` |
| macOS (Apple Silicon) | `teklrn-darwin-arm64.zip` |
| macOS (Intel) | `teklrn-darwin-x64.zip` |
| Linux x64 | `teklrn-linux-x64.tar.gz` |
| Linux ARM | `teklrn-linux-arm64.tar.gz` |

Notas: `x64-baseline` es una compilaciÃ³n de compatibilidad para CPUs antiguas sin AVX. `musl` es la compilaciÃ³n enlazada estÃ¡ticamente para Alpine o imÃ¡genes Docker mÃ­nimas sin glibc. `teklrn-vscode-*.vsix` es el paquete de extensiÃ³n de VS Code, no la CLI. Los archivos `Source code` son para compilar desde el cÃ³digo fuente.

</details>

### Agents

Teklrn incluye agents especializados entre los que puedes cambiar segÃºn la tarea. TambiÃ©n puedes crear tus propios agents personalizados.

- **Code** - El predeterminado. Implementa y edita cÃ³digo a partir de lenguaje natural.
- **Plan** - DiseÃ±a la arquitectura y escribe planes de implementaciÃ³n antes de que se escriba cÃ³digo.
- **Ask** - Responde preguntas sobre tu base de cÃ³digo sin tocar archivos.
- **Debug** - Diagnostica y rastrea problemas.
- **Review** - Revisa tus cambios y detecta problemas de rendimiento, seguridad, estilo y cobertura de pruebas.

MÃ¡s informaciÃ³n sobre [agents y agents personalizados](https://teklrn.ai/docs/code-with-ai/agents/using-agents).

### QuÃ© hace

- **GeneraciÃ³n de cÃ³digo** desde lenguaje natural, en varios archivos.
- **Autocompletado en lÃ­nea** con sugerencias ghost-text y Tab para aceptar.
- **AutoverificaciÃ³n** para que el agente revise y corrija su propio trabajo.
- **Control de terminal y navegador** para ejecutar comandos y automatizar la web.
- **Marketplace MCP** para encontrar y conectar servidores MCP que amplÃ­an lo que el agente puede hacer.
- **MÃ¡s de 500 modelos** con cambio a mitad de tarea, para ajustar latencia, costo y razonamiento al trabajo.

### Modo autÃ³nomo (CI/CD)

Ejecuta `kilo run` con `--auto` para operar de forma totalmente autÃ³noma y sin prompts, pensado para pipelines CI/CD:

```bash
kilo run --auto "run tests and fix any failures"
```

`--auto` desactiva todos los prompts de permisos y permite que el agente ejecute cualquier acciÃ³n sin confirmaciÃ³n. Ãšsalo solo en entornos de confianza.

### DocumentaciÃ³n

Para configuraciÃ³n y todo lo demÃ¡s, consulta la [documentaciÃ³n](https://teklrn.ai/docs).

### Contribuir

Las contribuciones de desarrolladores, escritores y cualquier persona son bienvenidas. Empieza con la [GuÃ­a de contribuciÃ³n](/CONTRIBUTING.md) para la configuraciÃ³n del entorno, los estÃ¡ndares de cÃ³digo y cÃ³mo abrir un pull request. Consulta [RELEASING.md](../RELEASING.md) para el proceso de lanzamiento de la extensiÃ³n de VS Code y la CLI, y [packages/teklrn-jetbrains/RELEASING.md](../packages/teklrn-jetbrains/RELEASING.md) para el plugin de JetBrains.

Lee nuestro [CÃ³digo de conducta](/CODE_OF_CONDUCT.md) antes de participar.

### Licencia

MIT. Puedes usar, modificar y distribuir este cÃ³digo, incluso comercialmente, siempre que conserves los avisos de atribuciÃ³n y licencia. Consulta [License](/LICENSE).

### FAQ

<details>
<summary>Â¿De dÃ³nde viene Teklrn CLI?</summary>

Teklrn CLI es un fork de [OpenCode](https://github.com/anomalyco/opencode), mejorado para funcionar dentro de la plataforma de ingenierÃ­a agÃ©ntica de Teklrn.

</details>

---

**Ãšnete a la comunidad** [Discord](https://teklrn.ai/discord) | [X](https://x.com/kilocode) | [Reddit](https://www.reddit.com/r/kilocode/)
