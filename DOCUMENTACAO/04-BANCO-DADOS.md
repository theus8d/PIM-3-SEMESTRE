# 🗄️ 4. BANCO DE DADOS

## 4.1 Entidades Principais

### Usuário (Usuario)
```sql
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Email VARCHAR(100) UNIQUE NOT NULL,
    Senha VARCHAR(255) NOT NULL,
    Nome VARCHAR(100) NOT NULL,
    Telefone VARCHAR(20),
    Foto VARCHAR(255),
    Tipo ENUM('Proprietario', 'Cuidador') NOT NULL,
    CEP VARCHAR(8),
    Cidade VARCHAR(100),
    Estado VARCHAR(2),
    Rua VARCHAR(255),
    NumeroRua INT,
    Complemento VARCHAR(255),
    Latitude DECIMAL(10, 8),
    Longitude DECIMAL(11, 8),
    DataCriacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    DataAtualizacao DATETIME ON UPDATE CURRENT_TIMESTAMP,
    Ativo BOOLEAN DEFAULT TRUE,
    LockedUntil DATETIME NULL,
    INDEX idx_email (Email),
    INDEX idx_cidade (Cidade),
    INDEX idx_tipo (Tipo)
);
```

### Cuidador
```sql
CREATE TABLE Cuidadores (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UsuarioId INT NOT NULL,
    Descricao TEXT,
    Experiencia INT,
    Avaliacao DECIMAL(3,2),
    TotalAvaliações INT DEFAULT 0,
    Preco DECIMAL(10,2),
    EspecializacoesCriados DATETIME DEFAULT CURRENT_TIMESTAMP,
    EspecializacoesAtualizacao DATETIME ON UPDATE CURRENT_TIMESTAMP,
    Ativo BOOLEAN DEFAULT TRUE,
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    INDEX idx_usuario (UsuarioId),
    INDEX idx_avaliacao (Avaliacao),
    INDEX idx_cidade (Cidade)
);
```

### Agendamento (Agendamento)
```sql
CREATE TABLE Agendamentos (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UsuarioId INT NOT NULL,
    CuidadorId INT NOT NULL,
    DataInicio DATETIME NOT NULL,
    DataFim DATETIME NOT NULL,
    TipoServico VARCHAR(50),
    Descricao TEXT,
    Status ENUM('Pendente', 'Confirmado', 'Cancelado', 'Concluido') DEFAULT 'Pendente',
    Valor DECIMAL(10,2),
    DataCriacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    DataCancelamento DATETIME NULL,
    MotivoUltimoCancelamento VARCHAR(255),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    FOREIGN KEY (CuidadorId) REFERENCES Cuidadores(Id),
    INDEX idx_usuario (UsuarioId),
    INDEX idx_cuidador (CuidadorId),
    INDEX idx_status (Status),
    INDEX idx_data (DataInicio)
);
```

### Avaliação
```sql
CREATE TABLE Avaliacoes (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    AgendamentoId INT NOT NULL,
    CuidadorId INT NOT NULL,
    UsuarioId INT NOT NULL,
    Estrelas INT CHECK (Estrelas BETWEEN 1 AND 5),
    Comentario TEXT,
    DataCriacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    Resposta TEXT,
    DataResposta DATETIME NULL,
    FOREIGN KEY (AgendamentoId) REFERENCES Agendamentos(Id),
    FOREIGN KEY (CuidadorId) REFERENCES Cuidadores(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    INDEX idx_cuidador (CuidadorId),
    INDEX idx_usuario (UsuarioId)
);
```

### Chat / Mensagem
```sql
CREATE TABLE Mensagens (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    RemetenteId INT NOT NULL,
    DestinatarioId INT NOT NULL,
    Conteudo TEXT NOT NULL,
    DataCriacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    Lida BOOLEAN DEFAULT FALSE,
    DataLeitura DATETIME NULL,
    FOREIGN KEY (RemetenteId) REFERENCES Usuarios(Id),
    FOREIGN KEY (DestinatarioId) REFERENCES Usuarios(Id),
    INDEX idx_remetente (RemetenteId),
    INDEX idx_destinatario (DestinatarioId),
    INDEX idx_lida (Lida)
);
```

### Auditoria
```sql
CREATE TABLE AuditoriaLogs (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UsuarioId INT,
    Acao VARCHAR(50),
    EntidadeAlterada VARCHAR(50),
    IdEntidade INT,
    ValorAnterior TEXT,
    ValorNovo TEXT,
    DataCriacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    EnderecoIP VARCHAR(45),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    INDEX idx_usuario (UsuarioId),
    INDEX idx_data (DataCriacao)
);
```

---

## 4.2 Diagrama ER (Entidade-Relacionamento)

```
┌──────────────┐         ┌──────────────┐
│   Usuario    │         │  Cuidador    │
├──────────────┤         ├──────────────┤
│ Id (PK)      │◄───┐    │ Id (PK)      │
│ Email        │    │    │ UsuarioId(FK)│
│ Senha        │    ├────┤ Descricao    │
│ Nome         │    │    │ Experiencia  │
│ Telefone     │    │    │ Avaliacao    │
│ Foto         │    │    │ Preco        │
│ Tipo         │    │    └──────────────┘
│ CEP          │    │
│ Cidade       │    │    ┌──────────────┐
│ Rua          │    │    │ Agendamento  │
│ DataCriacao  │    │    ├──────────────┤
│ Ativo        │    │    │ Id (PK)      │
│ LockedUntil  │    │    │ UsuarioId(FK)├────►(Usuarios)
└──────────────┘    │    │ CuidadorId   │
       ▲            │    │ (FK)         ├────►(Cuidadores)
       │            │    │ DataInicio   │
       │            └────┤ DataFim      │
       │                 │ TipoServico  │
       │                 │ Status       │
       │                 │ Valor        │
       │                 └──────────────┘
       │                        │
       │                        │
       │                 ┌──────▼───────┐
       │                 │  Avaliacao   │
       │                 ├──────────────┤
       │                 │ Id (PK)      │
       │                 │ Agendamento  │
       │                 │ (FK)         │
       │                 │ CuidadorId   │
       │                 │ (FK)         ├────►(Cuidadores)
       │                 │ UsuarioId    │
       │                 │ (FK)         ├────►(Usuarios)
       │                 │ Estrelas     │
       │                 │ Comentario   │
       └─────────────────┤ DataCriacao  │
                         │ Resposta     │
                         └──────────────┘

        ┌──────────────┐
        │  Mensagens   │
        ├──────────────┤
        │ Id (PK)      │
        │ RemetenteId  │
        │ (FK)         ├────►(Usuarios)
        │ Destinatario │
        │ Id (FK)      ├────►(Usuarios)
        │ Conteudo     │
        │ DataCriacao  │
        │ Lida         │
        └──────────────┘
```

---

## 4.3 Schema SQL Completo

Veja arquivo de migrations em `/PetConexaoAPI/Migrations` para schema completo.

---

## 4.4 Relacionamentos

| Relacionamento | Tipo | Descrição |
|---|---|---|
| Usuario - Cuidador | 1:N | Um usuário pode ter um perfil de cuidador |
| Usuario - Agendamento | 1:N | Um proprietário pode fazer vários agendamentos |
| Cuidador - Agendamento | 1:N | Um cuidador pode ter vários agendamentos |
| Agendamento - Avaliacao | 1:1 | Um agendamento resulta em uma avaliação |
| Cuidador - Avaliacao | 1:N | Um cuidador recebe múltiplas avaliações |
| Usuario - Mensagem | 1:N | Um usuário envia/recebe múltiplas mensagens |

---

## 4.5 Índices para Performance

```sql
-- Índices por frequência de busca
CREATE INDEX idx_usuarios_email ON Usuarios(Email);
CREATE INDEX idx_usuarios_cidade ON Usuarios(Cidade);
CREATE INDEX idx_usuarios_tipo ON Usuarios(Tipo);
CREATE INDEX idx_usuarios_ativo ON Usuarios(Ativo);

CREATE INDEX idx_cuidadores_usuario ON Cuidadores(UsuarioId);
CREATE INDEX idx_cuidadores_avaliacao ON Cuidadores(Avaliacao);

CREATE INDEX idx_agendamentos_usuario ON Agendamentos(UsuarioId);
CREATE INDEX idx_agendamentos_cuidador ON Agendamentos(CuidadorId);
CREATE INDEX idx_agendamentos_status ON Agendamentos(Status);
CREATE INDEX idx_agendamentos_data ON Agendamentos(DataInicio);

CREATE INDEX idx_avaliacoes_cuidador ON Avaliacoes(CuidadorId);
CREATE INDEX idx_avaliacoes_usuario ON Avaliacoes(UsuarioId);

CREATE INDEX idx_mensagens_remetente ON Mensagens(RemetenteId);
CREATE INDEX idx_mensagens_destinatario ON Mensagens(DestinatarioId);
CREATE INDEX idx_mensagens_lida ON Mensagens(Lida);

CREATE INDEX idx_audit_usuario ON AuditoriaLogs(UsuarioId);
CREATE INDEX idx_audit_data ON AuditoriaLogs(DataCriacao);
```

---

## 4.6 Políticas de Retenção e Limpeza

| Dados | Retenção | Política |
|------|----------|----------|
| Agendamentos Concluídos | 2 anos | Arquivado, acessível |
| Mensagens Deletadas | 30 dias | Soft delete, limpeza automática |
| Logs de Auditoria | 7 anos | Retenção legal |
| Sessões Expiradas | 30 dias | Limpeza automática |
| Cache Redis | TTL config | Expiração automática |

---

## 4.7 Backup e Recuperação

```yaml
Backup Strategy:
  - Frequência: Diária (02:00 AM)
  - Retenção: 30 dias
  - Tipo: Full + Incremental
  - Armazenamento: S3 + Local
  - RPO (Recovery Point Objective): 15 minutos
  - RTO (Recovery Time Objective): 1 hora
  - Teste de Restore: Semanal
```

---

**Próxima seção**: [05-COMPONENTES.md](05-COMPONENTES.md)
