<#
.SYNOPSIS
    Rebrand a freshly downloaded Kilo codebase to "Teklrn AI".

.DESCRIPTION
    Idempotent. Safe to run after every `git pull` of upstream Kilo.

    Default (brand pass):
      - Rewrites user-visible product name / branding strings in text files.
      - Regenerates the logo, favicon and app icons as Teklrn AI artwork.
      - Masks build-critical identifiers (package scopes, the `kilo` binary,
        KILO_* env vars, config paths) so the project still builds.

    -Deep:
      - Also rewrites identifiers, package scopes and file/dir names.
      - WARNING: this WILL break builds that depend on the published
        @kilocode/* packages or the `kilo` binary. Use only if you also
        rename/republish those. A report of remaining occurrences is printed.

    -WhatIf: show what would change without writing anything.

.PARAMETER Root
    Repo root. Defaults to the parent of this script's directory.

.PARAMETER Deep
    Rewrite identifiers and file/dir names too (see -Deep above).

.PARAMETER WhatIf
    Dry run.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File script/rebrand-teklrn.ps1
    powershell -ExecutionPolicy Bypass -File script/rebrand-teklrn.ps1 -Deep
    powershell -ExecutionPolicy Bypass -File script/rebrand-teklrn.ps1 -WhatIf
#>
[CmdletBinding()]
param(
    [string]$Root,
    [switch]$Deep,
    [switch]$WhatIf
)

$ErrorActionPreference = 'Stop'

# ---------------------------------------------------------------------------
# Config
# ---------------------------------------------------------------------------

if (-not $Root) {
    $Root = Split-Path -Parent $PSScriptRoot
}
$Root = (Resolve-Path -LiteralPath $Root).Path

# Directories never touched.
$excludeDirs = @(
    '.git', '.hg', '.svn',
    'node_modules', 'dist', 'out', 'build', 'bin', 'obj',
    '.turbo', '.next', '.nuxt', '.svelte-kit',
    '.kilo', '.kilocode', '.opencode',
    'worktrees', '.vs', '.idea'
)

# File extensions treated as text (everything else is skipped as binary).
$textExt = @(
    '.ts', '.tsx', '.js', '.jsx', '.mjs', '.cjs', '.json', '.jsonc',
    '.md', '.mdx', '.markdown', '.txt', '.yml', '.yaml', '.toml',
    '.xml', '.vsct', '.vsixmanifest', '.csproj', '.sln', '.props', '.targets',
    '.html', '.htm', '.css', '.scss', '.sass', '.less',
    '.sh', '.ps1', '.psm1', '.bat', '.cmd',
    '.py', '.rb', '.go', '.rs', '.java', '.kt', '.kts', '.gradle',
    '.cs', '.c', '.h', '.cpp', '.hpp', '.sql', '.graphql', '.gql',
    '.env', '.ini', '.cfg', '.conf', '.properties',
    '.svg', '.markdoc', '.nix'
)

# Build-safe extensions used by the DEFAULT pass. Only docs + vector art are
# rewritten, so source code, package manifests and config are never touched and
# builds are unaffected. -Deep uses the full $textExt set instead.
$safeExt = @('.md', '.mdx', '.markdown', '.txt', '.svg')

# File names never edited (lockfiles / generated / this script).
$excludeFiles = @(
    'bun.lock', 'package-lock.json', 'pnpm-lock.yaml', 'yarn.lock',
    'Cargo.lock', 'poetry.lock', 'go.sum',
    'rebrand-teklrn.ps1'
)

# Tokens that must survive the default brand pass (build-critical).
# They are masked with sentinels before replacement and restored after.
$protected = @(
    '@kilocode',       # npm scope of published packages
    'kilocode',        # scope without @
    'KILO_',           # env var prefix (KILO_SERVER_PASSWORD, ...)
    'kilo-code',       # published VS Code extension id
    'kilo_jetbrains',  # Gradle module names
    '.kilo',           # config dir
    'kilo.json',       # config file
    'kilo serve',
    'kilo run',
    'kilocode_change'  # merge marker
)

# Ordered display-name replacements (longest / most specific first).
# Arrays of [find, replace] pairs (case-sensitive, unlike hashtables).
$brandMap = @(
    @('Kilo Code', 'Teklrn AI'),
    @('KiloCode',  'TeklrnAI'),
    @('Kilo',      'Teklrn'),
    @('kilo',      'teklrn'),
    @('KILO',      'TEKLRN')
)

# Ordered identifier replacements (only used with -Deep).
$deepMap = @(
    @('kilocode', 'teklrnai'),
    @('KiloCode', 'TeklrnAI'),
    @('kilo',     'teklrn'),
    @('Kilo',     'Teklrn'),
    @('KILO',     'TEKLRN')
)

# ---------------------------------------------------------------------------
# Helpers
# ---------------------------------------------------------------------------

$script:changedText = 0
$script:changedIcon = 0
$script:scanned     = 0

function Test-Excluded([string]$path) {
    foreach ($seg in $excludeDirs) {
        if ($path -match [regex]::Escape("\$seg\")) { return $true }
    }
    return $false
}

function Mask([string]$text) {
    for ($i = 0; $i -lt $protected.Count; $i++) {
        $text = $text.Replace($protected[$i], "§§P${i}§§")
    }
    return $text
}

function Unmask([string]$text) {
    for ($i = 0; $i -lt $protected.Count; $i++) {
        $text = $text.Replace("§§P${i}§§", $protected[$i])
    }
    return $text
}

function Apply-Map([string]$text, $map) {
    $out = Mask $text
    foreach ($pair in $map) {
        $out = $out.Replace($pair[0], $pair[1])
    }
    return (Unmask $out)
}

# --- Teklrn AI artwork -----------------------------------------------------

function New-TeklrnSvg([string]$fg) {
    return @"
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100" role="img" aria-label="Teklrn AI">
  <rect width="100" height="100" rx="22" fill="#0b1020"/>
  <rect x="10" y="10" width="80" height="80" rx="16" fill="none" stroke="$fg" stroke-width="4"/>
  <path d="M30 34h40v10H55v30H45V44H30z" fill="$fg"/>
</svg>
"@
}

function Set-TeklrnIcon([string]$path, [switch]$Raster) {
    $dir = Split-Path -Parent $path
    if (-not (Test-Path -LiteralPath $dir)) {
        New-Item -ItemType Directory -Force -Path $dir | Out-Null
    }

    Set-Content -LiteralPath $path -Value (New-TeklrnSvg '#e6edf3') -Encoding UTF8
    $script:changedIcon++

    if (-not $Raster) { return }

    # Raster (png/ico) generated from the same mark via System.Drawing.
    try {
        Add-Type -AssemblyName System.Drawing
        $bmp = New-Object System.Drawing.Bitmap 256, 256
        $g = [System.Drawing.Graphics]::FromImage($bmp)
        $g.SmoothingMode = 'AntiAlias'
        $g.Clear([System.Drawing.ColorTranslator]::FromHtml('#0b1020'))
        $brush = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#e6edf3'))
        $font = New-Object System.Drawing.Font 'Segoe UI', 120, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
        $fmt = New-Object System.Drawing.StringFormat
        $fmt.Alignment = 'Center'; $fmt.LineAlignment = 'Center'
        $g.DrawString('T', $font, $brush, (New-Object System.Drawing.RectangleF 0, 0, 256, 256), $fmt)
        $g.Dispose()

        if ($path -match '\.ico$') {
            $png = New-Object System.IO.MemoryStream
            $bmp.Save($png, [System.Drawing.Imaging.ImageFormat]::Png)
            $bytes = $png.ToArray()
            $ms = New-Object System.IO.MemoryStream
            $bw = New-Object System.IO.BinaryWriter($ms)
            $bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]1)   # ICO header
            $bw.Write([Byte]0); $bw.Write([Byte]0)                              # 256 -> 0
            $bw.Write([UInt16]0); $bw.Write([UInt16]0)                          # colors, reserved
            $bw.Write([UInt16]32); $bw.Write([UInt16]0)                         # bpp, planes
            $bw.Write([UInt32]$bytes.Length); $bw.Write([UInt32]22)             # size, offset
            $bw.Write($bytes); $bw.Flush()
            [System.IO.File]::WriteAllBytes($path, $ms.ToArray())
        }
        else {
            $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
        }
        $bmp.Dispose()
    }
    catch {
        Write-Host "  [warn] could not rasterize $path : $($_.Exception.Message)"
    }
}

# ---------------------------------------------------------------------------
# 1. Text pass
# ---------------------------------------------------------------------------

Write-Host "Rebranding '$Root'  (deep=$Deep, whatif=$WhatIf)" -ForegroundColor Cyan
$map = if ($Deep) { $deepMap } else { $brandMap }
$ext = if ($Deep) { $textExt } else { $safeExt }

Get-ChildItem -LiteralPath $Root -Recurse -File -ErrorAction SilentlyContinue | ForEach-Object {
    $p = $_.FullName
    if (Test-Excluded $p) { return }
    if ($excludeFiles -contains $_.Name) { return }
    if ($ext -notcontains $_.Extension.ToLower()) { return }

    $script:scanned++
    $raw = Get-Content -LiteralPath $p -Raw -ErrorAction SilentlyContinue
    if ($null -eq $raw) { return }

    $new = Apply-Map $raw $map
    if ($new -ne $raw) {
        $script:changedText++
        if ($WhatIf) {
            Write-Host "  [would edit] $($_.FullName.Substring($Root.Length))"
        }
        else {
            Set-Content -LiteralPath $p -Value $new -Encoding UTF8 -NoNewline
        }
    }
}

# ---------------------------------------------------------------------------
# 2. Icon pass
# ---------------------------------------------------------------------------

$iconTargets = @(
    @{ path = "$Root\logo.png";                                              raster = $true },
    @{ path = "$Root\packages\kilo-console\public\favicon.svg";              raster = $false },
    @{ path = "$Root\packages\kilo-console\public\favicon.ico";              raster = $true },
    @{ path = "$Root\packages\kilo-console\public\kilo-logo.svg";            raster = $false },
    @{ path = "$Root\packages\kilo-docs\public\favicon\favicon.svg";         raster = $false },
    @{ path = "$Root\packages\kilo-docs\public\favicon\favicon.ico";         raster = $true },
    @{ path = "$Root\packages\kilo-docs\public\favicon\apple-touch-icon.png";raster = $true },
    @{ path = "$Root\packages\kilo-docs\public\img\logo.svg";                raster = $false },
    @{ path = "$Root\packages\kilo-docs\public\img\kilo-v1.svg";             raster = $false },
    @{ path = "$Root\packages\kilo-docs\public\img\kilo-v1-white.svg";       raster = $false }
)

foreach ($t in $iconTargets) {
    if (-not (Test-Path -LiteralPath $t.path)) { continue }
    if ($WhatIf) { Write-Host "  [would replace icon] $($t.path.Substring($Root.Length))"; continue }
    Set-TeklrnIcon $t.path -Raster:$t.raster
}

# ---------------------------------------------------------------------------
# 3. Optional file / directory rename (deep only)
# ---------------------------------------------------------------------------

if ($Deep -and -not $WhatIf) {
    # Rename deepest-first so parent renames don't invalidate child paths.
    $items = Get-ChildItem -LiteralPath $Root -Recurse -Force -ErrorAction SilentlyContinue |
        Where-Object { -not (Test-Excluded $_.FullName) -and ($excludeFiles -notcontains $_.Name) -and ($_.Name -match '(?i)kilo') } |
        Sort-Object { $_.FullName.Length } -Descending

    foreach ($it in $items) {
        $newName = $it.Name -replace '(?i)kilo', 'teklrn'
        if ($newName -eq $it.Name) { continue }
        Write-Host "  [rename] $($it.FullName.Substring($Root.Length)) -> $newName"
        Rename-Item -LiteralPath $it.FullName -NewName $newName
    }
}

# ---------------------------------------------------------------------------
# 4. Verification report
# ---------------------------------------------------------------------------

Write-Host ""
Write-Host "Scanned text files : $script:scanned" -ForegroundColor Green
Write-Host "Edited text files  : $script:changedText" -ForegroundColor Green
Write-Host "Replaced icons     : $script:changedIcon" -ForegroundColor Green
Write-Host ""

$remaining = Get-ChildItem -LiteralPath $Root -Recurse -File -ErrorAction SilentlyContinue |
    Where-Object { -not (Test-Excluded $_.FullName) -and ($excludeFiles -notcontains $_.Name) -and ($textExt -contains $_.Extension.ToLower()) } |
    Select-String -Pattern '(?i)kilo' -List -ErrorAction SilentlyContinue

if ($remaining) {
    Write-Host "Remaining 'kilo' references (expected for build-critical tokens in default mode):" -ForegroundColor Yellow
    $remaining | ForEach-Object { Write-Host "  $($_.Path.Substring($Root.Length)):$($_.LineNumber)" }
    Write-Host ""
    Write-Host "Run with -Deep to also rewrite identifiers/names (may break the build)." -ForegroundColor Yellow
}
else {
    Write-Host "No 'kilo' references remain in text files." -ForegroundColor Green
}