-- Script para resetar e recriar dados de admin
-- Usar com: mysql -u root -p petconexao < reset-admin.sql

USE petconexao;

-- Desabilitar constraints para deletar dados
SET FOREIGN_KEY_CHECKS = 0;

-- Limpar tabelas
DELETE FROM Usuarios;
DELETE FROM Cuidadores;
DELETE FROM Agendamentos;
DELETE FROM AuditLogs;
DELETE FROM LibrasVideos;

-- Reabilitar constraints
SET FOREIGN_KEY_CHECKS = 1;

-- Inserir Cuidadores
INSERT INTO Cuidadores (Nome, Cidade, Preco, Descricao, Avaliacao, CriadoEm) VALUES
('João Silva', 'São Paulo', 80.00, 'Cuidador experiente com 5 anos de prática. Especializado em cães de grande porte.', 4.8, NOW()),
('Maria Santos', 'Campinas', 65.00, 'Amo cuidar de pets! Ofereço passeios diários e banho profissional.', 4.5, NOW()),
('Carlos Oliveira', 'São Paulo', 90.00, 'Veterinário com experiência em cuidados especiais. Disponível 24/7 para emergências.', 5.0, NOW()),
('Ana Costa', 'Rio de Janeiro', 75.00, 'Especialista em comportamento animal. Trabalho com técnicas modernas de treinamento.', 4.7, NOW()),
('Pedro Ferreira', 'Belo Horizonte', 60.00, 'Cuidado dedicado e responsável. Faço atualizações diárias via fotos.', 4.3, NOW());

-- Inserir Usuários
INSERT INTO Usuarios (Nome, Email, Telefone, SenhaHash, Role, FailedLoginAttempts, LockedUntil, CriadoEm) VALUES
('Admin PetConexão', 'admin@petconexao.com.br', '+55 11 98765-4321', '$2a$12$OHLDXDnmTWIiWyGNMN8jAukH6J5jN0B4.BhR66T.fC8HjWJ6U8sWm', 'Admin', 0, NULL, NOW()),
('Cuidador Teste', 'cuidador@example.com', '+55 11 91234-5678', '$2a$12$Z5Yj3K8pQ9XyL2W4V6R8T1U2N5O3P7S9C4X5B3N1M9K7L2O5R8', 'Cuidador', 0, NULL, NOW()),
('Usuário Teste', 'usuario@example.com', '+55 11 99999-8888', '$2a$12$E9F6K1L2M4N5O7P8Q9R1S3U4V5W6X7Y8Z9A1B2C3D4E5F6G7H', 'User', 0, NULL, NOW());

-- Verificar os dados inseridos
SELECT '✅ Usuários criados:' as Status;
SELECT Id, Nome, Email, Role FROM Usuarios;
