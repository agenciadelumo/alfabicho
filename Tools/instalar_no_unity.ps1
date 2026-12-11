# Alfabicho: cria o projeto Unity e deixa tudo pronto pela Unity CLI.
#
# Uso (PowerShell, dentro da pasta do Alfabicho que você descompactou):
#   powershell -ExecutionPolicy Bypass -File .\Tools\instalar_no_unity.ps1
# Opções:
#   -Destino C:\game          pasta onde o projeto Unity será criado
#   -Editor  6000.6.4f1       versão do Editor (a mesma instalada no Unity Hub)
#   -Abrir                    abre o Editor no final, já pronto para dar Play

param(
    [string]$Destino = "C:\game",
    [string]$Nome = "Alfabicho",
    [string]$Editor = "6000.6.4f1",
    [switch]$Abrir
)

$ErrorActionPreference = "Stop"
$origem = Split-Path -Parent $PSScriptRoot          # pasta do Alfabicho (a que tem Assets\_Project)
$projeto = Join-Path $Destino $Nome

function Passo($texto) { Write-Host "`n==> $texto" -ForegroundColor Cyan }

# 1. Unity CLI instalada?
Passo "Conferindo a Unity CLI"
if (-not (Get-Command unity -ErrorAction SilentlyContinue)) {
    Write-Host "A Unity CLI não foi encontrada. Instale pelo Unity Hub (ou https://unity.com/cli) e abra um novo PowerShell." -ForegroundColor Red
    exit 1
}
unity --version

# 2. Projeto Unity 2D (URP), sem nuvem
if (-not (Test-Path (Join-Path $projeto "ProjectSettings"))) {
    Passo "Criando o projeto $Nome em $Destino (Unity $Editor, Universal 2D)"
    New-Item -ItemType Directory -Force -Path $Destino | Out-Null
    unity projects create $Nome --output-dir $Destino --editor-version $Editor --template com.unity.template.universal-2d --no-cloud
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Não consegui criar o projeto. Se a versão $Editor não estiver instalada, rode de novo com -Editor <sua versão>." -ForegroundColor Red
        exit $LASTEXITCODE
    }
} else {
    Passo "Projeto já existe em ${projeto}: só vou atualizar os arquivos do jogo"
}

# 3. Copia o jogo (código, arte, sons, dados e vídeos)
Passo "Copiando Assets\_Project e Assets\StreamingAssets"
foreach ($pasta in @("_Project", "StreamingAssets")) {
    $de = Join-Path $origem "Assets\$pasta"
    if (Test-Path $de) {
        robocopy $de (Join-Path $projeto "Assets\$pasta") /E /NFL /NDL /NJH /NJS /NP | Out-Null
        if ($LASTEXITCODE -ge 8) { Write-Host "Falha ao copiar $pasta" -ForegroundColor Red; exit 1 }
    }
}
$global:LASTEXITCODE = 0

# 4. Pacote Pipeline (deixa a CLI conversar com o Editor aberto)
Passo "Conferindo o pacote com.unity.pipeline"
unity pipeline install --project-path $projeto
if ($LASTEXITCODE -ne 0) { Write-Host "(aviso) pipeline install falhou; o resto continua." -ForegroundColor Yellow; $global:LASTEXITCODE = 0 }

# 5. Prepara tudo em modo batch: TMP Essentials, nome/ícone/orientação e a cena principal
Passo "Preparando o projeto (TMP, dados do produto, cena principal)"
unity run $projeto --editor-version $Editor --timeout 900 --log-file (Join-Path $projeto "preparar.log") -- -executeMethod JogoDasSilabas.EditorTools.MenuJogo.PrepararProjeto
if ($LASTEXITCODE -ne 0) {
    Write-Host "A preparação terminou com erro. Veja $projeto\preparar.log" -ForegroundColor Red
    exit $LASTEXITCODE
}

Passo "Pronto! Projeto em ${projeto}"
Write-Host "Abra pelo Unity Hub (ou rode com -Abrir) e aperte Play na cena Assets/_Project/Scenes/Principal."

# 6. Opcional: abre o Editor e confere o console
if ($Abrir) {
    Passo "Abrindo o Editor"
    unity open $projeto --until-ready --timeout 900
    unity command console status --project-path $projeto
}
