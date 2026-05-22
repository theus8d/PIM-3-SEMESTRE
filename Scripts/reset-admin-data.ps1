# Script para resetar dados de admin no banco de dados
# Uso: .\Scripts\reset-admin-data.ps1

param(
    [string]$MySQLUser = "root",
    [string]$MySQLPassword = "gu2005@",
    [string]$DatabaseName = "petconexao",
    [string]$MySQLHost = "localhost"
)

Write-Host "🔄 Resetando dados de admin..." -ForegroundColor Cyan

try {
    # Verificar se mysql cliente está disponível
    $mysqlPath = Get-Command mysql -ErrorAction Stop
    Write-Host "✅ MySQL cliente encontrado em: $($mysqlPath.Source)" -ForegroundColor Green
    
    # Executar o script SQL
    $scriptPath = Join-Path $PSScriptRoot "reset-admin.sql"
    
    if (-not (Test-Path $scriptPath)) {
        Write-Host "❌ Arquivo não encontrado: $scriptPath" -ForegroundColor Red
        exit 1
    }
    
    Write-Host "📝 Executando script: $scriptPath" -ForegroundColor Yellow
    
    # Executar mysql com o script
    mysql -h $MySQLHost -u $MySQLUser -p$MySQLPassword $DatabaseName < $scriptPath
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Dados resetados com sucesso!" -ForegroundColor Green
        Write-Host ""
        Write-Host "📋 Credenciais disponíveis:" -ForegroundColor Cyan
        Write-Host "  Admin:"
        Write-Host "    Email: admin@petconexao.com.br"
        Write-Host "    Senha: Admin@123456789!"
        Write-Host ""
        Write-Host "  Cuidador:"
        Write-Host "    Email: cuidador@example.com"
        Write-Host "    Senha: Cuidador@123456"
        Write-Host ""
        Write-Host "  Usuário:"
        Write-Host "    Email: usuario@example.com"
        Write-Host "    Senha: Senha@123456"
    } else {
        Write-Host "❌ Erro ao executar o script SQL" -ForegroundColor Red
        exit 1
    }
}
catch {
    Write-Host "❌ Erro: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "💡 Solução alternativa:" -ForegroundColor Yellow
    Write-Host "1. Abra o MySQL Workbench ou similar"
    Write-Host "2. Conecte ao banco 'petconexao'"
    Write-Host "3. Execute o arquivo: Scripts\reset-admin.sql"
    exit 1
}
