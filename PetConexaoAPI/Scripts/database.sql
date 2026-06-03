-- ============================================================================
-- PETCONEXAO DATABASE SCHEMA
-- Criado para Entity Framework Core
-- ============================================================================

DROP DATABASE IF EXISTS `petconexao`;
CREATE DATABASE IF NOT EXISTS `petconexao` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `petconexao`;

-- ============================================================================
-- TABELA: Usuarios
-- ============================================================================
CREATE TABLE `Usuarios` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Nome` VARCHAR(100) NOT NULL,
    `Email` VARCHAR(100) NOT NULL UNIQUE KEY,
    `SenhaHash` VARCHAR(255) NOT NULL,
    `Telefone` VARCHAR(20),
    `Role` VARCHAR(50) DEFAULT 'User',
    `FailedLoginAttempts` INT DEFAULT 0,
    `LockedUntil` DATETIME NULL,
    `CriadoEm` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `AtualizadoEm` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
    INDEX `IX_Usuario_Email` (`Email`)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ============================================================================
-- TABELA: Cuidadores
-- ============================================================================
CREATE TABLE `Cuidadores` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Nome` VARCHAR(100) NOT NULL,
    `Cidade` VARCHAR(100) NOT NULL,
<<<<<<< HEAD
    `Cep` VARCHAR(10) NULL,
    `Preco` DECIMAL(10, 2) NOT NULL,
    `Descricao` LONGTEXT,
    `Avaliacao` DECIMAL(3, 1) DEFAULT 0,
    `UsuarioId` INT NULL,
    `CriadoEm` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `AtualizadoEm` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios`(`Id`) ON DELETE SET NULL,
=======
    `Preco` DECIMAL(10, 2) NOT NULL,
    `Descricao` LONGTEXT,
    `Avaliacao` DECIMAL(3, 1) DEFAULT 0,
    `CriadoEm` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `AtualizadoEm` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    INDEX `IX_Cuidador_Cidade` (`Cidade`)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ============================================================================
-- TABELA: Agendamentos
-- ============================================================================
CREATE TABLE `Agendamentos` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UsuarioId` INT NOT NULL,
    `CuidadorId` INT NOT NULL,
    `Data` DATETIME NOT NULL,
    `Status` VARCHAR(50) DEFAULT 'pendente',
<<<<<<< HEAD
    `PetNome` VARCHAR(100) NOT NULL,
    `PetTipo` VARCHAR(50) NOT NULL,
    `PetPorte` VARCHAR(50) NOT NULL,
    `Servico` VARCHAR(200) NOT NULL,
    `CheckIn` DATETIME NOT NULL,
    `CheckOut` DATETIME NULL,
    `Notas` LONGTEXT,
    `Total` DECIMAL(10, 2) NOT NULL,
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    `CriadoEm` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `AtualizadoEm` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`UsuarioId`) REFERENCES `Usuarios`(`Id`) ON DELETE CASCADE,
    FOREIGN KEY (`CuidadorId`) REFERENCES `Cuidadores`(`Id`) ON DELETE CASCADE,
    INDEX `IX_Agendamento_UsuarioId` (`UsuarioId`),
    INDEX `IX_Agendamento_CuidadorId` (`CuidadorId`),
    INDEX `IX_Agendamento_Data` (`Data`),
    INDEX `IX_Agendamento_UsuarioId_Data` (`UsuarioId`, `Data`)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ============================================================================
-- TABELA: AuditLogs
-- ============================================================================
CREATE TABLE `AuditLogs` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `UsuarioId` INT,
    `EntityName` VARCHAR(100) NOT NULL,
    `Action` VARCHAR(50) NOT NULL,
    `OldValues` LONGTEXT,
    `NewValues` LONGTEXT,
    `Timestamp` DATETIME DEFAULT CURRENT_TIMESTAMP,
    INDEX `IX_AuditLog_EntityName` (`EntityName`),
    INDEX `IX_AuditLog_UsuarioId` (`UsuarioId`),
    INDEX `IX_AuditLog_Timestamp` (`Timestamp`),
    INDEX `IX_AuditLog_EntityName_Timestamp` (`EntityName`, `Timestamp`)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ============================================================================
-- TABELA: LibrasVideos
-- ============================================================================
CREATE TABLE `LibrasVideos` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Pagina` VARCHAR(100) NOT NULL,
    `Titulo` VARCHAR(200) NOT NULL,
    `CaminhoVideo` VARCHAR(500) NOT NULL,
    `Descricao` VARCHAR(1000),
    `Ordem` INT DEFAULT 0,
    `Ativo` TINYINT(1) DEFAULT 1,
    `CriadoEm` DATETIME DEFAULT CURRENT_TIMESTAMP,
    `AtualizadoEm` DATETIME NULL ON UPDATE CURRENT_TIMESTAMP,
    INDEX `IX_LibrasVideo_Pagina` (`Pagina`),
    INDEX `IX_LibrasVideo_Pagina_Ativo_Ordem` (`Pagina`, `Ativo`, `Ordem`)
) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- ============================================================================
-- INSERIR DADOS DE TESTE
-- ============================================================================

INSERT INTO `Cuidadores` (`Nome`, `Cidade`, `Preco`, `Descricao`, `Avaliacao`) VALUES
('João Silva', 'São Paulo', 80.00, 'Cuidador experiente com 5 anos de prática. Especializado em cães de grande porte.', 4.8),
('Maria Santos', 'Campinas', 65.00, 'Amo cuidar de pets! Ofereço passeios diários e banho profissional.', 4.5),
('Carlos Oliveira', 'São Paulo', 90.00, 'Veterinário com experiência em cuidados especiais. Disponível 24/7 para emergências.', 5.0),
('Ana Costa', 'Rio de Janeiro', 75.00, 'Especialista em comportamento animal. Trabalho com técnicas modernas de treinamento.', 4.7),
('Pedro Ferreira', 'Belo Horizonte', 60.00, 'Cuidado dedicado e responsável. Faço atualizações diárias via fotos.', 4.3);

INSERT INTO `Usuarios` (`Nome`, `Email`, `Telefone`, `SenhaHash`, `Role`) VALUES
('Admin PetConexão', 'admin@petconexao.com.br', '+55 11 98765-4321', '$2a$12$OHLDXDnmTWIiWyGNMN8jAukH6J5jN0B4.BhR66T.fC8HjWJ6U8sWm', 'Admin'),
('Cuidador Teste', 'cuidador@example.com', '+55 11 91234-5678', '$2a$12$Z5Yj3K8pQ9XyL2W4V6R8T1U2N5O3P7S9C4X5B3N1M9K7L2O5R8', 'Cuidador'),
('Usuário Teste', 'usuario@example.com', '+55 11 99999-8888', '$2a$12$E9F6K1L2M4N5O7P8Q9R1S3U4V5W6X7Y8Z9A1B2C3D4E5F6G7H', 'User');

