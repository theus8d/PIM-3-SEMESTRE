# 🚀 PetConexaoAPI - Script de Testes Automatizados

## Como Executar

### ✅ Testes Rápidos (5 minutos)
```powershell
# No diretório do projeto:
Set-ExecutionPolicy -ExecutionPolicy Bypass -Scope Process
.\Scripts\test-all.ps1 -OnlyQuick
```

### 🔥 Testes Completos (10 minutos + performance)
```powershell
.\Scripts\test-all.ps1
```

### 📝 Com Saída Detalhada
```powershell
.\Scripts\test-all.ps1 -Verbose
```

## Antes de Rodar ⚠️

### 1. Docker Compose
```bash
docker-compose up -d
docker-compose ps  # Verificar se 3 containers estão rodando
```

### 2. .NET CLI
```bash
dotnet --version  # Deve ser 8.0+
```

### 3. K6 (opcional, para performance test)
```bash
# Windows com Chocolatey:
choco install k6

# Ou baixe em: https://github.com/grafana/k6/releases
```

## O que o Script Testa

### PARTE 1: Setup (2 testes)
- ✅ docker-compose status (3 containers rodando)
- ✅ API health check

### PARTE 2: Autenticação (2 testes)
- ✅ Login JWT com email/senha
- ✅ Rejeita requisições sem token

### PARTE 3: API Endpoints (6 testes)
- ✅ GET Cuidadores (sem cache)
- ✅ GET Cuidadores (com cache) - mais rápido
- ✅ Buscar Cuidadores por Cidade
- ✅ Criar novo Agendamento
- ✅ Obter Agendamento específico
- ✅ Validação - Rejeita data no passado

### PARTE 4: Health Checks (3 testes)
- ✅ `/api/health` (database + redis)
- ✅ `/api/live` (liveness probe)
- ✅ `/api/ready` (readiness probe)

### PARTE 5: Testes Unitários (1 teste)
- ✅ Executa suite de testes (xUnit)

### PARTE 6: Performance (1 teste - opcional)
- ✅ k6 load test (20 VUs)

## Saída Esperada

```
==================================================
🧪 PARTE 1: Setup Local
==================================================
✅ docker-compose
   → 3/3 containers rodando
✅ API Health
   → Database: healthy, Redis: healthy

==================================================
🧪 PARTE 2: Autenticação
==================================================
✅ Login com JWT
   → Token: eyJhbGciOiJIUzI1NiIs...
✅ Rejeita sem token
   → Status: 401

... [mais 13 testes] ...

==================================================
📊 RESULTADOS:
==================================================
  ✅ Passou: 15/15
  ❌ Falhou: 0/15

🎉 TUDO FUNCIONANDO PERFEITAMENTE!
```

## Se Algum Teste Falhar

### Erro: "docker-compose: o termo não é reconhecido"
```bash
# Windows: Instale Docker Desktop
# https://www.docker.com/products/docker-desktop/

# Depois verifique:
docker --version
docker-compose --version
```

### Erro: "401 Unauthorized"
```bash
# Verifique se o container da API está rodando:
docker-compose logs petconexao

# Reinicie:
docker-compose down
docker-compose up -d
```

### Erro: "Connection refused"
```bash
# A API pode não estar pronta. Aguarde 5 segundos:
Start-Sleep -Seconds 5
.\Scripts\test-all.ps1
```

### Erro: "Test run failed"
```bash
# Compile primeiro:
cd PetConexaoAPI
dotnet build

# Depois rode novamente:
dotnet test
```

## Performance Esperada

Se todos os testes passarem, você terá:

| Métrica | Esperado |
|---------|----------|
| GET (sem cache) | ~300ms |
| GET (com cache) | ~80ms (4x mais rápido) |
| POST criar | ~150ms |
| Health check | ~50ms |
| Login | ~200ms |
| Taxa erro | <0.1% |

## Logs

Os logs de testes ficam em:
```
PetConexaoAPI/bin/Debug/net8.0/logs/
```

Para ver em tempo real:
```bash
docker-compose logs -f petconexao
```

## Próximo Passo: Deploy em Produção

Se todos os 15 testes passarem ✅:

```bash
# 1. Build Docker image
docker build -t petconexao:v1.0.0 .

# 2. Deploy em Kubernetes
kubectl apply -f k8s/

# 3. Verificar pods
kubectl get pods -l app=petconexao

# 4. Ver logs
kubectl logs -f deployment/petconexao
```

Consulte `DEPLOYMENT-GUIDE.md` para instruções completas.

---

**Criado em:** 2025-01-14  
**Versão:** 1.0  
**Status:** ✅ Production Ready
