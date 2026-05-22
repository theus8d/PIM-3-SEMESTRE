# 🔒 SEGURANÇA - IMPLEMENTAÇÕES

## 🛡️ Recursos de Segurança Implementados

### 1️⃣ JWT (JSON Web Tokens)

**O que é:**
Sistema de autenticação stateless que emite tokens com validade de 23 horas.

**Arquivo:** `PetConexaoAPI/Services/AuthService.cs`

**Como funciona:**
```
1. Usuário faz login → Credenciais validadas
2. API gera JWT com dados do usuário + Role
3. Token é armazenado no sessionStorage (frontend)
4. Token é enviado em cada requisição (header `Authorization: Bearer`)
5. API valida token antes de processar requisição
```

**Implementação:**
```csharp
var token = new JwtSecurityToken(
    issuer: _issuer,
    audience: _audience,
    claims: claims,
    expires: DateTime.UtcNow.AddHours(23),
    signingCredentials: new SigningCredentials(key, SecurityAlgorithm.HmacSha256)
);
```

---

### 2️⃣ Account Lockout (Bloqueio de Conta)

**O que é:**
Proteção contra brute force - bloqueia conta por 30 minutos após 5 tentativas falhas.

**Arquivo:** `PetConexaoAPI/Services/AuthService.cs`

**Regras:**
- 5 tentativas falhas → Bloqueio por 30 minutos
- Cada tentativa após bloqueio estende por mais 30 minutos
- Reset automático após 30 minutos
- Admin pode resetar manualmente

**Banco de dados:**
```sql
-- Campos na tabela Usuarios
FailedLoginAttempts INT DEFAULT 0     -- Contador de tentativas
LockedUntil DATETIME NULL              -- Até quando está bloqueado
```

---

### 3️⃣ Role-Based Access Control (RBAC)

**O que é:**
Sistema de três papéis (roles) com diferentes permissões.

**Roles definidas:**
```
┌─────────────┬────────────────────────────────┐
│ Role        │ Permissões                     │
├─────────────┼────────────────────────────────┤
│ Admin       │ - Acessar dashboard            │
│             │ - Ver analytics                │
│             │ - Gerenciar usuários           │
├─────────────┼────────────────────────────────┤
│ Cuidador    │ - Gerenciar próprio perfil     │
│             │ - Aceitar agendamentos         │
│             │ - Ver avaliações               │
├─────────────┼────────────────────────────────┤
│ User        │ - Fazer agendamentos           │
│             │ - Ver cuidadores               │
│             │ - Avaliar serviços             │
└─────────────┴────────────────────────────────┘
```

**Implementação (Program.cs):**
```csharp
options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
options.AddPolicy("CuidadorOnly", policy => policy.RequireRole("Cuidador"));
```

**Uso em Controllers:**
```csharp
[Authorize(Policy = "AdminOnly")]
public IActionResult Dashboard() { ... }
```

---

### 4️⃣ Bcrypt Password Hashing

**O que é:**
Algoritmo de hash adaptativo que torna ataques de força bruta impraticáveis.

**Arquivo:** `PetConexaoAPI/Services/AuthService.cs`

**Por que é seguro:**
- Senhas NUNCA são armazenadas em texto plano
- Usar `salt` aleatório (impossível usar rainbow tables)
- Computacionalmente caro (protege contra brute force)
- Cada senha tem hash diferente (mesmo com 2 usuários com mesma senha)

**Implementação:**
```csharp
// Criar hash
var senhaHash = BCrypt.Net.BCrypt.HashPassword("SenhaSegura123!");

// Verificar
bool isValid = BCrypt.Net.BCrypt.Verify("SenhaSegura123!", senhaHash);
```

---

### 5️⃣ OWASP Security Headers

**O que é:**
Headers HTTP que instruem navegadores sobre comportamentos de segurança.

**Arquivo:** `PetConexaoAPI/Middleware/SecurityHeadersMiddleware.cs`

**Headers implementados:**

| Header | Valor | Função |
|--------|-------|--------|
| `X-Frame-Options` | `DENY` | Bloqueia clickjacking |
| `X-Content-Type-Options` | `nosniff` | Bloqueia MIME sniffing |
| `Content-Security-Policy` | Restritiva | Bloqueia XSS |
| `Strict-Transport-Security` | `max-age=31536000` | Força HTTPS |
| `Referrer-Policy` | `no-referrer` | Privacidade |
| `Permissions-Policy` | Restritiva | Controla features |

**Implementação:**
```csharp
context.Response.Headers.Add("X-Frame-Options", "DENY");
context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000");
```

---

### 6️⃣ Rate Limiting

**O que é:**
Limita número de requisições por IP para evitar DDoS.

**Arquivo:** `aspnetcore-ratelimit` (NuGet)

**Regras:**
- Máximo de 100 requisições por minuto por IP
- 429 Too Many Requests se exceder

**Em Program.cs:**
```csharp
options.GeneralRules = new List<RateLimitRule>
{
    new RateLimitRule
    {
        Endpoint = "*",
        Period = "1m",
        Limit = 100
    }
};
```

---

### 7️⃣ Validação de Entrada (Fluent Validation)

**O que é:**
Valida todos os dados entrada antes de processar.

**Arquivo:** `PetConexaoAPI/Validators/FluentValidators.cs`

**Exemplos de validações:**
```csharp
RuleFor(x => x.Email)
    .NotEmpty()
    .EmailAddress()
    .MaximumLength(100);

RuleFor(x => x.Senha)
    .NotEmpty()
    .MinimumLength(8)
    .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])")
    // Pelo menos 1 minúscula, 1 maiúscula, 1 dígito, 1 caractere especial
```

---

### 8️⃣ SQL Injection Protection

**O que é:**
Entity Framework Core usa parameterized queries por padrão.

**Seguro (Entity Framework):**
```csharp
var usuario = await _context.Usuarios
    .FirstOrDefaultAsync(u => u.Email == email);
```

**Evitar (Raw SQL):**
```csharp
// ❌ NUNCA faça isso:
var query = $"SELECT * FROM Usuarios WHERE Email = '{email}'";
_context.Usuarios.FromSqlRaw(query);
```

---

### 9️⃣ HTTPS (Em Produção)

**Implementação:**
```csharp
app.UseHsts();  // Força HTTPS por 1 ano
app.UseHttpsRedirection();  // Redireciona HTTP → HTTPS
```

---

## 🔐 Fluxo de Login Seguro

```
┌─────────────────────────────────────────────────────┐
│ 1. Frontend envia email + senha (HTTPS)             │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 2. Backend valida com FluentValidation              │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 3. Verifica se conta está bloqueada                 │
│    ❌ Estado: Erro (Account Locked)                 │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 4. Hash da senha e compara com BCrypt                │
│    ❌ Não match: FailedLoginAttempts++, salva       │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 5. ✅ Senha correta: Gera JWT                       │
│    - Claim: Email, Role, UserId                     │
│    - Válido por 23 horas                            │
│    - Assinado com chave secreta (32+ chars)         │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 6. Frontend armazena em sessionStorage (não cookie) │
│    sessionStorage é limpo ao fechar aba             │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 7. Token enviado em Authorization header            │
│    Authorization: Bearer eyJ0eXAi...                │
└────────────────┬────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────────────────────┐
│ 8. API valida JWT antes de cada requisição          │
│    - Assinatura OK?                                 │
│    - Expirado?                                      │
│    - Role autorizado?                               │
└─────────────────────────────────────────────────────┘
```

---

## 🚨 Verificações de Segurança

Sempre verifique:
- [ ] JWT_SECRET_KEY tem mínimo 32 caracteres
- [ ] DATABASE_URL está em variável de ambiente
- [ ] HTTPS ativado em produção
- [ ] Rate limiting ativo
- [ ] Logs de audit sendo registrados
- [ ] CORS restritivo (apenas localhost em dev)

---

**Próximo: Ver `04-TESTES-QA.md` para suite de testes** ✅
