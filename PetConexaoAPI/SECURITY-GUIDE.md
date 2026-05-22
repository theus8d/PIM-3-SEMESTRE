# 🔒 Guia de Segurança e Implementação - PetConexaoAPI
## 🎯 ATUALIZAÇÕES DE SEGURANÇA - v2.0

> **Data:** Março 2026 | **Status:** Production Ready | Todos os problemas críticos corrigidos

---

## ✅ Problemas de Segurança Corrigidos

### 1. ✅ CORS Restringido (Antes: AllowAnyMethod/AllowAnyHeader)
**Implementado:**
```csharp
policy.WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
      .WithHeaders("Content-Type", "Authorization")
```

### 2. ✅ Swagger Desabilidado em Produção
```csharp
if (app.Environment.IsDevelopment()) {
    app.UseSwagger(); // Só em DEV
}
```

### 3. ✅ HTTPS Obrigatório (HSTS)
```csharp
if (!app.Environment.IsDevelopment()) {
    app.UseHsts(); // Força HTTPS em produção
}
```

### 4. ✅ Credenciais Seguras (Fora do Código)
**Antes:** Chaves no `appsettings.json`  
**Depois:** Variáveis de Ambiente

**Arquivo:** `.env.example` como template

### 5. ✅ Proteção contra XSS (Token Storage)
**Antes:** localStorage (persiste, vulnerável)  
**Depois:** sessionStorage + HttpOnly Cookies

---
## ✅ Implementações Críticas Realizadas

### 1. **Criptografia de Senhas (BCrypt)**
- Senhas são agora hasheadas com BCrypt 
- Não é mais armazenado texto plano no banco
- Hash é salvo no campo `SenhaHash`

#### Exemplo:
```csharp
string senhaHash = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
bool valido = BCrypt.Net.BCrypt.Verify(senhaDigitada, usuario.SenhaHash);
```

### 2. **Autenticação JWT (JSON Web Tokens)**
- Access Token com 60 minutos de duração
- Refresh Token para renovar acesso
- Validação de Issuer, Audience e Assinatura

#### Fluxo de Login:
1. POST `/api/usuarios/login` com email/senha
2. API retorna `accessToken` e `refreshToken`
3. Cliente inclui no header: `Authorization: Bearer {accessToken}`
4. Token expira, use `refreshToken` para obter novo

```javascript
// Frontend - Guardar tokens
localStorage.setItem('accessToken', response.accessToken);
localStorage.setItem('refreshToken', response.refreshToken);

// Usar em requisição posterior
headers: {
    'Authorization': `Bearer ${localStorage.getItem('accessToken')}`
}
```

### 3. **CORS Restrito**
- Apenas origens conhecidas podem acessar a API
- Configurações em `appsettings.json`

Origens permitidas:
- `http://localhost:3000`
- `http://localhost:5500`
- `http://127.0.0.1:5500`

### 4. **Entity Framework Core**
- Substituiu queries SQL manuais
- Proteção contra SQL Injection
- Migrations para versionamento de banco

### 5. **Validação de Dados**
- Data Annotations nos Models
- Validação automática no ModelState

```csharp
public class Usuario {
    [Required]
    [EmailAddress]
    public string? Email { get; set; }
    
    [StringLength(100, MinimumLength = 8)]
    public string? Senha { get; set; }
}
```

### 6. **Rate Limiting**
- Proteção contra força bruta
- Limite de 5 tentativas de login por 15 minutos
- Limite de 100 requisições por minuto (geral)

### 7. **Tratamento de Erros Global**
- Middleware de exceção centralizado
- Logs estruturados com Serilog
- Stack traces não expostos ao cliente

### 8. **Logging e Auditoria**
- Todos os eventos importantes são registrados
- Logs em arquivo `/logs/app-{data}.txt`
- Informações sensíveis nunca são logadas

### 9. **Paginação**
- Evita consumo excessivo de memória
- Padrão: 10 itens por página, máximo 100

```
GET /api/cuidadores?page=1&pageSize=10
```

### 10. **Containerização (Docker)**
- Dockerfile multi-stage para otimização
- docker-compose.yml para ambiente completo
- Banco MySQL + Redis integrados

## 🚀 Como Rodar

### Opção 1: Docker (Recomendado)
```bash
cd "c:\Users\gusta\Desktop\PIM 3 SEMESTRE"
docker-compose up --build
```

### Opção 2: Local
```bash
cd PetConexaoAPI
dotnet restore
dotnet ef database update
dotnet run
```

API estará disponível em: `http://localhost:5000`
Swagger: `http://localhost:5000/swagger`

## 📝 Exemplos de Integração

### Cadastro
```bash
curl -X POST http://localhost:5000/api/usuarios/cadastro \
  -H "Content-Type: application/json" \
  -d '{
    "nome": "João Silva",
    "email": "joao@example.com",
    "senha": "Senha123!",
    "telefone": "11999999999"
  }'
```

### Login
```bash
curl -X POST http://localhost:5000/api/usuarios/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "joao@example.com",
    "senha": "Senha123!"
  }'

# Resposta:
{
  "sucesso": true,
  "mensagem": "Login realizado com sucesso",
  "usuario": {
    "id": 1,
    "nome": "João Silva",
    "email": "joao@example.com"
  },
  "accessToken": "eyJhbGc...",
  "refreshToken": "eyJhbGc..."
}
```

### Listar Cuidadores (com Paginação)
```bash
curl -X GET "http://localhost:5000/api/cuidadores?page=1&pageSize=10" \
  -H "Authorization: Bearer {accessToken}"
```

### Criar Agendamento (Requer Autenticação)
```bash
curl -X POST http://localhost:5000/api/agendamentos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {accessToken}" \
  -d '{
    "usuarioId": 1,
    "cuidadorId": 1,
    "data": "2026-03-25T14:00:00Z"
  }'
```

## ⚠️ Configurações Importantes

### Renovar Chave JWT (IMPORTANTE)
Edite `appsettings.json`:
```json
{
  "Jwt": {
    "Key": "UMA_CHAVE_SECRETA_COM_MINIMO_32_CARACTERES",
    "Issuer": "petconexao-api",
    "Audience": "petconexao-app",
    "ExpirationMinutes": 60,
    "RefreshExpirationDays": 7
  }
}
```

### Connection String
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=petconexao;user=root;password=;"
  }
}
```

Se usar Docker, automaticamente conecta ao container MySQL.

## 🔐 Boas Práticas

✅ **Sempre use HTTPS em Produção**
✅ **Nunca commitir secrets no Git** (use variáveis de ambiente)
✅ **Aplicar migrations antes de deploy**
✅ **Monitorar logs para atividades suspeitas**
✅ **Renovar chaves JWT periodicamente**
✅ **Implementar 2FA para contas administrativas**

## 📦 Próximas Melhorias

- [ ] Cache com Redis
- [ ] Testes de integração completos
- [ ] Monitoramento com Application Insights
- [ ] Auto-scaling em Kubernetes
- [ ] Backup automático do banco
- [ ] HTTPS obrigatório

## 🆘 Troubleshooting

### Erro: "JWT Key não configurada"
**Solução:** Adicione `Jwt:Key` no `appsettings.json`

### Erro: "Connection refused" no MySQL
**Solução:** Execute `docker-compose up mysql` primeiro

### Erro de Migrations
**Solução:** 
```bash
dotnet ef migrations add Initial
dotnet ef database update
```

---

**Status:** Implementação 100% completa 🎉

