# 🐾 Guia Completo — Como Rodar o PetConexão

> Tudo que você precisa para rodar o projeto do zero: banco de dados, API e frontend.

---

## 📋 O que você vai precisar instalar

Antes de qualquer coisa, verifique se tem isso instalado:

| Ferramenta | Para que serve | Download |
|---|---|---|
| **.NET 8 SDK** | Rodar a API em C# | [dotnet.microsoft.com](https://dotnet.microsoft.com/download) |
| **MySQL 8** | Banco de dados | [mysql.com/downloads](https://dev.mysql.com/downloads/installer/) |
| **Redis** (opcional) | Cache da API | [redis.io](https://redis.io/download) ou via Docker |
| **Live Server** (VS Code) | Servir o HTML no browser | Extensão do VS Code |

> [!IMPORTANT]
> O Redis é **opcional para desenvolvimento**. Se não estiver rodando, a API exibe um aviso mas continua funcionando.

---

## 🗂️ Estrutura do Projeto

```
pim v2.2/
├── index.html          → Página principal (frontend)
├── dashboard.html      → Painel admin (frontend)
├── Css/                → Estilos CSS
├── JS/                 → Scripts JavaScript
├── src/                → Módulos JS adicionais
├── PetConexaoAPI/      → API em C# (.NET 8) ← BACKEND + BANCO
│   ├── Controllers/    → Endpoints da API
│   ├── Models/         → Tabelas do banco
│   ├── Data/           → Contexto do banco (EF Core)
│   ├── Migrations/     → Histórico de alterações no banco
│   └── .env.local      → Suas configurações locais
└── Scripts/
    └── setup-db.sql    → Script SQL para criar o banco
```

---

## 🚀 PASSO A PASSO COMPLETO

### ETAPA 1 — Instalar o .NET 8 SDK

1. Acesse: https://dotnet.microsoft.com/download/dotnet/8.0
2. Baixe o **SDK 8.x** (não o Runtime)
3. Instale normalmente (Next → Next → Finish)
4. Abra o **PowerShell** e confirme:

```powershell
dotnet --version
# Deve mostrar algo como: 8.0.xxx
```

---

### ETAPA 2 — Instalar e configurar o MySQL

1. Baixe o **MySQL Installer** em: https://dev.mysql.com/downloads/installer/
2. Escolha **Developer Default** durante a instalação
3. Defina uma senha para o usuário `root` (ex: `password123`)
4. Anote essa senha! Você vai precisar dela.

**Verificar se o MySQL está rodando:**
```powershell
# Abre o MySQL Workbench ou rode no terminal:
mysql -u root -p
# Digite sua senha — se entrar, está funcionando ✅
```

---

### ETAPA 3 — Criar o banco de dados

Com o MySQL aberto, rode o script de setup:

```powershell
# No PowerShell, dentro da pasta do projeto:
cd "c:\Users\gusta\Desktop\pim v2.2\pim v2.2\pim v2.2"
mysql -u root -p < Scripts/setup-db.sql
```

Você verá no final:
```
✅ Banco de dados configurado com sucesso!
TotalUsuarios: 1
TotalCuidadores: 6
```

**O que esse script cria:**
- Banco `petconexao`
- Tabelas: `usuarios`, `cuidadores`, `agendamentos`
- 1 usuário Admin já cadastrado
- 6 cuidadores de exemplo

> [!NOTE]
> O usuário **Admin** criado tem:
> - Email: `admin@petconexao.com.br`
> - Senha: `Admin@123456789!`

---

### ETAPA 4 — Configurar as variáveis de ambiente da API

Navegue até a pasta da API:
```powershell
cd "c:\Users\gusta\Desktop\pim v2.2\pim v2.2\pim v2.2\PetConexaoAPI"
```

O arquivo `.env.local` **já existe** com configurações básicas. Abra e confira:

```
JWT_SECRET_KEY=sua-chave-super-secreta-com-mais-de-32-caracteres-minimo-requerido-importante
DATABASE_URL=Server=localhost;Database=petconexao;User=root;Password=password123;
REDIS_URL=localhost:6379
```

> [!WARNING]
> Troque `Password=password123` pela senha que você definiu no MySQL!
> Exemplo: se sua senha é `minhaSenha@123`, fica:
> `DATABASE_URL=Server=localhost;Database=petconexao;User=root;Password=minhaSenha@123;`

**Configurar as variáveis no PowerShell** (necessário antes de rodar):
```powershell
$env:JWT_SECRET_KEY="sua-chave-super-secreta-com-mais-de-32-caracteres-minimo-requerido-importante"
$env:DATABASE_URL="Server=localhost;Database=petconexao;User=root;Password=SUA_SENHA_AQUI;"
$env:ASPNETCORE_ENVIRONMENT="Development"
```

> [!TIP]
> Você pode criar um arquivo `start-api.ps1` na pasta da API com essas 3 linhas + `dotnet run` para facilitar no futuro.

---

### ETAPA 5 — Rodar a API

```powershell
# Certifique-se de estar dentro de PetConexaoAPI/
cd "c:\Users\gusta\Desktop\pim v2.2\pim v2.2\pim v2.2\PetConexaoAPI"

# Restaurar pacotes (só precisa fazer na primeira vez)
dotnet restore

# Rodar a API
dotnet run
```

**O que você verá no terminal quando funcionar:**
```
✅ Variáveis de ambiente críticas validadas
✅ Migrations aplicadas com sucesso
✅ Redis conectado  (ou aviso de falha - normal se não tiver Redis)
🚀 Iniciando PetConexaoAPI em ambiente: Development
Now listening on: http://localhost:5000
```

> [!IMPORTANT]
> Deixe esse terminal **aberto e rodando**. A API precisa estar no ar para o frontend funcionar.

---

### ETAPA 6 — Abrir o frontend

**Opção A — Live Server (recomendado):**
1. Abra a pasta do projeto no VS Code
2. Clique com botão direito no `index.html`
3. Clique em **"Open with Live Server"**
4. O browser abre em `http://127.0.0.1:5500`

**Opção B — Abrir direto no browser:**
- Arraste o `index.html` para o browser (funciona mas pode ter limitações no CORS)

---

## ✅ Como saber se está usando o banco de dados real

### Teste 1 — Cadastrar um novo usuário

1. Abra `http://127.0.0.1:5500/index.html`
2. Clique em **"Cadastrar"**
3. Preencha os dados e clique em Registrar
4. **Se aparecer:** `✅ Cadastro realizado com sucesso!` → foi pro banco
5. **Se aparecer erro de conexão** → API não está rodando

### Teste 2 — Verificar no MySQL

Abra o MySQL e execute:
```sql
USE petconexao;
SELECT id, nome, email, role, criadoEm FROM usuarios;
```
Se aparecer o usuário que você cadastrou → **está salvando no banco real** ✅

### Teste 3 — Checar via Swagger (documentação da API)

Acesse: **http://localhost:5000/swagger**

Você verá todos os endpoints disponíveis. Teste o `/api/v1/usuarios/cadastro` diretamente por lá.

---

## 🔴 Possíveis Erros e Como Corrigir

### ❌ Erro: `JWT_SECRET_KEY não configurada`
**Causa:** Variável de ambiente não foi definida no PowerShell.
**Solução:**
```powershell
$env:JWT_SECRET_KEY="sua-chave-super-secreta-com-mais-de-32-caracteres-aqui"
dotnet run
```

---

### ❌ Erro: `Unable to connect to MySQL` / `Connection refused`
**Causa:** MySQL não está rodando.
**Solução:**
```powershell
# Verificar se o serviço está ativo
Get-Service -Name "MySQL*"

# Iniciar se necessário
Start-Service -Name "MySQL80"  # (ou MySQL81, MySQL57, dependendo da versão)
```

---

### ❌ Erro: `Access denied for user 'root'`
**Causa:** Senha errada na `DATABASE_URL`.
**Solução:** Corrija a senha no `.env.local` e na variável `$env:DATABASE_URL`.

---

### ❌ Erro: `database 'petconexao' does not exist`
**Causa:** O banco ainda não foi criado.
**Solução:** Rode o script SQL novamente:
```powershell
mysql -u root -p < Scripts/setup-db.sql
```

---

### ❌ Erro no frontend: `Failed to fetch` / `CORS`
**Causa:** A API não está rodando ou o frontend está sendo aberto por `file://` em vez de `http://`.
**Solução:**
1. Confirme que a API está rodando (`http://localhost:5000`)
2. Use o **Live Server** no VS Code (não abra o HTML direto como arquivo)

---

### ❌ Erro: `Redis connection failed`
**Causa:** Redis não está instalado/rodando.
**Impacto:** Apenas aviso — a API continua funcionando normalmente sem cache.
**Solução (se quiser resolver):**
```powershell
# Instale via winget:
winget install Redis.Redis
# Inicie:
redis-server
```

---

## 🔍 Como saber se o dado foi pro banco ou ficou local

| Situação | Onde está salvando |
|---|---|
| Cadastro retorna `✅ Cadastro realizado com sucesso!` | ✅ **Banco MySQL** |
| Login retorna um token JWT | ✅ **Banco MySQL** |
| Cadastro falha silenciosamente sem mensagem | ❌ Pode estar falhando |
| Cuidadores aparecem mesmo sem API rodando | ⚠️ São dados **demo locais** (no `JS/index.js`) |
| Terminal da API mostra logs de requisição | ✅ **API sendo chamada** |

> [!NOTE]
> Os **cuidadores exibidos no site** vêm do arquivo `JS/index.js` (dados demo locais), mesmo com a API rodando. Isso é proposital — o frontend usa dados fixos enquanto a API não tem um endpoint de cuidadores populado. Já os **cadastros e logins** de usuários vão sempre para o banco.

---

## 🏃 Resumo Rápido (toda vez que for rodar)

```powershell
# 1. Garantir que o MySQL está rodando (serviço)

# 2. Abrir terminal na pasta da API
cd "c:\Users\gusta\Desktop\pim v2.2\pim v2.2\pim v2.2\PetConexaoAPI"

# 3. Definir variáveis de ambiente
$env:JWT_SECRET_KEY="sua-chave-super-secreta-com-mais-de-32-caracteres-minimo-requerido-importante"
$env:DATABASE_URL="Server=localhost;Database=petconexao;User=root;Password=SUA_SENHA;"
$env:ASPNETCORE_ENVIRONMENT="Development"

# 4. Rodar a API
dotnet run

# 5. Em outro terminal/aba: abrir o frontend com Live Server no VS Code
```

---

## 🌐 URLs importantes

| URL | O que é |
|---|---|
| `http://localhost:5000` | API rodando |
| `http://localhost:5000/swagger` | Documentação interativa da API |
| `http://127.0.0.1:5500/index.html` | Frontend (via Live Server) |
| `http://127.0.0.1:5500/dashboard.html` | Dashboard Admin |
