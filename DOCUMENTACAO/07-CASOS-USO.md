# 🎭 7. CASOS DE USO

## 7.1 Atores do Sistema

| Ator | Descrição | Objetivos Principais |
|------|-----------|----------------------|
| **Proprietário de Pet** | Usuário buscando cuidador | Encontrar cuidador confiável, agendar serviço |
| **Cuidador** | Prestador de serviço | Oferecer serviços, receber agendamentos, ganhar renda |
| **Administrador** | Gerenciador do sistema | Moderar conteúdo, gerar relatórios, manter qualidade |
| **Sistema (Automático)** | Processos automáticos | Enviar notificações, invalidar cache, limpar dados |

---

## 7.2 Casos de Uso Principais

### UC-01: Registrar como Novo Usuário

**Atores**: Proprietário / Cuidador
**Pré-condição**: Usuário acessa página de registro
**Fluxo Principal**:
1. Usuário preenche formulário (nome, email, senha)
2. Seleciona tipo (Proprietário ou Cuidador)
3. Sistema valida dados
4. Sistema cria usuário com email not verified
5. Envia email de confirmação com código
6. Usuário confirma email
7. Conta ativada

**Pós-condição**: Usuário pode fazer login

---

### UC-02: Efetuar Login

**Atores**: Proprietário / Cuidador
**Pré-condição**: Usuário tem conta ativa
**Fluxo Principal**:
1. Usuário insere email e senha
2. Sistema valida credenciais
3. Se falhas > 5: exigir reCAPTCHA
4. Sistema gera JWT token + refresh token
5. Frontend armazena tokens
6. Redireciona para dashboard

**Fluxo Alternativo (Esqueceu Senha)**:
1. Clica "Esqueci senha"
2. Insere email
3. Sistema envia link de reset
4. Usuário clica link e define nova senha
5. Retorna ao login

**Pós-condição**: Usuário autenticado

---

### UC-03: Buscar Cuidador

**Atores**: Proprietário
**Pré-condição**: Proprietário logado
**Fluxo Principal**:
1. Acessa seção "Buscar Cuidadores"
2. Seleciona filtros (cidade, serviço, preço, avaliação)
3. Sistema consulta BD (com cache Redis)
4. Exibe lista de cuidadores com:
   - Foto, nome, descrição
   - Avaliação média, número de avaliações
   - Preço e disponibilidade
5. Proprietário pode visualizar mais detalhes

**Fluxo Alternativo (Busca por Localização)**:
1. Sistema usa Google Maps API
2. Exibe cuidadores em mapa
3. Permite filtro por raio de distância

**Pós-condição**: Lista de cuidadores exibida

---

### UC-04: Visualizar Perfil de Cuidador

**Atores**: Proprietário
**Pré-condição**: Proprietário selecionou cuidador
**Fluxo Principal**:
1. Sistema exibe:
   - Foto verificada
   - Descrição completa
   - Especialidades e certificações
   - Histórico de trabalhos (últimas 10)
   - Todas as avaliações com comentários
   - Calendário de disponibilidade
   - Localização no mapa
2. Proprietário pode contatar via chat
3. Proprietário pode solicitar agendamento

**Pós-condição**: Proprietário pode agendar ou enviar mensagem

---

### UC-05: Criar Agendamento

**Atores**: Proprietário
**Pré-condição**: Proprietário selecionou cuidador
**Fluxo Principal**:
1. Proprietário clica "Solicitar Serviço"
2. Modal abre com formulário:
   - Data início
   - Data fim
   - Tipo de serviço
   - Descrição (pet, instruções especiais)
   - Valor aceito (calculado automaticamente)
3. Sistema valida:
   - Data > hoje + 24h
   - Cuidador disponível
   - Sem sobreposição
4. Sistema envia para cuidador
5. Proprietário recebe confirmação
6. Cuidador recebe notificação

**Fluxo Alternativo (Cuidador Recusa)**:
1. Cuidador recusa com motivo
2. Agendamento vai para "Cancelado"
3. Proprietário notificado
4. Sistema sugere outros cuidadores

**Pós-condição**: Agendamento em status "Pendente"

---

### UC-06: Confirmar / Recusar Agendamento

**Atores**: Cuidador
**Pré-condição**: Cuidador recebeu solicitação de agendamento
**Fluxo Principal**:
1. Cuidador visualiza agendamento
2. Verifica detalhes
3. Clica "Confirmar" ou "Recusar"
4. Se confirmar: status = "Confirmado", notifica proprietário
5. Se recusar: pede motivo, notifica proprietário

**Pós-condição**: Agendamento confirmado ou cancelado

---

### UC-07: Comunicação via Chat

**Atores**: Proprietário, Cuidador
**Pré-condição**: Agendamento confirmado
**Fluxo Principal**:
1. Usuário clica em "Chat"
2. Abre conversa com outra parte
3. Envia mensagem
4. Sistema criptografa e armazena
5. Outra parte recebe notificação
6. Pode responder imediatamente

**Pós-condição**: Mensagem entregue

---

### UC-08: Avaliar Cuidador

**Atores**: Proprietário
**Pré-condição**: Agendamento completado
**Fluxo Principal**:
1. Sistema solicita avaliação 24h após conclusão
2. Proprietário clica em "Avaliar"
3. Preenche:
   - Rating (1-5 estrelas)
   - Comentário (opcional)
4. Sistema salva avaliação
5. Calcula nova média de rating do cuidador
6. Invalida cache de cuidador
7. Cuidador recebe notificação

**Fluxo Alternativo (Responder Avaliação)**:
1. Cuidador visualiza avaliação
2. Clica "Responder"
3. Escreve resposta
4. Sistema salva e notifica proprietário

**Pós-condição**: Avaliação registrada, rating atualizado

---

### UC-09: Gerenciar Disponibilidade (Cuidador)

**Atores**: Cuidador
**Pré-condição**: Cuidador logado
**Fluxo Principal**:
1. Acessa "Meu Calendário"
2. Visualiza calendário mensal
3. Marca dias disponíveis / indisponíveis
4. Define horários (ex: 09:00-18:00)
5. Pode bloquear períodos (férias, etc)
6. Sistema salva e invalida cache

**Pós-condição**: Calendário atualizado, proprietários veem nova disponibilidade

---

### UC-10: Dashboard Proprietário

**Atores**: Proprietário
**Pré-condição**: Proprietário logado
**Fluxo Principal**:
1. Visualiza:
   - Agendamentos próximos
   - Histórico de gastos
   - Cuidadores favoritos
   - Estatísticas (agendamentos total, valor gasto)
2. Pode acessar:
   - Histórico completo
   - Configurações
   - LGPD (exportar/deletar dados)

**Pós-condição**: Dashboard exibido

---

### UC-11: Dashboard Cuidador

**Atores**: Cuidador
**Pré-condição**: Cuidador logado
**Fluxo Principal**:
1. Visualiza:
   - Agendamentos próximos
   - Ganhos do mês
   - Taxa de aceitação
   - Avaliação média
   - Número de clientes regulares
2. Pode acessar:
   - Histórico de ganhos
   - Saques
   - Configurações
   - Performance

**Pós-condição**: Dashboard exibido

---

### UC-12: Dashboard Admin

**Atores**: Administrador
**Pré-condição**: Admin logado
**Fluxo Principal**:
1. Visualiza métricas:
   - Total de usuários
   - Total de cuidadores
   - Agendamentos ativos
   - Satisfação média
   - Receita total
2. Gráficos:
   - Crescimento mensal
   - Top cuidadores
   - Distribuição de satisfação
3. Pode gerenciar:
   - Usuários (criar, suspender, deletar)
   - Conteúdo (revisar avaliações)
   - Relatórios (exportar dados)

**Pós-condição**: Dashboard analítico exibido

---

### UC-13: Exportar Dados (LGPD)

**Atores**: Proprietário / Cuidador
**Pré-condição**: Usuário logado
**Fluxo Principal**:
1. Acessa "Configurações > LGPD"
2. Clica "Exportar Meus Dados"
3. Sistema processa requisição (15 dias)
4. Gera arquivo JSON com:
   - Perfil
   - Agendamentos
   - Avaliações
   - Mensagens
5. Envia link por email para download

**Pós-condição**: Arquivo pronto para download

---

### UC-14: Deletar Conta (LGPD)

**Atores**: Proprietário / Cuidador
**Pré-condição**: Usuário logado
**Fluxo Principal**:
1. Acessa "Configurações > LGPD"
2. Clica "Deletar Minha Conta"
3. Confirma com checkbox
4. Insere senha para confirmar
5. Sistema agenda deleção (15 dias)
6. Envia email de confirmação
7. Após 15 dias: dados anonimizados

**Pós-condição**: Conta marcada para deleção

---

## 7.3 Matriz de Rastreabilidade (Casos de Uso × Requisitos)

| UC | Requisitos Relacionados | RF | RNF |
|----|--------------------|---|-----|
| UC-01 | Registro, Validação Email | RF-01, RF-05 | RNF-08, RNF-13 |
| UC-02 | Login, JWT | RF-02, RF-04, RF-06 | RNF-08, RNF-14 |
| UC-03 | Busca, Filtro, Cache | RF-14 a RF-19 | RNF-01, RNF-25 |
| UC-04 | Perfil, Avaliações | RF-08 a RF-13, RF-28 | RNF-16, RNF-27 |
| UC-05 | Agendamento | RF-20, RF-22 | RNF-04, RNF-07 |
| UC-06 | Confirmar Agendamento | RF-21, RF-26 | RNF-05 |
| UC-07 | Chat | RF-31 a RF-33 | RNF-09 |
| UC-08 | Avaliação | RF-27, RF-28 | RNF-01 |
| UC-09 | Disponibilidade | RF-22, RF-23 | RNF-25 |
| UC-10 | Dashboard Proprietário | RF-34 | RNF-01 |
| UC-11 | Dashboard Cuidador | RF-35, RF-37 | RNF-01 |
| UC-12 | Dashboard Admin | RF-36, RF-41 | RNF-05, RNF-07 |
| UC-13 | Exportar Dados | RF-Sem RF específico | RNF-13 |
| UC-14 | Deletar Conta | RF-Sem RF específico | RNF-13 |

---

**Próxima seção**: [08-PLANO-TESTES.md](08-PLANO-TESTES.md)
