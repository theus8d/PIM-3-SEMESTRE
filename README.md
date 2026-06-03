# 🐾 PetConexão — Plataforma de Cuidadores de Pets

> Conectamos donos de pets a cuidadores profissionais de forma simples, segura e intuitiva.

---

## 🚀 Acesso Rápido (Demo Offline)

Abra `index.html` no navegador. **Nenhum servidor necessário** para testar o frontend.

### Credenciais Demo

| Tipo | E-mail | Senha | Destino |
|------|--------|-------|---------|
| **Admin** | `admin@petconexao.com` | `Admin@123` | `dashboard.html` |
| **Cuidador** | `cuidador@petconexao.com` | `Cuidador@123` | `cuidador.html` |
| **Dono de Pet** | `usuario@petconexao.com` | `Usuario@123` | `index.html` |

> Usuários reais no banco (com servidor rodando): `admin@petconexao.com.br`, `cuidador@example.com`, `usuario@example.com`

---

## 🌐 Páginas do Frontend

| Página | Descrição | Acesso |
|--------|-----------|--------|
| `index.html` | Home: busca de cuidadores, agendamento, cadastro, login | Público |
| `cuidador.html` | Portal do cuidador: agenda, solicitações, calendário | Apenas cuidadores |
| `dashboard.html` | Painel administrativo | Apenas admins |

### Funcionalidades principais

- **Busca de cuidadores** por cidade ou geolocalização
- **Agendamento guiado em 3 etapas**: dados do pet → datas disponíveis → revisão + confirmação
- **Portal do Cuidador**: aceitar/recusar/concluir agendamentos, calendário, estatísticas
- **Navbar inteligente**: botão "Meu Portal" / "Dashboard" aparece quando cuidador/admin retorna à home
- **Modo offline completo**: todo o fluxo funciona sem API via `localStorage`
- **Acessibilidade LIBRAS** via widget VLibras

---

## 🏗️ Estrutura do Projeto

```
pim v2.4/
├── index.html              ← Página principal (home)
├── cuidador.html           ← Portal do Cuidador
├── dashboard.html          ← Painel Admin
│
├── Css/
│   ├── index.css           ← Estilos da home (inclui modal agendamento 3 etapas)
│   ├── cuidador.css        ← Estilos do portal do cuidador
│   └── style.css           ← Estilos complementares
│
├── JS/
│   ├── index.js            ← Lógica principal (agendamento, login, busca, chat)
│   └── cuidador.js         ← Lógica do portal do cuidador
│
├── PetConexaoAPI/          ← Backend .NET 10
│   ├── Controllers/        ← Endpoints REST
│   ├── Models/             ← Entidades
│   ├── Services/           ← Lógica de negócio
│   ├── Data/               ← EF Core + MySQL
│   ├── Scripts/database.sql← Schema + dados de teste
│   └── README.md           ← Docs da API
│
└── DOCUMENTACAO/           ← Documentação completa do PIM III
```

---

## ⚙️ Rodando a API (Backend)

### Com Docker
```bash
docker-compose up -d
```

### Sem Docker
```bash
cd PetConexaoAPI
dotnet restore
dotnet ef database update
dotnet run
```

API disponível em: `http://localhost:5000`

> Ver: [DOCUMENTACAO/GUIA_RODAR_PROJETO.md](DOCUMENTACAO/GUIA_RODAR_PROJETO.md)

---

## 🔐 Segurança

- Senhas com **BCrypt**
- Autenticação **JWT**
- Rate limiting e bloqueio por tentativas
- CORS restrito em produção
- Variáveis sensíveis em `.env`

> Ver: [PetConexaoAPI/SECURITY-GUIDE.md](PetConexaoAPI/SECURITY-GUIDE.md)

---

## 🛠️ Stack Tecnológico

| Camada | Tecnologia |
|--------|-----------|
| **Frontend** | HTML5, CSS3 (Vanilla), JavaScript ES6+ |
| **UI Components** | Bootstrap 5, Font Awesome 6, AOS |
| **Backend** | C# / ASP.NET Core (.NET 10) |
| **ORM** | Entity Framework Core |
| **Banco** | MySQL 8 |
| **Autenticação** | JWT + BCrypt |
| **Cache** | Redis |
| **Container** | Docker & Docker Compose |

---

## 📋 APIs Disponíveis

```
POST /api/v1/usuarios/cadastro
POST /api/v1/usuarios/login
GET  /api/v1/cuidadores
GET  /api/v1/cuidadores/cidade/{cidade}
POST /api/v1/agendamentos
GET  /api/v1/agendamentos/usuario/{id}
PUT  /api/v1/agendamentos/{id}
```

---

## 📊 Status do Projeto

| Item | Status |
|------|--------|
| Frontend Home | ✅ Completo |
| Agendamento 3 etapas | ✅ Implementado |
| Portal do Cuidador | ✅ Implementado |
| Painel Admin | ✅ Implementado |
| Login demo offline | ✅ 3 perfis (Admin / Cuidador / Dono) |
| API Backend | ✅ Completa |
| Autenticação JWT | ✅ Segura |
| Docker | ✅ Ready |
| Documentação | ✅ Atualizada |

---

**PIM III — Projeto Integrado Multidisciplinar** | UNIP | 2026
