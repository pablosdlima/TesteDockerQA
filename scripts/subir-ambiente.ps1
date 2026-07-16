param(
    [Parameter(Mandatory=$true)][string]$Branch
)

function Sanitizar-NomeBranch {
    param([string]$Branch)
    return ($Branch -replace '[\/\\]', '-').ToLower()
}

if (-not $env:GIT_TOKEN) {
    Write-Host "ERRO: variável de ambiente GIT_TOKEN não está definida." -ForegroundColor Red
    Write-Host "Configure com: setx GIT_TOKEN `"seu_token_aqui`"" -ForegroundColor Yellow
    exit 1
}

$branchSlug = Sanitizar-NomeBranch $Branch

@"
REPO_URL=https://github.com/sua-empresa/backend-solution.git
BRANCH=$Branch
BRANCH_SLUG=$branchSlug
GIT_TOKEN=$env:GIT_TOKEN
"@ | Out-File -FilePath ".env" -Encoding utf8

Write-Host "Derrubando ambiente anterior (se existir)..."
docker compose down

Write-Host "Subindo ambiente com a branch: $Branch"

docker compose --env-file .env up --build -d

docker compose ps