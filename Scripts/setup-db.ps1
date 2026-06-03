<<<<<<< HEAD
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
=======
$sqlContent = @"
CREATE DATABASE IF NOT EXISTS petconexao;
USE petconexao;

CREATE TABLE IF NOT EXISTS usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    senhaHash VARCHAR(255) NOT NULL,
    telefone VARCHAR(20),
    role VARCHAR(50) DEFAULT 'User',
    failedLoginAttempts INT DEFAULT 0,
    lockedUntil DATETIME NULL,
    criadoEm TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    atualizadoEm TIMESTAMP NULL ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS cuidadores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cidade VARCHAR(100) NOT NULL,
    cep VARCHAR(10),
    preco DECIMAL(10, 2) NOT NULL,
    descricao TEXT,
    avaliacao DECIMAL(3, 1) NOT NULL DEFAULT 0,
    criadoEm TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    atualizadoEm TIMESTAMP NULL ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS agendamentos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuarioId INT NOT NULL,
    cuidadorId INT NOT NULL,
    data DATETIME NOT NULL,
    status VARCHAR(50) DEFAULT 'pendente',
    criadoEm TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    atualizadoEm TIMESTAMP NULL ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (usuarioId) REFERENCES usuarios(id) ON DELETE CASCADE,
    FOREIGN KEY (cuidadorId) REFERENCES cuidadores(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO usuarios (nome, email, senhaHash, telefone, role, failedLoginAttempts, lockedUntil)
VALUES (
    'Admin PetConexão',
    'admin@petconexao.com.br',
    '\$2a\$11\$M9wnZ0CJDy9KN2qnxJ8yH.8KYGNmC0H3mNvxC8wK.7d9s6t5r4q3p',
    '+55 11 98765-4321',
    'Admin',
    0,
    NULL
) ON DUPLICATE KEY UPDATE email=email;

INSERT INTO cuidadores (nome, cidade, cep, preco, descricao, avaliacao)
VALUES 
    ('Bruno Meneguella', 'São Paulo, SP', '03572-180', 50.00, 'Amante de animais há 10 anos, experiência com cães e gatos. Tenho casa com quintal e trabalho em casa.', 4.5),
    ('Gustavo Felicio', 'Rio de Janeiro, RJ', '20040020', 60.00, 'Veterinária e apaixonada por pets. Ofereço cuidados especiais e acompanhamento.', 5.0),
    ('Igor Castro', 'Belo Horizonte, MG', '30130100', 45.00, 'Cuidador profissional, adoro passeios e atividades ao ar livre. Pets bem cuidados.', 4.0),
    ('Matheus Gallego', 'Porto Alegre, RS', '90010140', 55.00, 'Especialista em cães de porte pequeno. Casa adaptada com brinquedos e espaço seguro.', 4.8),
    ('Pietro Selucio', 'Salvador, BA', '40110110', 48.00, 'Experiência com animais resgatados. Amor incondicional e paciência infinita.', 4.2),
    ('Yuri Galotto', 'Curitiba, PR', '80010000', 52.00, 'Amante de passeios na natureza. Seu pet terá aventuras diárias comigo.', 4.3);

CREATE INDEX idx_usuario_email ON usuarios(email);
CREATE INDEX idx_cuidador_cidade ON cuidadores(cidade);

SELECT 'Banco criado com sucesso!' AS Status;
"@

# Executar via MySQL CLI
$mysqlPath = "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe"
$process = Start-Process -FilePath $mysqlPath -ArgumentList "-h", "localhost", "-u", "root", "-pgu2005@" -NoNewWindow -Wait -PassThru -InputObject $sqlContent

Write-Host "✅ Banco de dados configurado!"
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
