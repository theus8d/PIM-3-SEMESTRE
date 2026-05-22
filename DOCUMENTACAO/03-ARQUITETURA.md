# 🏗️ 3. ARQUITETURA DO SISTEMA

## 3.1 Visão Arquitetural Geral

```
┌─────────────────────────────────────────────────────────────┐
│                      CAMADA APRESENTAÇÃO                     │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────────┐   │
│  │ Frontend     │  │ Dashboard    │  │ Aplicativo       │   │
│  │ (ES6 Modules)│  │ Admin        │  │ Mobile (Futuro)  │   │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────────┘   │
└─────────┼──────────────────┼──────────────────┼───────────────┘
          │                  │                  │
          └──────────────────┼──────────────────┘
                             │ HTTPS/TLS 1.2+
          ┌──────────────────▼──────────────────┐
          │   API Gateway / Load Balancer       │
          │   (Nginx / Azure App Gateway)       │
          └──────────────────┬──────────────────┘
                             │
┌─────────────────────────────┼──────────────────────────────────┐
│                   CAMADA LÓGICA (Backend)                      │
│  ┌──────────────────────────▼────────────────────────────┐    │
│  │         ASP.NET Core 6.0 - Controllers               │    │
│  │  ┌──────────┐  ┌──────────┐  ┌──────────┐            │    │
│  │  │Usuarios  │  │Cuidadores│  │Agendamen │  ... etc  │    │
│  │  │Controller│  │Controller│  │Controller│            │    │
│  │  └────┬─────┘  └────┬─────┘  └────┬─────┘            │    │
│  └───────┼─────────────┼─────────────┼─────────────────┘    │
│          │             │             │                       │
│  ┌───────▼─────────────▼─────────────▼──────────────────┐   │
│  │        Services (Lógica de Negócio)                  │   │
│  │  ┌──────────────┐  ┌──────────────┐  ┌────────────┐  │   │
│  │  │AuthService   │  │CacheService  │  │AuditService│ │   │
│  │  └──────────────┘  └──────────────┘  └────────────┘  │   │
│  └────────────────────────────────────────────────────────┘   │
│          │                                                     │
│  ┌───────▼──────────────────────────────────────────────┐    │
│  │     DTOs / ViewModels (Transferência de Dados)       │    │
│  │  - AuthDtos, UsuarioDtos, CuidadorDtos, etc         │    │
│  └────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
          │
├─────────┼─────────────────────────────────────────────────┤
│  CAMADA DADOS                                              │
│  ┌───────▼──────────────────┐   ┌──────────────────────┐  │
│  │   Entity Framework Core   │   │   Entity Models      │  │
│  │   (ORM)                   │   │   - Usuario          │  │
│  │   - DbContext             │   │   - Cuidador         │  │
│  │   - Migrations            │   │   - Agendamento      │  │
│  └───────┬──────────────────┘   │   - Avaliacao        │  │
│          │                       │   - Chat, etc.       │  │
│  ┌───────▼────────────────┐     └──────────────────────┘  │
│  │   MYSQL Database       │                                │
│  │   (Produção)           │     ┌──────────────────────┐  │
│  └────────────────────────┘     │ Redis Cache          │  │
│                                 │ - Session storage    │  │
│                                 │ - API response cache │  │
│                                 └──────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
```

---

## 3.2 Stack Tecnológico

### Backend
| Tecnologia | Versão | Função |
|-----------|--------|--------|
| .NET Core | 6.0+ | Framework web |
| C# | 10.0+ | Linguagem de programação |
| Entity Framework Core | 6.0+ | ORM |
| ASP.NET Core MVC | 6.0+ | Arquitetura web |
| FluentValidation | 11.0+ | Validação de dados |
| Serilog | 2.10+ | Logging estruturado |
| JWT (System.IdentityModel.Tokens.Jwt) | 6.15+ | Autenticação |
| StackExchange.Redis | 2.5+ | Cache distribuído |

### Frontend
| Tecnologia | Versão | Função |
|-----------|--------|--------|
| HTML5 | - | Markup |
| CSS3 | - | Estilização |
| JavaScript (ES6+) | - | Lógica |
| Bootstrap | 5.3+ | Framework CSS |
| Chart.js | 3.9+ | Gráficos |
| FullCalendar | 6.0+ | Calendário |
| Font Awesome | 6.4+ | Ícones |
| AOS | 2.3+ | Animações |

### Banco de Dados
| Tecnologia | Versão | Função |
|-----------|--------|--------|
| MySQL | 8.0+ | Banco dados relacional |
| Redis | 7.0+ | Cache em memória |

### DevOps
| Tecnologia | Versão | Função |
|-----------|--------|--------|
| Docker | 20.10+ | Containerização |
| Docker Compose | 1.29+ | Orquestração local |
| Kubernetes | 1.24+ | Orquestração produção |
| GitHub | - | Versionamento |
| GitHub Actions | - | CI/CD |

---

## 3.3 Padrões de Arquitetura

### 3.3.1 Padrão MVC (Model-View-Controller)

```
┌─────────────────┐
│   Controller    │ (Recebe requisições HTTP)
│  - UsuariosCtrl │
│  - CuidadoresCtrl
└────────┬────────┘
         │
    ┌────▼────┐
    │ Services │ (Lógica de negócio)
    │ - AuthService
    │ - CuidadoresService
    └────┬────┘
         │
    ┌────▼────────────┐
    │ Entity Framework │ (Acesso a dados)
    │ - DbContext
    │ - Models
    └─────────────────┘
```

### 3.3.2 Camadas do Projeto

1. **Presentation Layer** (Controllers)
   - Responsável por HTTP
   - Validação de entrada
   - Serialização de respostas

2. **Business Logic Layer** (Services)
   - Regras de negócio
   - Orquestração de operações
   - Transformação de dados

3. **Data Access Layer** (EF Core + DbContext)
   - Persistência em banco
   - Queries otimizadas
   - Migrations

4. **Cross-Cutting Concerns**
   - Logging (Serilog)
   - Autenticação (JWT)
   - Caching (Redis)
   - Auditoria

---

## 3.4 Estrutura de Pastas

```
PetConexaoAPI/
├── Controllers/          # Endpoints HTTP
├── Services/             # Lógica de negócio
│   ├── Utils/           # Utilitários (ex: CacheKeyStrategy)
│   └── ML/              # Serviços de ML
├── Data/                # Contexto e migrations
├── Models/              # Entidades de banco
├── DTOs/                # Transferência de dados
│   ├── AuthDtos.cs
│   ├── UsuarioDtos.cs
│   ├── CuidadorDtos.cs
│   ├── AgendamentoDtos.cs
│   └── CommonDtos.cs
├── Middleware/          # Middlewares customizados
├── Validators/          # Validações (FluentValidation)
├── Exceptions/          # Exceções customizadas
├── Program.cs           # Configuração geral
└── appsettings.json     # Configurações

src/                     # Frontend
├── main.js              # Entrada principal
├── dashboard.js         # Dashboard
├── config/
│   └── constants.js
├── services/
│   ├── apiClient.js
│   ├── authService.js
│   ├── cuidadoresService.js
│   └── dashboardAnalyticsService.js
├── utils/
│   ├── validators.js
│   └── cepService.js
└── modules/
    ├── passwordToggle.js
    ├── navigation.js
    ├── chatbot.js
    ├── scheduling.js
    ├── uiRenderer.js
    ├── authForms.js
    └── dashboardCharts.js
```

---

## 3.5 Fluxo de Dados

### Fluxo de Login

```
1. Usuário preenche formulário
   │
2. JavaScript valida dados (validators.js)
   │
3. POST /api/v1/usuarios/login (apiClient.js)
   │
4. Backend recebe em UsuariosController
   │
5. Controller valida com FluentValidation
   │
6. Service executa autenticação
   │
7. Gera JWT token
   │
8. Retorna {token, refreshToken}
   │
9. Frontend armazena em localStorage
   │
10. Redireciona para dashboard
```

### Fluxo de Agendamento

```
1. Usuário seleciona cuidador e data
   │
2. Preenche detalhes do agendamento
   │
3. POST /api/v1/agendamentos/criar
   │
4. Backend valida disponibilidade
   │
5. Service cria agendamento
   │
6. Invalidar cache de cuidador
   │
7. Enviar notificação para cuidador
   │
8. Retornar confirmação
   │
9. Frontend atualiza interface
```

---

## 3.6 Integrações Externas

### APIs Utilizadas

| API | Função | Endpoint |
|-----|--------|----------|
| ViaCEP | Buscar endereço por CEP | https://viacep.com.br/ws |
| Google Geocoding | Geocodificação de endereços | maps.googleapis.com/maps/api/geocode |
| BigDataCloud | Reverse geocoding | api.bigdatacloud.net |
| Google reCAPTCHA | Proteção contra bots | www.google.com/recaptcha/api |

---

## 3.7 Segurança

### Camadas de Proteção

```
┌─────────────────────────────────┐
│ 1. HTTPS/TLS 1.2+ (Transporte)   │
├─────────────────────────────────┤
│ 2. CORS - Origem confiável       │
├─────────────────────────────────┤
│ 3. Autenticação JWT              │
├─────────────────────────────────┤
│ 4. Autorização (RBAC)            │
├─────────────────────────────────┤
│ 5. CSRF Token                    │
├─────────────────────────────────┤
│ 6. Rate Limiting                 │
├─────────────────────────────────┤
│ 7. Input Validation              │
├─────────────────────────────────┤
│ 8. SQL Injection Prevention       │
│    (Parameterized Queries)        │
├─────────────────────────────────┤
│ 9. Auditoria & Logging           │
├─────────────────────────────────┤
│ 10. Criptografia de Senha (Bcrypt)│
└─────────────────────────────────┘
```

---

## 3.8 Cache Strategy

```
Request
  │
  └──> Check Redis Cache
        │
        ├─ HIT: Return cached response
        │
        └─ MISS: Query Database
              │
              └──> Cache result in Redis (TTL: 1hour)
                    │
                    └──> Return response
```

### Padrões de Cache

| Tipo | TTL | Uso |
|------|-----|-----|
| `usuario:{id}` | 1 hora | Dados de usuário |
| `cuidador:{id}` | 1 hora | Dados de cuidador |
| `cuidadores:disponiveis` | 15 min | Lista de disponibilidade |
| `agendamentos:usuario:{id}` | 30 min | Agendamentos do usuário |
| `analytics:{id}` | 6 horas | Dados analíticos |

---

## 3.9 Escalabilidade

### Estratégia Horizontal

```
Clientes
  │
  ├─> Load Balancer (Nginx)
        │
        ├─> API Instance 1 (Stateless)
        ├─> API Instance 2 (Stateless)
        ├─> API Instance 3 (Stateless)
        │
        └─> Shared Resources
              ├─> MySQL Database (Primary + Replica)
              ├─> Redis Cluster
              └─> Blob Storage (Imagens)
```

---

**Próxima seção**: [04-BANCO-DADOS.md](04-BANCO-DADOS.md)
