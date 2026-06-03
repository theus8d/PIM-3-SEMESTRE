# Script para carregar setup-db.sql no MySQL local

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$sqlPath = Join-Path $scriptDir "setup-db.sql"

if (-not (Test-Path $sqlPath)) {
    Write-Error "Arquivo setup-db.sql não encontrado em $sqlPath"
    exit 1
}

$sqlContent = Get-Content -Raw -Path $sqlPath

# Executar via MySQL CLI
$mysqlPath = "C:\Program Files\MySQL\MySQL Server 8.4\bin\mysql.exe"
if (Test-Path $mysqlPath) {
    # Usando cmd para evitar problemas com pipeline de strings no PowerShell para executáveis nativos
    $tempFile = [System.IO.Path]::GetTempFileName()
    [System.IO.File]::WriteAllText($tempFile, $sqlContent, [System.Text.Encoding]::UTF8)
    
    cmd /c """$mysqlPath"" -h localhost -u root -pgu2005@ --default-character-set=utf8 < ""$tempFile"""
    
    Remove-Item $tempFile -Force
    Write-Host "✅ Banco de dados configurado com sucesso a partir de setup-db.sql!"
} else {
    Write-Warning "MySQL não encontrado em $mysqlPath"
}
