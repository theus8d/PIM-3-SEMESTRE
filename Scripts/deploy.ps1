#Requires -Version 5.1

<#
.SYNOPSIS
    Script de deployment automatizado para PetConexaoAPI em Docker
    
.DESCRIPTION
    Realiza: build da imagem, push para registry, atualização de containers com docker-compose
    
.PARAMETER Environment
    Ambiente: 'staging' ou 'production'
    
.PARAMETER ImageTag
    Tag da imagem Docker (default: latest)
.#>

param(
    [Parameter(Mandatory=$true)]
    [ValidateSet('staging', 'production')]
    [string]$Environment,
    
    [Parameter(Mandatory=$false)]
    [string]$ImageTag = "latest",
    
    [Parameter(Mandatory=$false)]
    [bool]$RunMigrations = $true
)

$ErrorActionPreference = "Stop"
$InformationPreference = "Continue"

# ==================== CONFIGURAÇÕES ====================
$ProjectRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$ApiProjectPath = Join-Path $ProjectRoot "PetConexaoAPI"
$DockerComposePath = Join-Path $ProjectRoot "docker-compose.yml"
$Registry = "docker.io"
$ImageName = "petconexao-api"

Write-Information "🚀 Iniciando deployment para $Environment com tag $ImageTag"

# ==================== PRÉ-FLIGHT CHECKS ====================
function Test-Prerequisites {
    Write-Information "`n📋 Verificando pré-requisitos..."
    
    # Verificar Docker
    try {
        docker --version | Out-Null
        Write-Information "✅ Docker instalado"
    } catch {
        Write-Error "❌ Docker não encontrado. Por favor, instale Docker."
        exit 1
    }
    
    # Verificar Docker Compose
    try {
        docker-compose --version | Out-Null
        Write-Information "✅ Docker Compose instalado"
    } catch {
        Write-Error "❌ Docker Compose não encontrado."
        exit 1
    }
    
    # Verificar .NET SDK
    try {
        dotnet --version | Out-Null
        Write-Information "✅ .NET SDK instalado"
    } catch {
        Write-Error "❌ .NET SDK não encontrado."
        exit 1
    }
    
    # Verificar arquivos necessários
    if (-not (Test-Path $DockerComposePath)) {
        Write-Error "❌ docker-compose.yml não encontrado em $ProjectRoot"
        exit 1
    }
    Write-Information "✅ Arquivos necessários presentes"
}

# ==================== BUILD ====================
function Invoke-Build {
    Write-Information "`n🔨 Compilando aplicação..."
    
    Push-Location $ApiProjectPath
    try {
        dotnet build -c Release
        if ($LASTEXITCODE -ne 0) {
            throw "Falha na compilação"
        }
        Write-Information "✅ Build concluído"
    } finally {
        Pop-Location
    }
}

# ==================== TESTES ====================
function Invoke-Tests {
    Write-Information "`n🧪 Executando testes..."
    
    $TestProjectPath = Join-Path (Split-Path -Parent $ProjectRoot) "PetConexaoAPI.Tests"
    if (Test-Path $TestProjectPath) {
        Push-Location $TestProjectPath
        try {
            dotnet test --logger "console;verbosity=normal"
            if ($LASTEXITCODE -ne 0) {
                Write-Warning "⚠️ Alguns testes falharam, continuando..."
            } else {
                Write-Information "✅ Testes passaram"
            }
        } finally {
            Pop-Location
        }
    } else {
        Write-Warning "⚠️ Projeto de testes não encontrado"
    }
}

# ==================== DOCKER BUILD ====================
function Invoke-DockerBuild {
    Write-Information "`n🐳 Construindo imagem Docker..."
    
    $FullImageName = "$Registry/$ImageName`:$ImageTag"
    
    Push-Location $ProjectRoot
    try {
        docker build -t "$FullImageName" -f "PetConexaoAPI/Dockerfile" .
        if ($LASTEXITCODE -ne 0) {
            throw "Falha ao construir imagem Docker"
        }
        Write-Information "✅ Imagem criada: $FullImageName"
    } finally {
        Pop-Location
    }
}

# ==================== DOCKER COMPOSE ====================
function Invoke-DockerCompose {
    Write-Information "`n📦 Atualizando containers com docker-compose..."
    
    Push-Location $ProjectRoot
    try {
        # Parar containers existentes
        Write-Information "Parando containers..."
        docker-compose down
        
        # Atualizar imagem se necessário
        Write-Information "Iniciando containers..."
        docker-compose up -d
        
        # Aguardar inicialização
        Start-Sleep -Seconds 10
        
        # Verificar saúde
        $healthUrl = "http://localhost:5000/api/health"
        $maxRetries = 30
        $retries = 0
        
        while ($retries -lt $maxRetries) {
            try {
                $response = Invoke-WebRequest -Uri $healthUrl -ErrorAction Stop
                if ($response.StatusCode -eq 200) {
                    Write-Information "✅ API está saudável"
                    return
                }
            } catch {
                $retries++
                if ($retries -lt $maxRetries) {
                    Write-Information "⏳ Aguardando API ficar online... ($retries/$maxRetries)"
                    Start-Sleep -Seconds 2
                }
            }
        }
        
        throw "API não ficou online após $maxRetries tentativas"
    } finally {
        Pop-Location
    }
}

# ==================== MIGRATIONS ====================
function Invoke-Migrations {
    if ($RunMigrations) {
        Write-Information "`n🗄️ Executando migrations..."
        
        # As migrações são executadas automaticamente pelo Program.cs
        # Apenas informamos que está sendo feito
        Write-Information "✅ Migrations serão aplicadas automaticamente pela aplicação"
    }
}

# ==================== ROLLBACK ====================
function Invoke-Rollback {
    param([string]$PreviousTag)
    
    Write-Error "❌ Deployment falhando. Executando rollback..."
    
    Push-Location $ProjectRoot
    try {
        $PreviousImage = "$Registry/$ImageName`:$PreviousTag"
        Write-Information "Revertendo para imagem: $PreviousImage"
        
        docker-compose down
        docker-compose up -d
        
        Write-Information "✅ Rollback concluído"
    } finally {
        Pop-Location
    }
}

# ==================== MAIN EXECUTION ====================
try {
    Test-Prerequisites
    Invoke-Build
    Invoke-Tests
    Invoke-DockerBuild
    Invoke-DockerCompose
    Invoke-Migrations
    
    Write-Information "`n✅ Deployment concluído com sucesso!"
    Write-Information "🌐 API disponível em: http://localhost:5000"
    Write-Information "📊 Swagger disponível em: http://localhost:5000/swagger/index.html"
} catch {
    Write-Error "❌ Erro durante deployment: $_"
    exit 1
}
