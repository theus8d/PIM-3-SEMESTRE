# 📚 ÍNDICE DE DOCUMENTAÇÃO

Bem-vindo ao projeto **PetConexão**! Este índice organiza toda a documentação de forma lógica e funcional.

---

## 🚀 COMEÇAR (5 minutos)

**👉 COMECE AQUI:** [00-COMECE-AQUI.md](00-COMECE-AQUI.md)
- Passo a passo para rodar o projeto
- Credenciais de teste
- URLs importantes
- Troubleshooting rápido

---

## 🔧 SETUP & CONFIGURAÇÃO

**[01-SETUP-AMBIENTE.md](01-SETUP-AMBIENTE.md)** - Configuração inicial
- Pré-requisitos (Node, .NET, MySQL, Docker)
- Instalação de dependências
- Variáveis de ambiente
- Problemas comuns e soluções

---

## 🏗️ ARQUITETURA & DESIGN

**[03-ARQUITETURA.md](03-ARQUITETURA.md)** - Estrutura do projeto
- Organização de pastas
- Fluxo de dados (Frontend → API → DB)
- Camadas de aplicação
- Modelos de dados (ERD)
- Tecnologias utilizadas

---

## 🔐 SEGURANÇA & AUTENTICAÇÃO

**[03-SEGURANCA.md](03-SEGURANCA.md)** - Implementações de segurança
- JWT Authentication (tokens 23h)
- Account Lockout (brute force protection)
- Role-Based Access Control (3 roles)
- Bcrypt Password Hashing
- OWASP Security Headers
- Rate Limiting
- Validação de entrada
- SQL Injection Prevention

---

## ✅ TESTES & QA

**[04-TESTES-QA.md](04-TESTES-QA.md)** - Suite completa de testes
- 15 testes documentados
- 7 testes de segurança
- 5 testes de funcionalidade
- 3 testes de dashboard
- Exemplos com cURL
- Relatório de status

---

## 📡 API DOCUMENTATION

**[05-API-ENDPOINTS.md](05-API-ENDPOINTS.md)** - Endpoints completos
- Autenticação (Login, Cadastro)
- Cuidadores (CRUD)
- Agendamentos (CRUD)
- Analytics (Dashboard)
- Health Check
- Códigos HTTP
- Exemplos com cURL
- Swagger/OpenAPI

---

## 📊 DADOS DE EXEMPLO

### Contas de Teste (Já pré-preenchidas)

| Função | Email | Senha | Role |
|--------|-------|-------|------|
| **Admin** | admin@petconexao.com.br | Admin@123456789! | Admin |
| **Cuidador** | cuidador@example.com | Cuidador@123456 | Cuidador |
| **Usuário** | usuario@example.com | Senha@123456 | User |

### Cuidadores de Teste
- João Silva - São Paulo - R$ 80/h - ⭐ 4.8
- Maria Santos - Campinas - R$ 65/h - ⭐ 4.5
- Carlos Oliveira - São Paulo - R$ 90/h - ⭐ 5.0

---

## 🌍 URLs IMPORTANTES

### Frontend
- **Home Page:** http://127.0.0.1:5501
- **Dashboard Admin:** http://127.0.0.1:5501/dashboard.html

### Backend
- **API Base:** http://localhost:5000/api/v1
- **Health Check:** http://localhost:5000/api/health
- **Swagger Docs:** http://localhost:5000/swagger

### Banco de Dados
- **MySQL:** localhost:3306
- **Database:** petconexao
- **User:** root
# 📚 ÍNDICE DE DOCUMENTAÇÃO

Bem-vindo ao projeto **PetConexão**! Este índice organiza toda a documentação de forma lógica e funcional.

---

## 🚀 COMEÇAR (5 minutos)

**👉 COMECE AQUI:** [00-COMECE-AQUI.md](00-COMECE-AQUI.md)
- Passo a passo para rodar o projeto
- Credenciais de teste
- URLs importantes
- Troubleshooting rápido

---

## 🔧 SETUP & CONFIGURAÇÃO

**[01-SETUP-AMBIENTE.md](01-SETUP-AMBIENTE.md)** - Configuração inicial
- Pré-requisitos (Node, .NET, MySQL, Docker)
- Instalação de dependências
- Variáveis de ambiente
- Problemas comuns e soluções

---

## 🏗️ ARQUITETURA & DESIGN

**[03-ARQUITETURA.md](03-ARQUITETURA.md)** - Estrutura do projeto
- Organização de pastas
- Fluxo de dados (Frontend → API → DB)
- Camadas de aplicação
- Modelos de dados (ERD)
- Tecnologias utilizadas

---

## 🔐 SEGURANÇA & AUTENTICAÇÃO

**[03-SEGURANCA.md](03-SEGURANCA.md)** - Implementações de segurança
- JWT Authentication (tokens 23h)
- Account Lockout (brute force protection)
- Role-Based Access Control (3 roles)
- Bcrypt Password Hashing
- OWASP Security Headers
- Rate Limiting
- Validação de entrada
- SQL Injection Prevention

---

## ✅ TESTES & QA

**[04-TESTES-QA.md](04-TESTES-QA.md)** - Suite completa de testes
- 15 testes documentados
- 7 testes de segurança
- 5 testes de funcionalidade
- 3 testes de dashboard
- Exemplos com cURL
- Relatório de status

---

## 📡 API DOCUMENTATION

**[05-API-ENDPOINTS.md](05-API-ENDPOINTS.md)** - Endpoints completos
- Autenticação (Login, Cadastro)
- Cuidadores (CRUD)
- Agendamentos (CRUD)
- Analytics (Dashboard)
- Health Check
- Códigos HTTP
- Exemplos com cURL
- Swagger/OpenAPI

---

## 📊 DADOS DE EXEMPLO

### Contas de Teste (Já pré-preenchidas)

| Função | Email | Senha | Role |
|--------|-------|-------|------|
| **Admin** | admin@petconexao.com.br | Admin@123456789! | Admin |
| **Cuidador** | cuidador@example.com | Cuidador@123456 | Cuidador |
| **Usuário** | usuario@example.com | Senha@123456 | User |

### Cuidadores de Teste
- João Silva - São Paulo - R$ 80/h - ⭐ 4.8
- Maria Santos - Campinas - R$ 65/h - ⭐ 4.5
- Carlos Oliveira - São Paulo - R$ 90/h - ⭐ 5.0

---

## 🌍 URLs IMPORTANTES

### Frontend
- **Home Page:** http://127.0.0.1:5501
- **Dashboard Admin:** http://127.0.0.1:5501/dashboard.html

### Backend
- **API Base:** http://localhost:5000/api/v1
- **Health Check:** http://localhost:5000/api/health
- **Swagger Docs:** http://localhost:5000/swagger

### Banco de Dados
- **MySQL:** localhost:3306
- **Database:** petconexao
- **User:** root

---

## 📁 ESTRUTURA FÍSICA

```
pim v2/
├── DOCUMENTACAO/                    ← Você está aqui!
│   ├── INDEX.md                     ← Este arquivo
│   ├── DOCUMENTO_PIM_III_OFICIAL.md ← Relatório Oficial PIM III
│   ├── 00-COMECE-AQUI.md           ← COMECE AQUI!
│   ├── 01-SETUP-AMBIENTE.md        ← Configuração
│   ├── 03-ARQUITETURA.md           ← Design
│   ├── 03-SEGURANCA.md             ← Segurança
│   ├── 04-TESTES-QA.md             ← Testes
│   └── 05-API-ENDPOINTS.md         ← Endpoints
├── PetConexaoAPI/                   ← Backend (.NET)
├── PetConexaoAPI.Tests/             ← Testes unitários
├── Scripts/                         ← SQL, deploy, automação
├── k8s/                            ← Kubernetes
├── Css/                            ← Estilos
├── JS/                             ← JavaScript
├── index.html                       ← Frontend home
├── dashboard.html                   ← Admin dashboard
├── docker-compose.yml               ← Docker setup
└── README.md                        ← Overview do projeto
```

---

## 🎯 ROTEIROS POR PERFIL

### 👨‍💻 Desenvolvedor (Quer entender o código)
1. **01-SETUP-AMBIENTE.md** - Setup inicial
2. **03-ARQUITETURA.md** - Entender estrutura
3. **03-SEGURANCA.md** - Implementações importantes
4. **05-API-ENDPOINTS.md** - Endpoints disponíveis
5. Explore o código em `PetConexaoAPI/`

### 🧪 QA Engineer (Quer testar)
1. **00-COMECE-AQUI.md** - Rodar o projeto
2. **04-TESTES-QA.md** - Suite de testes
3. **05-API-ENDPOINTS.md** - Validar endpoints
4. Executar testes manuais ou automatizados

### 🔐 DevSecOps (Quer entender segurança)
1. **03-SEGURANCA.md** - Implementações de segurança
2. **04-TESTES-QA.md** - Testes de segurança
3. Audit de headers: `curl -I http://localhost:5000`
4. Review de código em `Middleware/`, `Services/`

### 🚀 DevOps (Quer fazer deploy)
1. **03-ARQUITETURA.md** - Entender stack
2. Explicar `docker-compose.yml`
3. Explorar `Scripts/` para automação
4. Configurar variáveis de ambiente (JWT_SECRET_KEY, DATABASE_URL)

### 📚 Product Manager (Quer entender features)
1. **00-COMECE-AQUI.md** - Overview
2. **03-ARQUITETURA.md** - Capacidades
3. **05-API-ENDPOINTS.md** - Features disponíveis
4. Testar frontend em `http://127.0.0.1:5501`

---

## ❓ PERGUNTAS FREQUENTES

### Como iniciar rápido?
→ Abra **00-COMECE-AQUI.md** e siga 4 passos simples.

### Qual é a senha admin?
→ Email: `admin@petconexao.com.br` / Senha: `Admin@123456789!`

### Como acessar o dashboard?
→ Após login, acesse: `http://127.0.0.1:5501/dashboard.html`

### Como rodar testes?
→ Ver **04-TESTES-QA.md** para suite completa.

### Como fazer deploy?
→ Ver `docker-compose.yml` ou `k8s/` para Kubernetes.

### Preciso instalar algo?
→ Ver **01-SETUP-AMBIENTE.md** para pré-requisitos.

---

## ✅ Checklist de Onboarding

- [ ] Li 00-COMECE-AQUI.md
- [ ] Setup do ambiente concluído (01)
- [ ] Backend rodando em localhost:5000
- [ ] Frontend rodando em 127.0.0.1:5501
- [ ] Consegui fazer login com admin
- [ ] Dashboard carrega dados
- [ ] Li 03-ARQUITETURA.md para entender design
- [ ] Revisei 03-SEGURANCA.md
- [ ] Rodei testes de 04-TESTES-QA.md
- [ ] Consultei 05-API-ENDPOINTS.md para endpoints

---

## 🆘 Precisa de ajuda?

### Erro ao iniciar backend?
→ **01-SETUP-AMBIENTE.md** → Seção "Troubleshooting"

### Login não funciona?
→ **00-COMECE-AQUI.md** → Seção "Troubleshooting"

### Dúvida sobre endpoint?
→ **05-API-ENDPOINTS.md** → Busque por nome do endpoint

### Quer entender segurança?
→ **03-SEGURANCA.md** → Seção específica

### Quer rodar testes?
→ **04-TESTES-QA.md** → Instruções completas

---

## 📞 Suporte

| Problema | Arquivo | Seção |
|----------|---------|-------|
| Setup | 01-SETUP-AMBIENTE.md | Troubleshooting |
| Login | 00-COMECE-AQUI.md | Troubleshooting |
| Arquitetura | 03-ARQUITETURA.md | Fluxo de Dados |
| Segurança | 03-SEGURANCA.md | Verificações |
| Testes | 04-TESTES-QA.md | Executar Testes |
| API | 05-API-ENDPOINTS.md | Exemplos cURL |

---

## 🎓 Resumo da Stack

```
Frontend:    HTML5 + CSS3 + JavaScript + Bootstrap 5 + Chart.js
Backend:     .NET 10 + Entity Framework Core + JWT + Bcrypt
Database:    MySQL 8.0
Deployment:  Docker + Docker Compose + Kubernetes (opcional)
Security:    OWASP Headers + Rate Limiting + Account Lockout
Tests:       15 testes de segurança, funcionalidade e dashboard
```

---

**Pronto para começar? Abra [00-COMECE-AQUI.md](00-COMECE-AQUI.md)! 🚀**

## Etapas PIM III — Documentação Específica

| Arquivo | Etapa | Conteúdo |
|---|---|---|
| [DOCUMENTO_PIM_III_OFICIAL.md](DOCUMENTO_PIM_III_OFICIAL.md) | **Completo** | **Relatório Técnico e Acadêmico Oficial do PIM III (Etapas 1 a 9)** |
| [06-UX-UI-DESIGN.md](06-UX-UI-DESIGN.md) | Etapa 6 | Personas, fluxos de navegação, wireframes e análise de usabilidade |
| [07-ML-ANALISE-DADOS.md](07-ML-ANALISE-DADOS.md) | Etapa 7 | Tipos de dados, técnicas de ML, relatórios e interpretação dos resultados |
| [08-COMUNICACAO-LIDERANCA-LIBRAS.md](08-COMUNICACAO-LIDERANCA-LIBRAS.md) | Etapa 8 | Estratégias de comunicação, liderança, negociação e acessibilidade LIBRAS |
| [09-INTEGRACAO-AVALIACAO-FINAL.md](09-INTEGRACAO-AVALIACAO-FINAL.md) | Etapa 9 | Integração do sistema, avaliação de resultados, limitações e melhorias futuras |