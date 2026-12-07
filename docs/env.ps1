# ============================================================================
#  env.ps1 — Dread Delusion Android port: окружение сессии
#  Всё состояние ТОЛЬКО на диске F:. Диск C: не трогаем.
#  Использование:  . 'F:\slopai\test 1\env.ps1'
# ============================================================================

# --- Корень проекта ---------------------------------------------------------
$ROOT = 'F:\slopai\test 1'
$REPO = Join-Path $ROOT 'dread-delusion-mobile-port'
$GAME = 'F:\SteamLibrary\steamapps\common\Dread Delusion\windows_content'
$DATA = Join-Path $GAME 'Dread Delusion_Data'
$DUMP = Join-Path $ROOT 'il2cpp-dump'
$TOOLS = Join-Path $ROOT 'tools'

# --- Временные и кэширующие директории (только F:) ---------------------------
$TMP    = Join-Path $ROOT 'tmp'
$CACHE  = Join-Path $ROOT 'cache'
$CONFIG = Join-Path $ROOT 'config'
$DATA_DIR = Join-Path $ROOT 'data'
$EXTRACTED = Join-Path $ROOT 'extracted'
$DOCS   = Join-Path $ROOT 'docs'

foreach ($d in @($TMP, $CACHE, $CONFIG, $DATA_DIR, $EXTRACTED, $DOCS)) {
    if (-not (Test-Path -LiteralPath $d)) {
        New-Item -ItemType Directory -Path $d -Force | Out-Null
    }
}

$env:TEMP = $TMP
$env:TMP  = $TMP

$env:GH_CONFIG_DIR     = Join-Path $CONFIG 'gh'
$env:XDG_CACHE_HOME    = Join-Path $CACHE 'xdg'
$env:XDG_CONFIG_HOME   = Join-Path $CONFIG 'xdg'
$env:XDG_DATA_HOME     = Join-Path $DATA_DIR 'xdg'

$env:NUGET_PACKAGES    = Join-Path $CACHE 'nuget'
$env:DOTNET_CLI_HOME   = Join-Path $DATA_DIR 'dotnet'
$env:PIP_CACHE_DIR     = Join-Path $CACHE 'pip'
$env:PYTHONUSERBASE    = Join-Path $DATA_DIR 'python'
$env:npm_config_cache  = Join-Path $CACHE 'npm'

foreach ($d in @($env:GH_CONFIG_DIR, $env:XDG_CACHE_HOME, $env:XDG_CONFIG_HOME,
                 $env:XDG_DATA_HOME, $env:NUGET_PACKAGES, $env:DOTNET_CLI_HOME,
                 $env:PIP_CACHE_DIR, $env:PYTHONUSERBASE, $env:npm_config_cache)) {
    if (-not (Test-Path -LiteralPath $d)) {
        New-Item -ItemType Directory -Path $d -Force | Out-Null
    }
}

# --- Поведение git / gh: никакого интерактива, никаких запросов -------------
$env:GIT_TERMINAL_PROMPT = '0'
$env:GH_PROMPT_DISABLED  = '1'

# --- Телеметрия выключена ---------------------------------------------------
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
$env:DOTNET_NOLOGO = '1'
$env:POWERSHELL_TELEMETRY_OPTOUT = '1'
$env:AZURE_CORE_ONLY_SHOW_ERRORS = '1'

# --- PATH: gh в приоритете --------------------------------------------------
$GH_BIN = Join-Path $TOOLS 'gh\bin'
if (Test-Path -LiteralPath $GH_BIN) {
    if (($env:PATH -split [IO.Path]::PathSeparator) -notcontains $GH_BIN) {
        $env:PATH = $GH_BIN + [IO.Path]::PathSeparator + $env:PATH
    }
}

# --- Удобные алиасы ---------------------------------------------------------
Set-Alias -Name 'rip' -Value Invoke-Item -ErrorAction SilentlyContinue

Write-Host "[env] ROOT=$ROOT"
Write-Host "[env] REPO=$REPO"
Write-Host "[env] DUMP=$DUMP"
Write-Host "[env] TEMP=$env:TEMP  CACHE=$env:PIP_CACHE_DIR"
Write-Host "[env] gh: $(if (Test-Path (Join-Path $GH_BIN 'gh.exe')) { 'ok' } else { 'MISSING' })"