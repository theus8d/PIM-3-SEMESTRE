# 🔗 10. TESTES DE INTEGRAÇÃO

## 10.1 Testes de Endpoint - Login

### IT-API-001: POST /api/v1/usuarios/login - Credenciais Válidas
```csharp
[Fact]
public async Task Login_ComCredenciaisValidas_Retorna200ComToken()
{
    // Arrange
    var client = _factory.CreateClient();
    var loginRequest = new
    {
        email = "proprietario@test.com",
        senha = "Pass@123"
    };

    // Act
    var response = await client.PostAsJsonAsync(
        "/api/v1/usuarios/login", 
        loginRequest
    );
    var content = await response.Content.ReadAsAsync<LoginResponse>();

    // Assert
    Assert.Equal(200, (int)response.StatusCode);
    Assert.NotNull(content.Token);
    Assert.NotNull(content.RefreshToken);
    Assert.NotEmpty(content.Token);
}
```

### IT-API-002: POST /api/v1/usuarios/login - Credenciais Inválidas
```csharp
[Fact]
public async Task Login_ComSenhaErrada_Retorna401()
{
    var client = _factory.CreateClient();
    var loginRequest = new { email = "test@test.com", senha = "WrongPassword" };

    var response = await client.PostAsJsonAsync("/api/v1/usuarios/login", loginRequest);

    Assert.Equal(401, (int)response.StatusCode);
}
```

---

## 10.2 Testes de Endpoint - Cuidadores

### IT-API-003: GET /api/v1/cuidadores/listar
```csharp
[Fact]
public async Task ListarCuidadores_Retorna200ComLista()
{
    var client = _factory.CreateClient();
    
    var response = await client.GetAsync("/api/v1/cuidadores/listar");
    var content = await response.Content.ReadAsAsync<List<CuidadorResponseDTO>>();

    Assert.Equal(200, (int)response.StatusCode);
    Assert.NotNull(content);
    Assert.IsType<List<CuidadorResponseDTO>>(content);
}
```

### IT-API-004: GET /api/v1/cuidadores/buscar?cidade=SãoPaulo
```csharp
[Fact]
public async Task BuscarCuidadores_ComFiltro_Retorna200ComResultados()
{
    var client = _factory.CreateClient();
    
    var response = await client.GetAsync("/api/v1/cuidadores/buscar?cidade=São Paulo");
    var content = await response.Content.ReadAsAsync<PaginatedResponse<CuidadorListDTO>>();

    Assert.Equal(200, (int)response.StatusCode);
    Assert.NotNull(content.Data);
}
```

---

## 10.3 Testes de Banco de Dados

### IT-DB-001: Inserir e Recuperar Usuário
```csharp
[Fact]
public async Task InsertUsuario_DeveSerRecuperado()
{
    // Arrange
    var usuario = new Usuario
    {
        Email = "novo@test.com",
        Nome = "Teste",
        Tipo = TipoUsuario.Proprietario,
        DataCriacacao = DateTime.UtcNow
    };

    // Act
    _context.Usuarios.Add(usuario);
    await _context.SaveChangesAsync();
    
    var recuperado = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == "novo@test.com");

    // Assert
    Assert.NotNull(recuperado);
    Assert.Equal("novo@test.com", recuperado.Email);
}
```

### IT-DB-002: Restrição Única de Email
```csharp
[Fact]
public async Task InsertUsuarioDuplicado_DeveThrowException()
{
    // Arrange
    var usuario1 = new Usuario { Email = "dup@test.com", Nome = "User1" };
    var usuario2 = new Usuario { Email = "dup@test.com", Nome = "User2" };

    _context.Usuarios.Add(usuario1);
    await _context.SaveChangesAsync();

    // Act & Assert
    _context.Usuarios.Add(usuario2);
    
    var ex = await Assert.ThrowsAsync<DbUpdateException>(
        async () => await _context.SaveChangesAsync()
    );
}
```

---

## 10.4 Testes de Cache (Redis)

### IT-CACHE-001: Armazenar e Recuperar do Cache
```csharp
[Fact]
public async Task SetCache_DeveRecuperarValor()
{
    // Arrange
    var cacheKey = "cuidador:1";
    var cuidador = new CuidadorResponseDTO { Id = 1, Nome = "João" };

    // Act
    await _cacheService.SetAsync(cacheKey, cuidador, TimeSpan.FromMinutes(30));
    var recuperado = await _cacheService.GetAsync<CuidadorResponseDTO>(cacheKey);

    // Assert
    Assert.NotNull(recuperado);
    Assert.Equal("João", recuperado.Nome);
}
```

### IT-CACHE-002: Invalidação de Cache
```csharp
[Fact]
public async Task InvalidarCache_DeveRetornarNull()
{
    var cacheKey = "test:key";
    await _cacheService.SetAsync(cacheKey, "valor");
    
    await _cacheService.InvalidateAsync(cacheKey);
    var resultado = await _cacheService.GetAsync<string>(cacheKey);

    Assert.Null(resultado);
}
```

---

## 10.5 Testes de Autenticação JWT

### IT-JWT-001: Validar Token JWT
```csharp
[Fact]
public void ValidarToken_ComTokenValido_DeveRetornarTrue()
{
    var jwtHandler = new JwtSecurityTokenHandler();
    var validationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSecret)),
        ValidateLifetime = true
    };

    var token = GenerateValidToken();
    var resultado = jwtHandler.ValidateToken(token, validationParameters, out _);

    Assert.NotNull(resultado);
    Assert.True(resultado.IsValid);
}
```

---

## 10.6 Testes com CSRF

### IT-SEC-001: Requisição sem CSRF Token
```csharp
[Fact]
public async Task PostSemCSRFToken_Retorna403Forbidden()
{
    var client = _factory.CreateClient();
    var request = new { email = "test@test.com" };

    var response = await client.PostAsJsonAsync("/api/v1/usuarios/registrar", request);

    Assert.Equal(403, (int)response.StatusCode);
}
```

---

## 10.7 Cobertura de Testes de Integração

| Área | Testes | Status |
|------|--------|--------|
| Auth Endpoints | 4 | ✅ |
| CRUD Endpoints | 12 | ✅ |
| Database | 6 | ✅ |
| Cache | 4 | ✅ |
| JWT | 3 | ✅ |
| Segurança | 5 | ✅ |
| **TOTAL** | **34** | **✅** |

---

## 10.8 Executar Testes de Integração

```bash
# Com WebApplicationFactory
dotnet test --filter "IT-*"

# Com banco de dados real
dotnet test --filter "IT-DB-*" --configuration Integration

# Relatório
dotnet test --logger "trx;LogFileName=integration-tests.trx"
```

---

**Próxima seção**: [11-TESTES-SISTEMA.md](11-TESTES-SISTEMA.md)
