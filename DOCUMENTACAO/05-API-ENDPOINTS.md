# 📡 API ENDPOINTS - DOCUMENTAÇÃO COMPLETA

## 🔗 Base URL
```
http://localhost:5000/api/v1
```

---

## 👤 AUTENTICAÇÃO

### Login
```
POST /usuarios/login
```

**Request:**
```json
{
  "email": "admin@petconexao.com.br",
  "senha": "Admin@123456789!"
}
```

**Response (200 OK):**
```json
{
  "mensagem": "Login realizado com sucesso!",
  "usuario": {
    "id": 1,
    "nome": "Admin PetConexão",
    "email": "admin@petconexao.com.br",
    "telefone": "+55 11 98765-4321",
    "criadoEm": "2026-03-21T10:00:00Z"
  },
  "accessToken": "eyJ0eXAiOiJKV1QiLCJhbGc...",
  "refreshToken": "eyJ0eXAiOiJKV1QiLCJhbGc..."
}
```

**Erros:**
- 400: Email/Senha inválidos
- 403: Conta bloqueada (5 tentativas falhas)

---

### Cadastro (Novo Usuário)
```
POST /usuarios/cadastro
```

**Request:**
```json
{
  "nome": "João Silva",
  "email": "joao@example.com",
  "telefone": "+5511987654321",
  "senha": "SenhaSegura@123"
}
```

**Response (201 Created):**
```json
{
  "id": 5,
  "nome": "João Silva",
  "email": "joao@example.com",
  "telefone": "+5511987654321",
  "role": "User",
  "criadoEm": "2026-03-29T14:30:00Z"
}
```

**Validações:**
- Email deve ser único
- Senha mínimo 8 caracteres (1 maiúscula, 1 minúscula, 1 número, 1 caractere especial)
- Telefone opcional

---

### Obter Usuário
```
GET /usuarios/{id}
```

**Headers (Obrigatório):**
```
Authorization: Bearer [JWT_TOKEN]
```

**Response (200 OK):**
```json
{
  "id": 1,
  "nome": "Admin PetConexão",
  "email": "admin@petconexao.com.br",
  "telefone": "+55 11 98765-4321",
  "criadoEm": "2026-03-21T10:00:00Z"
}
```

**Erros:**
- 401: Token inválido/expirado
- 404: Usuário não encontrado

---

## 🐕 CUIDADORES

### Listar Todos
```
GET /cuidadores
```

**Query Params (Opcionais):**
```
?cidade=São Paulo
?minAvaliacao=4.5
?maxPreco=100
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "nome": "João Silva",
    "cidade": "São Paulo",
    "preco": 80.00,
    "descricao": "Cuidador experiente com 5 anos...",
    "avaliacao": 4.8
  },
  {
    "id": 2,
    "nome": "Maria Santos",
    "cidade": "Campinas",
    "preco": 65.00,
    "descricao": "Amo cuidar de pets...",
    "avaliacao": 4.5
  }
]
```

---

### Obter Cuidador Específico
```
GET /cuidadores/{id}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "nome": "João Silva",
  "cidade": "São Paulo",
  "preco": 80.00,
  "descricao": "Cuidador experiente com 5 anos...",
  "avaliacao": 4.8,
  "horarioDisponivel": "08:00-18:00",
  "criadoEm": "2026-01-15T10:00:00Z"
}
```

---

### Buscar por Cidade
```
GET /cuidadores?cidade=São Paulo
```

**Response (200 OK):**
```json
[
  { "id": 1, "nome": "João Silva", "cidade": "São Paulo", ... },
  { "id": 3, "nome": "Carlos Oliveira", "cidade": "São Paulo", ... }
]
```

---

## 📅 AGENDAMENTOS

### Criar Agendamento
```
POST /agendamentos
```

**Headers (Obrigatório):**
```
Authorization: Bearer [USER_TOKEN]
Content-Type: application/json
```

**Request:**
```json
{
  "cuidadorId": 1,
  "data": "2026-04-15T10:00:00Z",
  "tipoServico": "passeio",
  "descricao": "Passeio de 1 hora",
  "observacoes": "Pet tem alergia a milho"
}
```

**Response (201 Created):**
```json
{
  "id": 42,
  "usuarioId": 5,
  "cuidadorId": 1,
  "data": "2026-04-15T10:00:00Z",
  "status": "pendente",
  "preco": 80.00,
  "criadoEm": "2026-03-29T14:30:00Z"
}
```

**Validações:**
- Cuidador deve existir
- Data deve ser futura
- Usuário autenticado

---

### Listar Meus Agendamentos
```
GET /agendamentos
```

**Headers (Obrigatório):**
```
Authorization: Bearer [USER_TOKEN]
```

**Query Params:**
```
?status=pendente
?status=aceito
?status=concluido
```

**Response (200 OK):**
```json
[
  {
    "id": 42,
    "cuidadorNome": "João Silva",
    "data": "2026-04-15T10:00:00Z",
    "status": "pendente",
    "preco": 80.00
  }
]
```

---

### Atualizar Status Agendamento (Cuidador)
```
PUT /agendamentos/{id}/status
```

**Headers (Obrigatório):**
```
Authorization: Bearer [CUIDADOR_TOKEN]
```

**Request:**
```json
{
  "status": "aceito"
}
```

**Valores válidos para status:**
- `pendente` → Aguardando resposta do cuidador
- `aceito` → Cuidador aceitou
- `concluido` → Serviço finalizado
- `cancelado` → Cancelado

**Response (200 OK):**
```json
{
  "id": 42,
  "status": "aceito",
  "atualizadoEm": "2026-03-29T15:00:00Z"
}
```

---

## 📊 ANALYTICS (Admin Only)

### Dashboard Data
```
GET /analytics/dashboard
```

**Headers (Obrigatório - Admin):**
```
Authorization: Bearer [ADMIN_TOKEN]
```

**Response (200 OK):**
```json
{
  "totalUsuarios": 156,
  "totalCuidadores": 45,
  "totalAgendamentos": 892,
  "taxaSatisfacaoMedia": 4.7,
  "agendamentosUltimoMes": [
    { "data": "2026-03-01", "quantidade": 28 },
    { "data": "2026-03-02", "quantidade": 32 },
    ...
  ],
  "topCuidadores": [
    { "nome": "João Silva", "avaliacao": 4.9, "agendamentos": 145 },
    ...
  ],
  "distribuicaoSatisfacao": {
    "5": 450,
    "4": 280,
    "3": 120,
    "2": 30,
    "1": 12
  }
}
```

---

### User Analytics
```
GET /analytics/usuario/{usuarioId}
```

**Headers (Obrigatório):**
```
Authorization: Bearer [TOKEN]
```

**Response (200 OK):**
```json
{
  "totalAgendamentos": 25,
  "totalGasto": 1850.00,
  "cuidadorMaisUsado": "João Silva",
  "avaliacaoMedia": 4.6,
  "ultimosAgendamentos": [...]
}
```

---

## 🏥 HEALTH CHECK

### Verificar Status API
```
GET /health
```

**Response (200 OK):**
```json
{
  "status": "healthy",
  "timestamp": "2026-03-29T15:00:00Z",
  "version": "1.0.0"
}
```

---

## 📚 LIBRAS (Acessibilidade)

### Obter Vídeos Libras
```
GET /libras/videos
```

**Query Params:**
```
?categoria=tutorial
?idioma=libras-pt
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "titulo": "Como fazer um agendamento",
    "descricao": "Tutorial em Libras sobre agendamentos",
    "url": "https://videos.petconexao.com.br/agendamento.mp4",
    "duracao": 300,
    "categoria": "tutorial"
  }
]
```

---

## 🔐 Códigos HTTP (Padrão)

| Código | Significado | Causa |
|--------|-------------|-------|
| 200 | OK | Requisição bem-sucedida |
| 201 | Created | Recurso criado |
| 400 | Bad Request | Dados inválidos |
| 401 | Unauthorized | Sem autenticação |
| 403 | Forbidden | Sem permissão/Bloqueado |
| 404 | Not Found | Recurso não existe |
| 409 | Conflict | Email já existe |
| 429 | Too Many Requests | Rate limit excedido |
| 500 | Server Error | Erro no servidor |

---

## 🧪 Exemplos com cURL

### Login
```bash
curl -X POST http://localhost:5000/api/v1/usuarios/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@petconexao.com.br",
    "senha": "Admin@123456789!"
  }'
```

### Listar Cuidadores
```bash
curl http://localhost:5000/api/v1/cuidadores
```

### Criar Agendamento (com token)
```bash
curl -X POST http://localhost:5000/api/v1/agendamentos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer eyJ0eXAi..." \
  -d '{
    "cuidadorId": 1,
    "data": "2026-04-15T10:00:00Z",
    "tipoServico": "passeio"
  }'
```

### Dashboard (Admin)
```bash
curl http://localhost:5000/api/v1/analytics/dashboard \
  -H "Authorization: Bearer eyJ0eXAi..."
```

---

## 📖 Swagger / OpenAPI

Acesse a documentação interativa em:
```
http://localhost:5000/swagger
```

Lá você pode:
- ✅ Ver todos os endpoints
- ✅ Testar requests diretamente
- ✅ Ver exemplos de respostas
- ✅ Copiar código em diferentes linguagens

---

**Dúvidas? Cada endpoint foi testado e documentado! 🎉**
