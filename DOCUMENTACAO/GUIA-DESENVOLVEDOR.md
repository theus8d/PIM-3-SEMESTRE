# 👨‍💻 GUIA DE DESENVOLVEDOR

## 1. INTRODUÇÃO

Bem-vindo ao projeto **PetConexão v2.1**!

Este guia fornece tudo que você precisa para configurar o ambiente de desenvolvimento, entender a arquitetura e contribuir com qualidade.

---

## 2. PRÉ-REQUISITOS

### Software Necessário
```bash
# Versões mínimas recomendadas
.NET SDK 6.0 ou superior
Node.js 16 LTS
npm 8+
MySQL 8.0+
Redis 7.0+
Git 2.30+
Docker 20.10+ (opcional mas recomendado)
```

### Verificar Instalação
```bash
dotnet --version
node --version
npm --version
mysql --version
redis-server --version
```

---

## 3. SETUP LOCAL DO PROJETO

### Passo 1: Clonar Repositório
```bash
git clone https://github.com/seu-repo/petconexao.git
cd petconexao
```

### Passo 2: Instalar Dependências

**Backend**:
```bash
cd PetConexaoAPI
dotnet restore
```

**Frontend** (se necessário):
```bash
# Frontend não tem build step, é pure HTML/CSS/JS ES6
# Apenas verificar imports estão corretos
```

### Passo 3: Configurar Ambiente
```bash
# Copiar arquivo de exemplo
cp .env.example .env

# Editar com suas configurações
nano .env
```

**Variáveis essenciais**:
```env
# Database
MYSQL_HOST=localhost
MYSQL_PORT=3306
MYSQL_USER=petconexao
MYSQL_PASSWORD=sua_senha_segura
MYSQL_DATABASE=petconexao

# Redis
REDIS_HOST=localhost
REDIS_PORT=6379
REDIS_PASSWORD=sua_senha_redis

# JWT
JWT_SECRET=sua_chave_secreta_minimo_32_caracteres
JWT_EXPIRY_MINUTES=30

# APIs Externas
GOOGLE_MAPS_API_KEY=sua_chave
RECAPTCHA_SECRET_KEY=sua_chave
VIACEP_API_URL=https://viacep.com.br/ws

# Environment
ASPNETCORE_ENVIRONMENT=Development
APP_URL=http://localhost:5000
FRONTEND_URL=http://localhost:3000
```

### Passo 4: Preparar Banco de Dados
```bash
cd PetConexaoAPI

# Criar banco
dotnet ef database create

# Executar migrations
dotnet ef database update

# Seed com dados de teste
dotnet ef database update --seed
```

### Passo 5: Iniciar Aplicação

**Terminal 1 - Backend**:
```bash
cd PetConexaoAPI
dotnet run
# Acessa em http://localhost:5000
# Swagger em http://localhost:5000/swagger
```

**Terminal 2 - Frontend**:
```bash
# Frontend é estático, pode servir com:
python3 -m http.server 3000
# Ou usar VS Code Live Server
# Acessa em http://localhost:3000
```

---

## 4. ESTRUTURA DO PROJETO

### Backend
```
PetConexaoAPI/
├── Controllers/          # Endpoints HTTP
│   ├── UsuariosController.cs
│   ├── CuidadoresController.cs
│   ├── AgendamentosController.cs
│   └── ...
├── Models/              # Entidades de banco
│   ├── Usuario.cs
│   ├── Cuidador.cs
│   ├── Agendamento.cs
│   └── ...
├── Services/            # Lógica de negócio
│   ├── AuthService.cs
│   ├── CuidadoresService.cs
│   ├── AgendamentoService.cs
│   └── ...
├── DTOs/                # Data Transfer Objects
│   ├── AuthDtos.cs
│   ├── UsuarioDtos.cs
│   ├── CuidadorDtos.cs
│   └── ...
├── Data/                # Contexto EF Core
│   ├── PetConexaoContext.cs
│   └── Database.cs
├── Middleware/          # Interceptadores HTTP
│   ├── CorrelationIdMiddleware.cs
│   ├── CSRFProtectionMiddleware.cs
│   ├── GlobalExceptionHandlingMiddleware.cs
│   └── ...
├── Validators/          # FluentValidation
├── Exceptions/          # Custom exceptions
├── Migrations/          # EF Core migrations
└── Program.cs           # Configuração app
```

### Frontend
```
/
├── index.html              # Página principal (home, busca, login, agendamento)
├── cuidador.html           # Portal do Cuidador (agenda, solicitações, calendário)
├── dashboard.html          # Painel Admin
│
├── Css/
│   ├── index.css           # Estilos da home + modal agendamento 3 etapas + btn-portal
│   ├── cuidador.css        # Estilos exclusivos do portal do cuidador
│   └── style.css           # Estilos complementares globais
│
├── JS/
│   ├── index.js            # Lógica principal: login demo, agendamento, busca, chatbot
│   └── cuidador.js         # Lógica do portal do cuidador (auth, filtros, calendário)
│
└── Imgs/                   # Imagens estáticas
```

#### Fluxo de autenticação (frontend offline)
| Credencial | Tipo | Destino após login |
|-----------|------|-------------------|
| `admin@petconexao.com` | Admin | `dashboard.html` |
| `cuidador@petconexao.com` | Cuidador | `cuidador.html` |
| `usuario@petconexao.com` | Dono de Pet | Permanece em `index.html` |

Após retornar à home, o botão **"Meu Portal"** / **"Dashboard"** aparece na navbar para re-acessar o portal.

---

## 5. CONVENÇÕES DE CÓDIGO

### C# Backend

#### Naming
```csharp
// Classes e Métodos: PascalCase
public class UsuarioService { }
public async Task<UsuarioDto> GetUsuarioById(int id) { }

// Propriedades: PascalCase
public string Email { get; set; }

// Constantes: UPPER_SNAKE_CASE
private const int MAX_LOGIN_ATTEMPTS = 5;
private const string CACHE_KEY_PREFIX = "usuario:";

// Parâmetros e variáveis locais: camelCase
var usuarioId = 1;
string senhaHash = BCrypt.HashPassword(senha);
```

#### Async/Await
```csharp
// Sempre use async para I/O
public async Task<IActionResult> Get()
{
    var dados = await _service.GetDataAsync();
    return Ok(dados);
}

// Task sem retorno para void
public async Task ProcessAsync()
{
    await _service.DoWorkAsync();
}
```

#### Null Handling
```csharp
// Usar null-coalescing operator
var nome = usuario?.Nome ?? "Desconhecido";

// Null-forgiving operator com cuidado
var valor = obj!.Propriedade;
```

#### LINQ
```csharp
// Preferir query syntax
var usuarios = from u in context.Usuarios
               where u.Ativo == true
               orderby u.Nome
               select u;

// Ou method chaining claro
var usuarios = context.Usuarios
    .Where(u => u.Ativo)
    .OrderBy(u => u.Nome)
    .ToList();
```

### JavaScript Frontend

#### Naming
```javascript
// Classes e construtores: PascalCase
class PasswordValidator { }

// Funções e métodos: camelCase
function validateEmail(email) { }

// Constantes: UPPER_SNAKE_CASE
const API_BASE_URL = 'http://localhost:5000/api/v1';
const MAX_RETRIES = 3;

// Variáveis: camelCase
let isLoading = false;
const userData = { name: 'João' };
```

#### Arrow Functions
```javascript
// Preferir arrow functions modernas
const usuarios = data.map(u => ({ ...u, ativo: true }));

// Callbacks
setTimeout(() => {
    console.log('Timeout');
}, 1000);
```

#### Async/Await
```javascript
// Usar async/await para promises
async function fetchUsuarios() {
    try {
        const response = await fetch('/api/usuarios');
        const data = await response.json();
        return data;
    } catch (error) {
        console.error('Erro:', error);
        throw error;
    }
}
```

---

## 6. PADRÕES DE DESENVOLVIMENTO

### Backend - Service Layer
```csharp
// Controllers: Apenas HTTP concerns
[ApiController]
[Route("api/v1/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;
    
    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _service.LoginAsync(request);
        return Ok(result);
    }
}

// Services: Lógica de negócio
public class UsuarioService : IUsuarioService
{
    private readonly PetConexaoContext _context;
    private readonly IRedisCache _cache;
    
    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // Validação
        if (!request.IsValid())
            throw new ValidationException();
        
        // Busca do usuário
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == request.Email);
        
        if (usuario == null)
            throw new NotFoundException();
        
        // Verificação de senha
        if (!BCrypt.Verify(request.Senha, usuario.SenhaHash))
            throw new UnauthorizedException();
        
        // Gerar tokens
        var token = GenerateJwt(usuario);
        var refreshToken = GenerateRefreshToken();
        
        // Cache
        await _cache.SetAsync($"token:{usuario.Id}", token, TimeSpan.FromMinutes(30));
        
        return new LoginResponse { Token = token, RefreshToken = refreshToken };
    }
}
```

### Frontend - Module Pattern
```javascript
// Módulo com ES6 export/import
class AuthService {
    static async login(email, password) {
        try {
            const response = await apiClient.post('/usuarios/login', {
                email,
                senha: password
            });
            
            localStorage.setItem('token', response.token);
            localStorage.setItem('refreshToken', response.refreshToken);
            
            return response;
        } catch (error) {
            console.error('Login error:', error);
            throw error;
        }
    }
    
    static logout() {
        localStorage.removeItem('token');
        localStorage.removeItem('refreshToken');
        window.location.href = '/';
    }
}

export default AuthService;

// Uso em outro módulo
import AuthService from './services/authService.js';

const result = await AuthService.login('email@test.com', 'Pass@123');
```

---

## 7. TESTES

### Rodando Testes Localmente

```bash
# Todos os testes
dotnet test

# Testes específicos
dotnet test --filter "UT-AUTH*"

# Com cobertura
dotnet test /p:CollectCoverage=true

# Watch mode
dotnet watch test
```

### Escrevendo Novo Teste

```csharp
[Fact]
public async Task SeuTesteAqui_Quando_Entao()
{
    // Arrange - Preparar dados
    var usuario = new Usuario { Email = "test@test.com" };
    var mockDb = new Mock<IPetConexaoContext>();
    
    // Act - Executar
    var service = new UsuarioService(mockDb.Object);
    var result = await service.CreateAsync(usuario);
    
    // Assert - Verificar
    Assert.NotNull(result);
    Assert.Equal("test@test.com", result.Email);
}
```

---

## 8. FLUXO DE CONTRIBUIÇÃO

### Passo 1: Criar Branch
```bash
git checkout -b feature/sua-feature
# ou
git checkout -b fix/seu-bug
# ou
git checkout -b refactor/sua-refatoracao
```

### Passo 2: Fazer Mudanças
```bash
# Editar arquivos
# Testar localmente
dotnet test
```

### Passo 3: Commit
```bash
git add .
git commit -m "feat: descrição clara do que foi feito"
# ou
git commit -m "fix: correção de bug XYZ"
```

### Passo 4: Push e Pull Request
```bash
git push origin feature/sua-feature
# Abrir PR no GitHub
```

### Passo 5: Code Review
- Aguardar revisão
- Fazer ajustes se solicitado
- Merge quando aprovado

### Commit Message Format
```
<tipo>(<escopo>): <assunto>

<corpo>

<rodapé>
```

**Tipos**:
- `feat`: Nova funcionalidade
- `fix`: Correção de bug
- `docs`: Documentação
- `refactor`: Refatoração sem mudança de funcionalidade
- `test`: Adicionar testes
- `style`: Formatação

**Exemplo**:
```
feat(agendamento): adicionar filtro por data

Permite usuários filtrar agendamentos por intervalo de datas.
Implementa validação no backend e frontend.

Fixes #123
```

---

## 9. BOAS PRÁTICAS

### ✅ DO's
- [x] Escrever testes para novas funcionalidades
- [x] Usar nomes descritivos em variáveis e funções
- [x] Documentar código complexo
- [x] Fazer commit com mensagens claras
- [x] Revisar código antes de push
- [x] Usar async/await para operações assincronas
- [x] Validar entrada de usuário
- [x] Usar cache apropriadamente

### ❌ DON'Ts
- [ ] Não fazer commits sem testes
- [ ] Não deixar código morto
- [ ] Não usar nomes vagos (data1, temp, x)
- [ ] Não fazer funções muito grandes (> 50 linhas)
- [ ] Não ignorar warnings de compiler
- [ ] Não harduclear valores (usar config)
- [ ] Não esquecer tratamento de erro
- [ ] Não fazer deploy sem código review

---

## 10. TROUBLESHOOTING

### Erro: "dotnet not found"
```bash
# Verificar PATH
dotnet --version

# Se não encontrar, instalar .NET SDK
# https://dotnet.microsoft.com/download
```

### Erro: "Cannot connect to database"
```bash
# Verificar MySQL
mysql -u root -p

# Se não houver, iniciar:
sudo systemctl start mysql
# ou
mysql.server start  # macOS
```

### Erro: "Port 5000 already in use"
```bash
# Encontrar processo
lsof -i :5000

# Matar processo
kill -9 PID

# Ou usar porta diferente
dotnet run --urls="http://localhost:5001"
```

### Erro: "Module not found (JavaScript)"
```bash
# Verificar import path
import AuthService from '../services/authService.js';

# Deve incluir extensão .js
# Path deve ser relativo correto
```

---

## 11. RECURSOS ÚTEIS

### Documentação
- [PetConexão Docs](./00-LEIA-PRIMEIRO.md)
- [Arquitetura](./03-ARQUITETURA.md)
- [API Endpoints](./05-COMPONENTES.md)
- [Regras de Negócio](./06-REGRAS-NEGOCIO.md)

### Ferramentas Recomendadas
- **VS Code** - Editor (com C# extension)
- **Postman** - Testar APIs
- **DBeaver** - Gerenciar MySQL
- **Redis Desktop Manager** - Visualizar Redis
- **Git Bash** - Terminal Git

### Tutoriais
- [C# Async/Await](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [JavaScript Modules](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules)
- [REST APIs](https://restfulapi.net/)

---

## 12. SUPORTE

### Encontrou um Bug?
1. Procure em Issues existentes
2. Se não encontrar, abra novo issue com:
   - Descrição do problema
   - Passos para reproduzir
   - Comportamento esperado vs. atual
   - Versão do sistema, SO, navegador

### Tem uma Ideia?
1. Abra uma Discussion
2. Descreva o caso de uso
3. Explique o valor agregado

### Precisa de Ajuda?
- Slack: #desenvolvimento
- Email: dev-team@petconexao.com
- Docs: Leia primeiro!

---

**Bem-vindo ao time!** 🚀

Qualquer dúvida, não hesite em perguntar. Happy coding!

