# PetConexaoAPI - Backend em ASP.NET Core

## 📋 Visão Geral

PetConexaoAPI é um backend completo em **ASP.NET Core Web API** que permite:
- Cadastro e login de usuários
- Listagem de cuidadores de pets
- Agendamento de serviços
- Armazenamento de dados em MySQL

## 🛠️ Pré-Requisitos

- .NET SDK 8.0 ou superior
- MySQL Server 8.0 ou superior
- Visual Studio Code, Visual Studio ou outro editor

## 📦 Instalação e Configuração

### 1. Instalar Dependências

```bash
cd PetConexaoAPI
dotnet restore
```

### 2. Criar Banco de Dados

Abra o MySQL e execute o script SQL:

```bash
mysql -u root -p < Scripts/database.sql
```

Ou use uma ferramenta como MySQL Workbench para executar o arquivo `Scripts/database.sql`.

### 3. Verificar Connection String

No arquivo `appsettings.json`, verifique a connection string:

```json
"ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=petconexao;user=root;password=;"
}
```

Ajuste `user` e `password` conforme suas credenciais MySQL.

### 4. Compilar o Projeto

```bash
dotnet build
```

### 5. Executar a API

```bash
dotnet run
```

A API estará disponível em:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger: http://localhost:5000/swagger

## 🚀 Endpoints da API

### Usuários

#### POST /api/usuarios/cadastro
Cadastrar novo usuário.

**Request:**
```json
{
    "nome": "João Silva",
    "email": "joao@email.com",
    "senha": "senha123",
    "telefone": "(11) 98765-4321"
}
```

**Response (200):**
```json
{
    "mensagem": "Usuário cadastrado com sucesso"
}
```

#### POST /api/usuarios/login
Fazer login.

**Request:**
```json
{
    "email": "joao@email.com",
    "senha": "senha123"
}
```

**Response (200):**
```json
{
    "sucesso": true,
    "usuario": {
        "id": 1,
        "nome": "João Silva",
        "email": "joao@email.com"
    }
}
```

### Cuidadores

#### GET /api/cuidadores
Listar todos os cuidadores.

**Response (200):**
```json
[
    {
        "id": 1,
        "nome": "João Silva",
        "cidade": "São Paulo",
        "preco": 80.00,
        "descricao": "Cuidador experiente...",
        "avaliacao": 4.8
    }
]
```

#### GET /api/cuidadores/{id}
Buscar cuidador específico.

**Response (200):**
```json
{
    "id": 1,
    "nome": "João Silva",
    "cidade": "São Paulo",
    "preco": 80.00,
    "descricao": "Cuidador experiente...",
    "avaliacao": 4.8
}
```

### Agendamentos

#### POST /api/agendamentos
Criar novo agendamento.

**Request:**
```json
{
    "usuarioId": 1,
    "cuidadorId": 1,
    "data": "2024-01-20T14:30:00",
    "status": "pendente"
}
```

**Response (200):**
```json
{
    "mensagem": "Agendamento criado com sucesso"
}
```

#### GET /api/agendamentos/usuario/{usuarioId}
Listar agendamentos do usuário.

**Response (200):**
```json
[
    {
        "id": 1,
        "usuarioId": 1,
        "cuidadorId": 1,
        "data": "2024-01-20T14:30:00",
        "status": "pendente"
    }
]
```

#### DELETE /api/agendamentos/{id}
Cancelar agendamento.

**Response (200):**
```json
{
    "mensagem": "Agendamento cancelado com sucesso"
}
```

## 🧪 Testando a API

### Opção 1: Swagger
1. Inicie a API: `dotnet run`
2. Acesse: http://localhost:5000/swagger
3. Teste os endpoints diretamente na interface

### Opção 2: Postman
1. Importe a coleção (ou crie manualmente)
2. Configure as variáveis:
   - Base URL: `http://localhost:5000`
3. Teste cada endpoint

### Opção 3: Curl
```bash
# Cadastro
curl -X POST http://localhost:5000/api/usuarios/cadastro \
  -H "Content-Type: application/json" \
  -d '{"nome":"João","email":"joao@test.com","senha":"123","telefone":"12345"}'

# Login
curl -X POST http://localhost:5000/api/usuarios/login \
  -H "Content-Type: application/json" \
  -d '{"email":"joao@test.com","senha":"123"}'

# Listar Cuidadores
curl -X GET http://localhost:5000/api/cuidadores

# Criar Agendamento
curl -X POST http://localhost:5000/api/agendamentos \
  -H "Content-Type: application/json" \
  -d '{"usuarioId":1,"cuidadorId":1,"data":"2024-01-20T14:30:00","status":"pendente"}'
```

## 📱 Integração com Frontend

Veja o arquivo `integracaoJavaScript.js` para exemplos completos de como integrar com JavaScript puro usando Fetch API.

Exemplo básico:

```javascript
// Login
async function fazerLogin() {
    const response = await fetch('http://localhost:5000/api/usuarios/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
            email: 'joao@email.com',
            senha: 'senha123'
        })
    });
    const data = await response.json();
    console.log(data);
}

// Listar Cuidadores
async function listarCuidadores() {
    const response = await fetch('http://localhost:5000/api/cuidadores');
    const data = await response.json();
    console.log(data);
}
```

## 📁 Estrutura do Projeto

```
PetConexaoAPI/
├── Controllers/
│   ├── UsuariosController.cs
│   ├── CuidadoresController.cs
│   └── AgendamentosController.cs
├── Models/
│   ├── Usuario.cs
│   ├── Cuidador.cs
│   └── Agendamento.cs
├── Data/
│   └── Database.cs
├── Scripts/
│   └── database.sql
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
├── PetConexaoAPI.csproj
└── integracaoJavaScript.js
```

## 🔒 Segurança

- **Proteção contra SQL Injection**: Todos os endpoints usam parâmetros SQL (@parametro)
- **CORS habilitado**: A API aceita requisições do frontend
- **Validação de entrada**: Campos obrigatórios são validados

## 🐧 Troubleshooting

### Erro: "Unable to connect to database"
- Verifique se MySQL está rodando
- Verifique a connection string em `appsettings.json`
- Verifique credentials (user/password)

### Erro: "Table does not exist"
- Execute o script `Scripts/database.sql` novamente

### Erro: CORS não funciona
- Verifique se CORS está configurado em `Program.cs`
- Verifique a URL do frontend

## 📝 Exemplo Completo de Fluxo

1. **Cadastro**:
   ```javascript
   cadastrarUsuario(); // Cadastra novo usuário
   ```

2. **Login**:
   ```javascript
   fazerLogin(); // Faz login e salva usuário em localStorage
   ```

3. **Listar Cuidadores**:
   ```javascript
   listarCuidadores(); // Exibe lista de cuidadores
   ```

4. **Agendar**:
   ```javascript
   criarAgendamento(); // Cria agendamento
   ```

5. **Ver Agendamentos**:
   ```javascript
   listarMeusAgendamentos(); // Lista agendamentos do usuário
   ```

## 📞 Suporte e Dúvidas

Para qualquer dúvida ou problema:
1. Verifique o console do navegador (F12)
2. Verifique os logs da API
3. Consulte a documentação Swagger em http://localhost:5000/swagger

## 📄 Licença

Projeto acadêmico para fins educacionais.
