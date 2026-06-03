-- ========================================
-- Script para criar banco e conta admin
-- ========================================

-- Dropar banco anterior se existir (para limpeza total)
DROP DATABASE IF EXISTS petconexao;

-- Criar banco se não existir
CREATE DATABASE IF NOT EXISTS petconexao;
USE petconexao;

-- Tabela Usuarios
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

-- Tabela Cuidadores
CREATE TABLE IF NOT EXISTS cuidadores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    cidade VARCHAR(100) NOT NULL,
    cep VARCHAR(10),
    preco DECIMAL(10, 2) NOT NULL,
    descricao TEXT,
    avaliacao DECIMAL(3, 1) NOT NULL DEFAULT 0,
<<<<<<< HEAD
    usuarioId INT NULL,
    criadoEm TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    atualizadoEm TIMESTAMP NULL ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (usuarioId) REFERENCES usuarios(id) ON DELETE SET NULL
=======
    criadoEm TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    atualizadoEm TIMESTAMP NULL ON UPDATE CURRENT_TIMESTAMP
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Tabela Agendamentos
CREATE TABLE IF NOT EXISTS agendamentos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    usuarioId INT NOT NULL,
    cuidadorId INT NOT NULL,
    data DATETIME NOT NULL,
    status VARCHAR(50) DEFAULT 'pendente',
<<<<<<< HEAD
    petNome VARCHAR(100) NOT NULL,
    petTipo VARCHAR(50) NOT NULL,
    petPorte VARCHAR(50) NOT NULL,
    servico VARCHAR(200) NOT NULL,
    checkIn DATETIME NOT NULL,
    checkOut DATETIME NULL,
    notas TEXT,
    total DECIMAL(10, 2) NOT NULL,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    criadoEm TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    atualizadoEm TIMESTAMP NULL ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (usuarioId) REFERENCES usuarios(id) ON DELETE CASCADE,
    FOREIGN KEY (cuidadorId) REFERENCES cuidadores(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Inserir Admin (senha: Admin@123456789! - hash BCrypt)
INSERT INTO usuarios (nome, email, senhaHash, telefone, role, failedLoginAttempts, lockedUntil)
VALUES (
    'Admin PetConexão',
    'admin@petconexao.com.br',
    '$2a$11$M9wnZ0CJDy9KN2qnxJ8yH.8KYGNmC0H3mNvxC8wK.7d9s6t5r4q3p',
    '+55 11 98765-4321',
    'Admin',
    0,
    NULL
) ON DUPLICATE KEY UPDATE email=email;

-- Inserir Cuidadores
INSERT INTO cuidadores (nome, cidade, cep, preco, descricao, avaliacao)
VALUES 
    ('Bruno Meneguella', 'São Paulo, SP', '03572-180', 50.00, 'Amante de animais há 10 anos, experiência com cães e gatos. Tenho casa com quintal e trabalho em casa.', 4.5),
    ('Gustavo Felicio', 'Rio de Janeiro, RJ', '20040020', 60.00, 'Veterinária e apaixonada por pets. Ofereço cuidados especiais e acompanhamento.', 5.0),
    ('Igor Castro', 'Belo Horizonte, MG', '30130100', 45.00, 'Cuidador profissional, adoro passeios e atividades ao ar livre. Pets bem cuidados.', 4.0),
    ('Matheus Gallego', 'Porto Alegre, RS', '90010140', 55.00, 'Especialista em cães de porte pequeno. Casa adaptada com brinquedos e espaço seguro.', 4.8),
    ('Pietro Selucio', 'Salvador, BA', '40110110', 48.00, 'Experiência com animais resgatados. Amor incondicional e paciência infinita.', 4.2),
    ('Yuri Galotto', 'Curitiba, PR', '80010000', 52.00, 'Amante de passeios na natureza. Seu pet terá aventuras diárias comigo.', 4.3);

-- Criar índices
CREATE INDEX idx_usuario_email ON usuarios(email);
CREATE INDEX idx_cuidador_cidade ON cuidadores(cidade);
CREATE INDEX idx_agendamento_usuario ON agendamentos(usuarioId);

-- Confirmar
SELECT '✅ Banco de dados configurado com sucesso!' AS Status;
SELECT COUNT(*) as TotalUsuarios FROM usuarios;
SELECT COUNT(*) as TotalCuidadores FROM cuidadores;