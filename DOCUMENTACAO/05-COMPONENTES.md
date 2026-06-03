# 🧩 5. COMPONENTES E MÓDULOS

## 5.1 Componentes Backend (C# .NET Core)

### 5.1.1 Controllers

| Controller | Endpoints Principais | Responsabilidades |
|-----------|---------------------|--------------------|
| **UsuariosController** | POST /login, POST /register, GET /perfil | Autenticação, perfis de usuário |
| **CuidadoresController** | GET /listar, GET /{id}, GET /buscar | Listagem e busca de cuidadores |
| **AgendamentosController** | POST /criar, PATCH /{id}/status, GET /meus | Gerenciar agendamentos |
| **AvaliacaosController** | POST /criar, GET /cuidador/{id} | Criar e recuperar avaliações |
| **MensagensController** | POST /enviar, GET /conversa/{id} | Chat entre usuários |
| **AnalyticsController** | GET /dashboard, GET /cuidadores-top | Métricas e relatórios |
| **HealthController** | GET /health | Verificação de saúde do sistema |
| **LgpdController** | POST /deletar-dados, GET /exportar-dados | LGPD compliance |
| **LibrasController** | GET /videos, GET /traducao | Acessibilidade (Libras) |

### 5.1.2 Services (Lógica de Negócio)

```
AuthService
├─ Login(email, senha)
├─ Register(userData)
├─ ValidateJWT(token)
└─ GenerateRefreshToken()

CuidadoresService
├─ GetAll(filtros)
├─ GetById(id)
├─ Search(query, filtros)
├─ GetAvailability(id)
└─ UpdatePerfil(id, dados)

AgendamentoService
├─ CreateAgendamento(dados)
├─ ConfirmAgendamento(id)
├─ CancelAgendamento(id)
├─ GetUserAgendamentos(userId)
└─ CheckAvailability(cuidadorId, data)

AvaliacaoService
├─ CreateAvaliacao(agendamentoId, dados)
├─ GetCuidadorAvaliacoes(cuidadorId)
├─ ResponseAvaliacao(avaliacaoId, resposta)
└─ CalculateAverageRating(cuidadorId)

CacheService (Redis)
├─ Get(key)
├─ Set(key, value, ttl)
├─ Remove(key)
├─ RemoveByPattern(pattern)
└─ InvalidateCache(keys)

AuditService
├─ LogAction(usuario, acao, entidade)
├─ LogDataChange(usuario, field, oldValue, newValue)
└─ GetAuditLog(entidade, id)

NotificationService
├─ SendEmail(to, subject, body)
├─ SendSMS(numero, mensagem)
├─ SendPushNotification(userId, msg)
└─ SendInAppNotification(userId, msg)
```

### 5.1.3 DTOs (Data Transfer Objects)

```
AuthDtos.cs
├─ LoginRequest { email, senha, recaptchaToken }
├─ LoginResponse { accessToken, refreshToken }
├─ RefreshTokenRequest { refreshToken }
├─ RefreshTokenResponse { accessToken }
└─ LogoutRequest { }

UsuarioDtos.cs
├─ UsuarioResponseDTO { id, nome, email, telefone, foto, tipo }
├─ UsuarioCadastroDTO { nome, email, senha, tipo, cep }
├─ UsuarioListDTO { id, nome, foto, tipo, cidade, avaliacao }
└─ UsuarioPerfilUpdateDTO { nome, telefone, cep, rua, numero }

CuidadorDtos.cs
├─ CuidadorResponseDTO { id, nome, foto, descricao, avaliacao, preco }
├─ CuidadorCadastroDTO { usuarioId, descricao, experiencia, preco }
├─ CuidadorPerfilDTO { perfil completo com todas informações }
└─ CuidadorListDTO { resumo para listagem }

AgendamentoDtos.cs
├─ AgendamentoResponseDTO { id, cuidador, data, status, valor }
├─ AgendamentoCriacaoDTO { cuidadorId, dataInicio, dataFim, descricao }
├─ AgendamentoListDTO { lista simplificada }
└─ AgendamentoStatusDTO { id, status, dataAtualizacao }

CommonDtos.cs
├─ PaginatedResponse<T> { data[], totalPages, pageNumber, pageSize }
├─ StandardResponse<T> { success, message, data, timestamp }
├─ ErrorResponse { success, message, errors, timestamp }
├─ ValidarEmailDTO { email, codigo }
└─ EsqueciSenhaDTO { email }
```

### 5.1.4 Utilities

```
CacheKeyStrategy (Services/Utils/)
├─ UsuarioKey(id) → "usuario:{id}"
├─ CuidadorKey(id) → "cuidador:{id}"
├─ AgendamentoKey(id) → "agendamento:{id}"
├─ AnalyticsKey(id) → "analytics:{id}"
├─ InvalidarUsuarioCompleto(id) → [usuario, agendamentos, analytics]
└─ InvalidarAgendamentoCompleto(id, usuarioId) → [agendamento, analytics]
```

---

## 5.2 Componentes Frontend (ES6 Modules)

### 5.2.1 Services

```
services/apiClient.js
├─ apiCall(endpoint, options)
├─ setToken(token)
├─ getToken()
└─ handleTokenExpiry()

services/authService.js
├─ login(email, password)
├─ register(userData)
├─ validateEmail(email, code)
├─ forgotPassword(email)
├─ logout()
└─ getUser()

services/cuidadoresService.js
├─ getAll(city, filters)
├─ getById(id)
├─ search(query)
├─ rate(id, stars)
└─ getAvailability(id)

services/dashboardAuthService.js
├─ getToken()
├─ parseJWT(token)
├─ verify()
└─ logout()

services/dashboardAnalyticsService.js
├─ loadDashboard()
├─ updateKPIs(data)
├─ showLoading(show)
└─ showError(message)
```

### 5.2.2 Utilities

```
utils/validators.js
├─ validateEmail(email)
├─ validatePassword(pwd)
├─ validateCEP(cep)
├─ formatCEP(cep)
└─ validateForm(formData)

utils/cepService.js
├─ fetchAddressByCEP(cep)
└─ formatAddress(addressData)
```

### 5.2.3 Modules

```
modules/passwordToggle.js
├─ class PasswordToggle
├─ init()
└─ toggle(inputId)

modules/navigation.js
├─ class Navigation
├─ init()
├─ setupScrollspy()
└─ setupSmoothScroll()

modules/chatbot.js
├─ class ChatBot
├─ init()
├─ send(msg)
└─ receive(response)

modules/scheduling.js
├─ class Scheduling
├─ init()
├─ abrirAgendamento(cuidadorId)
├─ createBooking(agendamento)
└─ validateAvailability(date)

modules/uiRenderer.js
├─ static renderizarCuidadores(list)
├─ static renderizarDepoimentos()
├─ static renderizarBlogPosts()
├─ static abrirPerfilCuidador(id)
├─ static abrirModalServico(tipo)
├─ static abrirBlogPost(postId)
├─ static buildStarRating(stars)
└─ static updateNavbar(user)

modules/authForms.js
├─ static init()
├─ static setupLoginForm()
├─ static setupRegisterForm()
├─ static setupPasswordRecovery()
└─ static setupAdminReset()

modules/dashboardCharts.js
├─ renderAgendamentosChart(data)
├─ renderCuidadoresChart(data)
├─ renderSatisfacaoChart(data)
└─ renderTendenciaChart(data)
```

### 5.2.4 Entry Points

```
src/main.js
├─ initializeApp()
├─ Carrega todos os módulos
├─ Inicializa AOS, Bootstrap, FullCalendar
├─ Expõe funções globais para HTML
└─ window.UIRenderer, window.Scheduling, etc.

src/dashboard.js
├─ class DashboardController
├─ initialize()
├─ loadDashboard()
├─ updateTimer()
├─ setupEventListeners()
└─ exportarRelatorio()
```

---

## 5.3 Middlewares

| Middleware | Função | Ordem |
|-----------|--------|-------|
| **CorrelationIdMiddleware** | Rastrear requisições | 1º |
| **ExceptionHandlingMiddleware** | Capturar exceções | 2º |
| **CSRFProtectionMiddleware** | Proteção CSRF | 3º |
| **AuthenticationMiddleware** | Validar JWT | 4º |
| **AuthorizationMiddleware** | Verificar permissões | 5º |

---

## 5.4 Configuração de Dependências (Dependency Injection)

```csharp
// Program.cs - Service Registration

// Services
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<ICuidadoresService, CuidadoresService>();
services.AddScoped<IAgendamentoService, AgendamentoService>();
services.AddScoped<IAuditService, AuditService>();
services.AddScoped<IDataSeeder, DataSeeder>();
services.AddScoped<IRedisCacheService, RedisCacheService>();

// Validators
services.AddTransient<IValidator<Usuario>, UsuarioValidator>();
services.AddTransient<IValidator<LoginRequest>, LoginRequestValidator>();

// Database
services.AddDbContext<PetConexaoContext>(options =>
    options.UseMySql(connectionString, ...));

// Redis
services.AddStackExchangeRedisCache(options =>
    options.Configuration = redisConnectionString);

// Authentication
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => { ... });
```

---

**Próxima seção**: [06-REGRAS-NEGOCIO.md](06-REGRAS-NEGOCIO.md)
