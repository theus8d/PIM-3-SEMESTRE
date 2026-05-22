# 📋 2. REQUISITOS DO SISTEMA

## 2.1 Requisitos Funcionais (RF)

### 2.1.1 Autenticação e Autorização

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-01 | Registro de Usuário | Permitir registro de novo usuário (Proprietário ou Cuidador) | 🔴 CRÍTICA |
| RF-02 | Login | Autenticar usuário com email e senha | 🔴 CRÍTICA |
| RF-03 | Logout | Permitir desconexão segura | 🟡 ALTA |
| RF-04 | Recuperação de Senha | Sistema de reset de senha via email | 🟡 ALTA |
| RF-05 | Validação de Email | Confirmar propriedade do email | 🟡 ALTA |
| RF-06 | Refresh Token | Renovar sessão automaticamente | 🟡 ALTA |
| RF-07 | Controle de Acesso | Diferentes permissões por tipo de usuário | 🔴 CRÍTICA |

### 2.1.2 Gerenciamento de Perfis

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-08 | Perfil Proprietário | Criar e editar perfil de proprietário | 🔴 CRÍTICA |
| RF-09 | Perfil Cuidador | Criar e editar perfil de cuidador com qualificações | 🔴 CRÍTICA |
| RF-10 | Foto de Perfil | Upload e validação de foto de perfil | 🟡 ALTA |
| RF-11 | Verificação de Identidade | Verificar documentos de cuidadores | 🟡 ALTA |
| RF-12 | Histórico de Trabalhos | Exibir histórico de serviços realizados | 🟡 ALTA |
| RF-13 | Certificações | Armazenar e exibir certificados profissionais | 🟢 MÉDIA |

### 2.1.3 Busca e Filtro de Cuidadores

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-14 | Busca por Cidade | Filtrar cuidadores por localização | 🔴 CRÍTICA |
| RF-15 | Busca por Serviço | Filtrar por tipo de serviço (hospedagem, creche, etc) | 🔴 CRÍTICA |
| RF-16 | Filtro por Preço | Buscar dentro de faixa de preço | 🟡 ALTA |
| RF-17 | Filtro por Avaliação | Ordenar por rating de estrelas | 🟡 ALTA |
| RF-18 | Filtro por Disponibilidade | Mostrar apenas cuidadores disponíveis | 🟡 ALTA |
| RF-19 | Busca Avançada | Combinação de múltiplos filtros | 🟢 MÉDIA |

### 2.1.4 Agendamento

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-20 | Criar Agendamento | Solicitar serviço de um cuidador | 🔴 CRÍTICA |
| RF-21 | Confirmar Agendamento | Cuidador aceita/recusa solicitação | 🔴 CRÍTICA |
| RF-22 | Visualizar Calendário | Ver disponibilidade do cuidador | 🔴 CRÍTICA |
| RF-23 | Cancelar Agendamento | Cancelar com notificação para ambas as partes | 🟡 ALTA |
| RF-24 | Modificar Agendamento | Alterar data/hora de agendamento existente | 🟡 ALTA |
| RF-25 | Histórico de Agendamentos | Visualizar agendamentos passados | 🟢 MÉDIA |
| RF-26 | Lembretes | Enviar lembretes antes do agendamento | 🟡 ALTA |

### 2.1.5 Avaliações e Comentários

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-27 | Avaliar Cuidador | Dar rating e comentário após serviço | 🔴 CRÍTICA |
| RF-28 | Visualizar Avaliações | Mostrar histórico de avaliações do cuidador | 🔴 CRÍTICA |
| RF-29 | Responder Avaliação | Cuidador pode responder comentários | 🟢 MÉDIA |
| RF-30 | Denunciar Avaliação | Reportar avaliação inapropriada | 🟢 MÉDIA |

### 2.1.6 Comunicação

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-31 | Chat Integrado | Comunicação entre proprietário e cuidador | 🟡 ALTA |
| RF-32 | Notificações | Alertas sobre novos agendamentos/mensagens | 🟡 ALTA |
| RF-33 | Histórico de Chat | Manter histórico de conversas | 🟢 MÉDIA |

### 2.1.7 Dashboard e Relatórios

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-34 | Dashboard Proprietário | Visão geral de agendamentos e gastos | 🟢 MÉDIA |
| RF-35 | Dashboard Cuidador | Visão geral de ganhos e avaliações | 🟢 MÉDIA |
| RF-36 | Dashboard Admin | Métricas gerais do sistema | 🟡 ALTA |
| RF-37 | Relatório de Ganhos | Cuidador visualiza ganhos e histórico | 🟢 MÉDIA |

### 2.1.8 Administração

| ID | Requisito | Descrição | Prioridade |
|----|-----------|-----------|-----------|
| RF-38 | Gerenciar Usuários | Criar, editar, desativar usuários (Admin) | 🟡 ALTA |
| RF-39 | Suspender Usuário | Bloquear usuário por violação de regras | 🟡 ALTA |
| RF-40 | Moderar Conteúdo | Revisar avaliações e conteúdo gerado | 🟢 MÉDIA |
| RF-41 | Gerar Relatórios | Criar relatórios de uso e receita | 🟢 MÉDIA |

---

## 2.2 Requisitos Não-Funcionais (RNF)

### 2.2.1 Performance

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-01 | Tempo de Resposta | Requisições HTTP devem responder em < 2 segundos | < 2s em 95% das requisições |
| RNF-02 | Tempo de Busca | Busca de cuidadores deve retornar em < 1 segundo | < 1s para 10.000 registros |
| RNF-03 | Carregamento de Página | Página deve carregar completamente em < 3 segundos | < 3s com conexão 4G |
| RNF-04 | Throughput | Sistema deve suportar 1.000 usuários simultâneos | 1.000 req/segundo |

### 2.2.2 Disponibilidade

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-05 | Uptime | Disponibilidade contínua do serviço | 99.5% uptime ao ano |
| RNF-06 | Recovery | Recuperação de falhas em < 1 hora | RTO < 1h, RPO < 15 min |
| RNF-07 | Backup | Backups automáticos diários com test de restore | 1x ao dia, test 1x/semana |

### 2.2.3 Segurança

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-08 | Autenticação | Usar JWT com expiração de 30 minutos | 30 min token + refresh |
| RNF-09 | Criptografia | Dados em trânsito com HTTPS/TLS 1.2+ | TLS 1.2 mínimo |
| RNF-10 | Senha | Armazenar com hash bcrypt com salt aleatório | bcrypt com salt >= 10 |
| RNF-11 | CSRF | Proteção contra ataques CSRF | Token CSRF por sessão |
| RNF-12 | SQL Injection | Usar parametrized queries | 0 vulnerabilidades SQL |
| RNF-13 | LGPD | Conformidade com Lei Geral de Proteção de Dados | 100% conformidade |
| RNF-14 | Auditoria | Log de todas as ações críticas | Log imutável com timestamp |
| RNF-15 | Permissões | Controle de acesso baseado em roles | RBAC implementado |

### 2.2.4 Usabilidade

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-16 | Interface | Interface intuitiva e responsiva | Teste com usuários >= 4.0/5.0 |
| RNF-17 | Mobile | Funcional em smartphones (iOS e Android) | Funciona em Chrome/Safari mobile |
| RNF-18 | Acessibilidade | WCAG 2.1 AA compliance | 100% das páginas testadas |
| RNF-19 | Linguagem | Interface em português brasileiro | PT-BR como padrão |

### 2.2.5 Manutenibilidade

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-20 | Código | Código limpo com documentação | Code review 100% |
| RNF-21 | Testes | Cobertura de testes >= 80% | SonarQube >= 80% |
| RNF-22 | Versionamento | Usar semantic versioning | v[MAJOR].[MINOR].[PATCH] |
| RNF-23 | Logs | Logging estruturado com Serilog | ELK Stack para análise |

### 2.2.6 Escalabilidade

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-24 | Banco de Dados | Suportar crescimento de dados | Sharding/particionamento >100GB |
| RNF-25 | Cache | Redis para melhorar performance | Cache com TTL configurável |
| RNF-26 | Horizontalização | Arquitetura pronta para escalar | Sem estado (stateless) |
| RNF-27 | CDN | Imagens servidas via CDN | CloudFlare/AWS CloudFront |

### 2.2.7 Compatibilidade

| ID | Requisito | Descrição | Critério |
|----|-----------|-----------|----------|
| RNF-28 | Browser | Suportar navegadores modernos | Chrome, Firefox, Safari, Edge |
| RNF-29 | .NET | Usar .NET 6.0 ou superior | .NET 6.0+ |
| RNF-30 | Banco de Dados | MySQL 8.0+ | MySQL 8.0.30+ |

---

## 2.3 Matriz de Rastreabilidade Requisitos × Funcionalidades

| Funcionalidade | RF Relacionados | Criticidade | Status |
|----------------|------------------|-------------|--------|
| Autenticação | RF-01 a RF-07 | CRÍTICA | ✅ Implementada |
| Perfis de Usuário | RF-08 a RF-13 | CRÍTICA | ✅ Implementada |
| Busca e Filtro | RF-14 a RF-19 | CRÍTICA | ✅ Implementada |
| Agendamento | RF-20 a RF-26 | CRÍTICA | ✅ Implementada |
| Avaliações | RF-27 a RF-30 | CRÍTICA | ✅ Implementada |
| Comunicação | RF-31 a RF-33 | ALTA | ✅ Implementada |
| Dashboards | RF-34 a RF-37 | MÉDIA | ✅ Implementada |
| Administração | RF-38 a RF-41 | ALTA | ✅ Implementada |

---

**Próxima seção**: [03-ARQUITETURA.md](03-ARQUITETURA.md)
