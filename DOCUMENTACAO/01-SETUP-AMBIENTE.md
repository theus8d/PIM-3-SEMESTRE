# 🔧 SETUP DO AMBIENTE

## ✅ Pré-requisitos

Certifique-se de ter instalado:

### Windows
- **[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)** - Verificar: `dotnet --version`
- **[MySQL Server](https://dev.mysql.com/downloads/mysql/)** - Porta **3306**
- **[Git](https://git-scm.com/)** - Controle de versão
- **[VS Code](https://code.visualstudio.com/)** - Editor (recomendado)

### VS Code Extensions (Recomendadas)
```
- C# (ms-dotnettools.csharp)
- SQL Tools (mtxr.sqltools)
- REST Client (humao.rest-client)
- Live Server (ritwickdey.liveserver)
```

---

## 🗄️ Configurar Banco de Dados

### 1. Criar Banco MySQL
```sql
CREATE DATABASE IF NOT EXISTS petconexao;
USE petconexao;
```

### 2. Configurar Conexão
Edite `PetConexaoAPI/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=petconexao;user=root;password=sua_senha;"
  }
}
```

### 3. Rodar Migrations
```bash
cd PetConexaoAPI
dotnet ef database update
```

---

## 🌍 Variáveis de Ambiente (Importante!)

### Windows - Criar variáveis globais:

```powershell
# 1. JWT Secret (mínimo 32 caracteres)
[Environment]::SetEnvironmentVariable("JWT_SECRET_KEY", "sua-chave-secreta-super-longa-minimo-32-caracteres", "User")

# 2. Database URL
[Environment]::SetEnvironmentVariable("DATABASE_URL", "server=localhost;database=petconexao;user=root;password=sua_senha;", "User")

# 3. Redis (opcional)
[Environment]::SetEnvironmentVariable("REDIS_URL", "localhost:6379", "User")
```

### Verificar se foi setado:
```powershell
$env:JWT_SECRET_KEY
```

---

## 🚀 Iniciar o Projeto

### Terminal 1: Backend
```bash
cd "c:\Users\szr\Desktop\pim v2\PetConexaoAPI"
dotnet run
```
✅ Aguarde: `Application started. Press Ctrl+C to shut down.`

### Terminal 2: Frontend
1. Abra `c:\Users\szr\Desktop\pim v2` em VS Code
2. Abra `index.html`
3. Clique com botão direito → **"Open with Live Server"**
4. Abrirá em `http://127.0.0.1:5501`

---

## 🐳 Alternativa: Rodar com Docker

### 1. Instalar Docker
[Download Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 2. Rodar Container
```bash
cd "c:\Users\szr\Desktop\pim v2"
docker-compose up -d
```

### 3. Verificar Status
```bash
docker-compose ps
```

---

## ✨ Verificar se tudo está funcionando

### 1. Backend respondendo?
```bash
curl http://localhost:5000/api/health
```
Deve retornar: `{"status":"healthy"}`

### 2. Banco de dados?
```bash
dotnet ef dbcontext info
```

### 3. Frontend carregando?
Abra no navegador: `http://127.0.0.1:5501`

---

## 🆘 Problemas Comuns

### Porta 5000 já em uso
```powershell
# Ver processo usando porta 5000
netstat -ano | findstr :5000

# Matar processo (substitua PID)
taskkill /PID 12345 /F
```

### Conexão MySQL falha
```bash
# Verificar serviço MySQL
services.msc

# Iniciar MySQL
net start MySQL80
```

### Build falha no .NET
```bash
# Limpar cache
dotnet clean
dotnet nuget locals all --clear

# Rebuild
dotnet build
```

---

**Pronto! Ambiente configurado! Vá para o arquivo `00-COMECE-AQUI.md`** 🚀
