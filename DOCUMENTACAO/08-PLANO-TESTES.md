# 🧪 8. PLANO GERAL DE TESTES

## 8.1 Estratégia de Testes

### Pirâmide de Testes Recomendada

```
                    ▲
                   /│\
                  / │ \         Testes de Aceitação (Baixo)
                 /  │  \        - End-to-End
                /   │   \       - 10% do total
               ────────────
              /    │      \    Testes de Integração (Médio)
             /     │       \   - API + BD + Cache
            /      │        \  - 30% do total
           ──────────────────
          /        │         \ Testes Unitários (Alto)
         /         │          \ - Classes, métodos
        /          │           \ - 60% do total
       ────────────────────────
```

### Cobertura de Testes

| Tipo | Cobertura | Prioridade | Ferramentas |
|------|-----------|-----------|------------|
| **Unitários** | 80%+ | 🔴 CRÍTICA | xUnit, Moq |
| **Integração** | 70%+ | 🟡 ALTA | xUnit, WebApplicationFactory |
| **Sistema** | 50%+ | 🟢 MÉDIA | Selenium, Postman |
| **Aceitação** | 30%+ | 🟢 MÉDIA | Manual + Automated |
| **Performance** | 100% críticos | 🟡 ALTA | JMeter, LoadRunner |
| **Segurança** | 100% críticos | 🔴 CRÍTICA | OWASP ZAP, Burp |

---

## 8.2 Fases de Teste

### Fase 1: Testes Unitários
**Quando**: Durante desenvolvimento
**O que testar**: 
- Services (AuthService, CuidadoresService, etc)
- Validators
- Utilities
- Helper methods

**Exemplo**:
```csharp
[Fact]
public void LoginRequest_WithValidCredentials_ShouldReturnToken()
{
    // Arrange
    var request = new LoginRequest { Email = "test@test.com", Senha = "Pass@123" };
    var service = new AuthService(mockContext, mockCache);
    
    // Act
    var result = service.Login(request);
    
    // Assert
    Assert.NotNull(result.Token);
    Assert.NotNull(result.RefreshToken);
}
```

### Fase 2: Testes de Integração
**Quando**: Depois dos unitários
**O que testar**:
- Endpoints (Controllers)
- Banco de dados (EF Core)
- Cache (Redis)
- Autenticação

**Exemplo**:
```csharp
[Fact]
public async Task Login_Endpoint_WithValidCredentials_Returns200()
{
    // Arrange
    var client = _factory.CreateClient();
    var loginRequest = new { email = "test@test.com", senha = "Pass@123" };
    
    // Act
    var response = await client.PostAsJsonAsync("/api/v1/usuarios/login", loginRequest);
    
    // Assert
    Assert.Equal(200, (int)response.StatusCode);
    var content = await response.Content.ReadAsAsync<LoginResponse>();
    Assert.NotNull(content.Token);
}
```

### Fase 3: Testes de Sistema
**Quando**: Integração concluída
**O que testar**:
- Fluxos completos (UC-01 a UC-14)
- Cenários reais
- Performance
- Segurança

### Fase 4: Testes de Aceitação
**Quando**: Antes de release
**O que testar**:
- Funcionalidades conforme requisitos
- UX/UI
- Acessibilidade

---

## 8.3 Ambientes de Teste

| Ambiente | Dados | Banco | Uso |
|----------|-------|-------|-----|
| **Local** | Mock/Fake | SQLite | Desenvolvimento |
| **Staging** | Dados de teste | MySQL | QA, relatórios |
| **Produção** | Dados reais | MySQL | Produção |

---

## 8.4 Dados de Teste

### Usuários de Teste

| Email | Senha | Tipo | Propósito |
|-------|-------|------|----------|
| `proprietario@test.com` | `Pass@123` | Proprietário | Testes proprietário |
| `cuidador@test.com` | `Pass@123` | Cuidador | Testes cuidador |
| `admin@test.com` | `Pass@123` | Admin | Testes administração |

### Dados de Seed

```sql
INSERT INTO Usuarios (Email, Nome, Tipo, Cidade, CEP) VALUES 
('proprietario@test.com', 'Prop Test', 'Proprietario', 'São Paulo', '01234567'),
('cuidador@test.com', 'Cuida Test', 'Cuidador', 'São Paulo', '01234567');

INSERT INTO Cuidadores (UsuarioId, Preco, Avaliacao) VALUES
(2, 80.00, 4.8);
```

---

## 8.5 Critérios de Aceitação de Testes

| Critério | Limite | Status |
|----------|--------|--------|
| Taxa de sucesso de testes unitários | >= 95% | ✅ |
| Taxa de sucesso de testes integração | >= 90% | ✅ |
| Taxa de sucesso de testes sistema | >= 85% | ✅ |
| Cobertura de código | >= 80% | ✅ |
| Performance (API) | < 2s | ✅ |
| Performance (Busca) | < 1s | ✅ |
| Segurança (OWASP) | 0 críticas | ✅ |

---

## 8.6 Calendário de Testes

```
┌─────────────────────────────────────────┐
│ Semana 1-2: Testes Unitários            │
│ - Testar Services                       │
│ - Testar Validators                     │
│ - Cobertura: 80%+                       │
├─────────────────────────────────────────┤
│ Semana 3-4: Testes de Integração        │
│ - Testar Controllers com BD             │
│ - Testar Endpoints                      │
│ - Testar Cache                          │
├─────────────────────────────────────────┤
│ Semana 5-6: Testes de Sistema           │
│ - Fluxos completos                      │
│ - Performance                           │
│ - Segurança                             │
├─────────────────────────────────────────┤
│ Semana 7-8: Testes de Aceitação         │
│ - Verificação com stakeholders          │
│ - Testes de UX                          │
│ - Correção de bugs                      │
└─────────────────────────────────────────┘
```

---

## 8.7 Metricas de Teste

| Métrica | Meta | Frequência |
|---------|------|-----------|
| Cobertura de Código | 80%+ | Por commit |
| Taxa de Defects | < 5/1000 LOC | Weekly |
| Tempo de execução suite | < 10 min | Por commit |
| Aprovação de testes | 100% | Pre-release |

---

## 8.8 Controle de Qualidade

### Checklist de Qualidade

- [ ] Todos os testes passam (unit, integration, system)
- [ ] Cobertura >= 80%
- [ ] Code review 100%
- [ ] OWASP validation
- [ ] Performance benchmarking
- [ ] Documentation updated
- [ ] Deploy checklist

---

**Próximas seções**: 
- [09-TESTES-UNITARIOS.md](09-TESTES-UNITARIOS.md)
- [10-TESTES-INTEGRACAO.md](10-TESTES-INTEGRACAO.md)
- [11-TESTES-SISTEMA.md](11-TESTES-SISTEMA.md)
- [12-TESTES-ACEITACAO.md](12-TESTES-ACEITACAO.md)
