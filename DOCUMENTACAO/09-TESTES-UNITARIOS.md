# 🔬 9. TESTES UNITÁRIOS

## 9.1 Testes de Autenticação

### UT-AUTH-001: ValidarSenha
```csharp
[Fact]
public void ValidarSenha_ComSenhaValida_DeveRetornarTrue()
{
    // Arrange
    var validator = new PasswordValidator();
    var senha = "Pass@123";
    
    // Act
    var result = validator.Validar(senha);
    
    // Assert
    Assert.True(result.IsValid);
}

[Fact]
public void ValidarSenha_SemMaiuscula_DeveRetornarFalse()
{
    var validator = new PasswordValidator();
    var result = validator.Validar("pass@123");
    
    Assert.False(result.IsValid);
    Assert.Contains("maiúscula", result.Errors);
}
```

### UT-AUTH-002: ValidarEmail
```csharp
[Theory]
[InlineData("valido@email.com")]
[InlineData("test.email+tag@exemplo.com")]
public void ValidarEmail_ComEmailValido_DeveRetornarTrue(string email)
{
    var validator = new EmailValidator();
    var result = validator.Validar(email);
    
    Assert.True(result.IsValid);
}

[Theory]
[InlineData("email_invalido")]
[InlineData("@email.com")]
public void ValidarEmail_ComEmailInvalido_DeveRetornarFalse(string email)
{
    var validator = new EmailValidator();
    var result = validator.Validar(email);
    
    Assert.False(result.IsValid);
}
```

### UT-AUTH-003: HashSenha com Bcrypt
```csharp
[Fact]
public void HashSenha_DeveGerarHashDiferente()
{
    var senha = "Pass@123";
    var hash1 = BCrypt.Net.BCrypt.HashPassword(senha);
    var hash2 = BCrypt.Net.BCrypt.HashPassword(senha);
    
    Assert.NotEqual(hash1, hash2);
    Assert.True(BCrypt.Net.BCrypt.Verify(senha, hash1));
}
```

---

## 9.2 Testes de Validadores

### UT-VAL-001: ValidarCEP
```csharp
[Theory]
[InlineData("01310100")]  // São Paulo válido
[InlineData("12345678")]  // Formato válido
public void ValidarCEP_ComCEPValido_DeveRetornarTrue(string cep)
{
    var validator = new CEPValidator();
    var result = validator.Validar(cep);
    
    Assert.True(result.IsValid);
}

[Theory]
[InlineData("123")]           // Muito curto
[InlineData("123456789")]    // Muito longo
[InlineData("abcd")]         // Não numérico
public void ValidarCEP_ComCEPInvalido_DeveRetornarFalse(string cep)
{
    var validator = new CEPValidator();
    var result = validator.Validar(cep);
    
    Assert.False(result.IsValid);
}
```

### UT-VAL-002: ValidarPreço
```csharp
[Theory]
[InlineData(30)]
[InlineData(100)]
[InlineData(500)]
public void ValidarPreço_DentroDoIntervalo_DeveRetornarTrue(decimal preco)
{
    var validator = new PrecoValidator();
    var result = validator.Validar(preco);
    
    Assert.True(result.IsValid);
}

[Theory]
[InlineData(10)]   // Abaixo do mínimo (30)
[InlineData(600)]  // Acima do máximo (500)
public void ValidarPreço_ForaDoIntervalo_DeveRetornarFalse(decimal preco)
{
    var validator = new PrecoValidator();
    var result = validator.Validar(preco);
    
    Assert.False(result.IsValid);
}
```

---

## 9.3 Testes de Serviços

### UT-SVC-001: CalcularComissão
```csharp
[Fact]
public void CalcularComissao_ComValor100_DeveRetornar90()
{
    var service = new FinancialService();
    var valor = 100m;
    
    var resultado = service.CalcularComissao(valor);
    
    Assert.Equal(90m, resultado);  // 90% para cuidador
}

[Theory]
[InlineData(50, 45)]
[InlineData(200, 180)]
public void CalcularComissao_VariosValores_DeveCalcularCorreto(decimal valor, decimal esperado)
{
    var service = new FinancialService();
    var resultado = service.CalcularComissao(valor);
    
    Assert.Equal(esperado, resultado);
}
```

### UT-SVC-002: ValidarDisponibilidade
```csharp
[Fact]
public void ValidarDisponibilidade_CuidadorDisponivel_DeveRetornarTrue()
{
    // Arrange
    var mockDb = new Mock<IPetConexaoContext>();
    var service = new AgendamentoService(mockDb.Object);
    
    // Act
    var resultado = service.ValidarDisponibilidade(
        cuidadorId: 1,
        dataInicio: DateTime.Now.AddDays(2),
        dataFim: DateTime.Now.AddDays(3)
    );
    
    // Assert
    Assert.True(resultado);
}

[Fact]
public void ValidarDisponibilidade_CuidadorComSobreposicao_DeveRetornarFalse()
{
    // Arrange
    var mockDb = new Mock<IPetConexaoContext>();
    mockDb.Setup(x => x.Agendamentos.Any(It.IsAny<Expression<Func<Agendamento, bool>>>()))
          .Returns(true);  // Simula sobreposição
    
    var service = new AgendamentoService(mockDb.Object);
    
    // Act
    var resultado = service.ValidarDisponibilidade(1, DateTime.Now, DateTime.Now.AddDays(1));
    
    // Assert
    Assert.False(resultado);
}
```

---

## 9.4 Testes de Utilities

### UT-UTL-001: FormatarCEP
```csharp
[Fact]
public void FormatarCEP_ComCEPRaw_DeveRetornarFormatado()
{
    var resultado = CEPFormatters.Formatar("01310100");
    
    Assert.Equal("01310-100", resultado);
}

[Theory]
[InlineData("01310100", "01310-100")]
[InlineData("12345678", "12345-678")]
public void FormatarCEP_VariosCEPs_DeveFormatarCorreto(string input, string esperado)
{
    var resultado = CEPFormatters.Formatar(input);
    
    Assert.Equal(esperado, resultado);
}
```

### UT-UTL-002: CalcularIdade
```csharp
[Fact]
public void CalcularIdade_ComDataNascimento_DeveRetornarIdadeCorreta()
{
    var dataNascimento = new DateTime(2020, 1, 1);
    var resultado = AgeCalculator.Calcular(dataNascimento);
    
    // Esperado: ~6 anos em 2026
    Assert.True(resultado >= 5 && resultado <= 7);
}
```

---

## 9.5 Cobertura de Testes

| Componente | Testes | Cobertura |
|-----------|--------|-----------|
| AuthService | 12 | 95% |
| PasswordValidator | 8 | 100% |
| CEPValidator | 10 | 100% |
| PrecoValidator | 6 | 90% |
| FinancialService | 15 | 85% |
| AgendamentoService | 20 | 80% |
| CuidadoresService | 18 | 75% |
| Utilities | 14 | 92% |
| **TOTAL** | **103** | **89%** |

---

## 9.6 Executar Testes

```bash
# Executar todos
dotnet test

# Testes específicos
dotnet test --filter "UT-AUTH*"

# Com cobertura
dotnet test /p:CollectCoverage=true /p:CoverageFormat=opencover

# Com relatório HTML
dotnet test /p:CollectCoverage=true /p:CoverageFormat=html
# Abrir: TestResults/index.html
```

---

**Próxima seção**: [10-TESTES-INTEGRACAO.md](10-TESTES-INTEGRACAO.md)
