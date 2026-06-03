# 📖 Guia do Usuário — PetConexão

> Como usar a plataforma para cada tipo de perfil.

---

## 🔑 Acesso ao Sistema

### Credenciais Demo (sem servidor)

| Perfil | E-mail | Senha |
|--------|--------|-------|
| Admin | `admin@petconexao.com` | `Admin@123` |
| Cuidador | `cuidador@petconexao.com` | `Cuidador@123` |
| Dono de Pet | `usuario@petconexao.com` | `Usuario@123` |

> Use **Ctrl+Shift+R** (hard refresh) se o site não refletir mudanças recentes.

---

## 🐾 Perfil: Dono de Pet

### Como agendar um serviço

1. Abra `index.html` e clique em **"Ver perfil"** em qualquer cuidador
2. Clique em **"Solicitar serviço"**
3. Siga as 3 etapas:

| Etapa | O que fazer |
|-------|------------|
| **1 — Seu Pet** | Informe nome, tipo, porte, idade e observações do pet |
| **2 — Data & Serviço** | Escolha o serviço (Hospedagem / Creche / Passeio) e clique nas datas disponíveis |
| **3 — Confirmar** | Revise o resumo e clique em "Confirmar Solicitação" |

4. Após confirmar, o modal de pagamento aparece automaticamente
5. O agendamento é salvo localmente e aparece no portal do cuidador

### Buscar cuidadores
- Digite sua **cidade ou CEP** na barra de busca
- Ou clique no ícone 📍 para usar sua localização atual
- Filtre por avaliação, preço ou serviços

### Mensagens de validação
- Campo "Nome do pet" é obrigatório — uma mensagem clara aparece se esquecido
- Data de check-in é obrigatória para avançar para a etapa de revisão
- O sistema só aceita datas marcadas como disponíveis pelo cuidador

---

## 🐕 Perfil: Cuidador

### Acesso ao Portal

Ao fazer login como cuidador, você é redirecionado automaticamente para `cuidador.html`.

Se voltar à home (`index.html`), o botão **"Meu Portal"** (verde) aparece na navbar para retornar.

### Funcionalidades do Portal

#### 📊 Estatísticas (topo da página)
| Card | O que mostra |
|------|-------------|
| Aguardando | Solicitações pendentes de resposta |
| Confirmados | Agendamentos aceitos |
| Concluídos | Serviços finalizados |
| Receita | Total acumulado de serviços concluídos |

#### 📋 Solicitações Recebidas
- Visualize todos os pedidos com dados do pet, datas e valor
- **Filtros**: Todos / Pendentes / Confirmados / Concluídos / Cancelados

#### Ações disponíveis
| Status atual | Ações disponíveis |
|-------------|------------------|
| Pendente | ✅ Aceitar · ❌ Recusar |
| Confirmado | 🏁 Marcar como concluído |
| Concluído | — (finalizado) |
| Cancelado | — (finalizado) |

#### 📅 Calendário
- Mostra o mês atual com dias que possuem agendamentos destacados em verde
- Navegue entre meses com as setas ◀ ▶
- Dia atual destacado em azul

#### 👤 Meu Perfil
Exibe nome, e-mail, tipo de conta e serviços disponíveis.

---

## 🔧 Perfil: Administrador

### Acesso ao Dashboard

Login com admin redireciona automaticamente para `dashboard.html`.

Se voltar à home, o botão **"Dashboard"** (verde) aparece na navbar para retornar.

### Funcionalidades do Dashboard
- Gestão de usuários, cuidadores e agendamentos
- Logs de auditoria
- Configurações da plataforma

---

## 🔔 Notificações (Toast)

O sistema exibe notificações no canto da tela para confirmar ações:

| Cor | Significado |
|-----|------------|
| 🟢 Verde | Sucesso (agendamento confirmado, login ok) |
| 🔴 Vermelho | Erro (servidor offline, dado inválido) |
| 🟡 Amarelo | Aviso (campo obrigatório vazio) |
| 🔵 Azul | Informação (dica, orientação) |

---

## ♿ Acessibilidade

- Clique em **LIBRAS** na navbar para ativar o widget VLibras (tradução em Língua Brasileira de Sinais)
- O widget aparece no canto inferior esquerdo da tela

---

## ❓ Problemas comuns

| Problema | Solução |
|----------|---------|
| Login não funciona | Use as credenciais demo; servidor pode estar offline |
| Página não atualiza | Pressione Ctrl+Shift+R para limpar cache |
| Botão "Meu Portal" não aparece | Faça logout e login novamente como cuidador |
| Agendamento não salva | Verifique se selecionou uma data de check-in |
| Mensagens de erro aparecendo sozinhas | Faça hard refresh — pode ser cache do CSS antigo |
