# Casos de Uso, Histórias de Usuário e Plano de Testes

## 1. Visão Geral

Este documento descreve os casos de uso do sistema PetConexão, as histórias de usuário associadas e o plano de testes que cobre as funcionalidades principais do projeto.

O sistema PetConexão conecta donos de pets a cuidadores e oferece uma interface moderna em HTML/CSS/JS com backend ASP.NET Core que gerencia usuários, cuidadores, agendamentos e autenticação.

---

## 2. Atores

- Dono de Pet: usuário que busca e contrata cuidadores para seus animais.
- Cuidador: profissional que oferece hospedagem, creche ou passeios para pets.
- Visitante: usuário não autenticado que navega pelo site e visualiza informações.
- Sistema/API: backend que processa requisições REST, autenticação JWT, banco de dados e cache.

---

## 3. Casos de Uso

### UC1 - Cadastro de usuário

- Ator principal: Dono de Pet / Cuidador
- Descrição: O usuário acessa o site, abre o modal de cadastro, completa os dados e cria uma conta.
- Pré-condições: O usuário não possui conta ou deseja se cadastrar como cuidador.
- Fluxo principal:
  1. Usuário clica em "Cadastrar".
  2. O sistema exibe o formulário de cadastro.
  3. Usuário preenche nome, e-mail, senha, tipo de conta e CEP.
  4. O sistema busca endereço automaticamente pelo CEP.
  5. Usuário envia o formulário.
  6. O sistema valida dados, confere e-mail único e armazena o cadastro.
  7. O sistema exibe mensagem de sucesso.
- Fluxos alternativos:
  - 3A. E-mail já existe: o sistema mostra mensagem de erro.
  - 3B. Senhas não coincidem: o sistema alerta e pede correção.
  - 4A. CEP inválido: o sistema informa ao usuário e permite correção.

### UC2 - Login e autenticação

- Ator principal: Dono de Pet / Cuidador
- Descrição: Usuário cadastrado faz login para usar funcionalidades restritas.
- Pré-condições: O usuário possui conta previamente criada.
- Fluxo principal:
  1. Usuário clica em "Entrar".
  2. O sistema abre o modal de login.
  3. Usuário informa e-mail e senha.
  4. O sistema valida e gera token JWT.
  5. Usuário é autenticado e passa a ver informações restritas.
- Fluxos alternativos:
  - 3A. Credenciais inválidas: o sistema retorna erro 401.
  - 3B. Conta inexistente: o sistema exibe mensagem de usuário não encontrado.

### UC3 - Buscar cuidadores

- Ator principal: Visitante / Dono de Pet
- Descrição: O usuário pesquisa cuidadores por cidade, CEP ou localidade.
- Pré-condições: A interface está disponível e o usuário acessou a seção de busca.
- Fluxo principal:
  1. Usuário digita cidade ou CEP na barra de busca.
  2. Usuário clica em "Buscar".
  3. O sistema filtra cuidadores e exibe resultados.
  4. O usuário pode clicar em um perfil para ver detalhes.
- Fluxos alternativos:
  - 3A. Sem resultados: o sistema mostra mensagem de "nenhum cuidador encontrado".
  - 3B. Entrada inválida: o sistema pede nova busca.

### UC4 - Visualizar perfil do cuidador

- Ator principal: Dono de Pet
- Descrição: O usuário vê informações completas de um cuidador, incluindo avaliações e disponibilidade.
- Pré-condições: O usuário encontrou cuidadores na lista.
- Fluxo principal:
  1. Usuário clica em "Ver perfil" de um cuidador.
  2. O sistema abre modal com foto, cidade, avaliações, descrição e disponibilidade.
  3. Usuário verifica informações e decide solicitar serviço.
- Fluxos alternativos:
  - 2A. Usuário não autenticado: o modal exibe apenas informações e pede login para contato.

### UC5 - Solicitar agendamento

- Ator principal: Dono de Pet
- Descrição: Usuário autenticado seleciona serviços, data e hora para agendar um cuidador.
- Pré-condições: Usuário está logado e visualizou o perfil do cuidador.
- Fluxo principal:
  1. Usuário clica em "Solicitar serviço" no perfil do cuidador.
  2. O sistema abre o modal de agendamento.
  3. Usuário informa data, hora, tipo de serviço e observações.
  4. Usuário envia a solicitação.
  5. O sistema valida os dados e cria o agendamento.
  6. O sistema confirma o agendamento.
- Fluxos alternativos:
  - 3A. Dados incompletos: o sistema exibe erro e pede correção.
  - 4A. Data inválida: o sistema solicita data válida.

### UC6 - Suporte via chatbot

- Ator principal: Visitante / Dono de Pet
- Descrição: Usuário interage com chatbot para obter informações básicas sobre serviços, cadastro e cuidadores.
- Pré-condições: A interface do chatbot está disponível.
- Fluxo principal:
  1. Usuário abre o chatbot.
  2. Usuário digita dúvida.
  3. O sistema responde com mensagem automática.
- Fluxos alternativos:
  - 2A. Pergunta não reconhecida: o chatbot pede reformulação.

### UC7 - Contato e suporte

- Ator principal: Visitante / Dono de Pet
- Descrição: Usuário usa o formulário de contato para enviar mensagem à equipe.
- Pré-condições: A seção Contato está acessível.
- Fluxo principal:
  1. Usuário preenche nome, e-mail, assunto e mensagem.
  2. Usuário clica em "Enviar mensagem".
  3. O sistema valida os campos e confirma o envio.
- Fluxos alternativos:
  - 1A. Campo obrigatório vazio: o formulário exibe erro.

### UC8 - Acessar informações sobre cuidadores

- Ator principal: Visitante / Cuidador
- Descrição: Usuário consulta seção "Para Cuidadores" para entender requisitos, vantagens e critérios de segurança.
- Pré-condições: A seção está visível no site.
- Fluxo principal:
  1. Usuário navega até "Para Cuidadores".
  2. O sistema exibe etapas, benefícios e regras.

---

## 4. Histórias de Usuário

### História 1
Como dono de pet, quero criar uma conta para poder buscar cuidadores confiáveis e agendar serviços.

### História 2
Como cuidador, quero me cadastrar e preencher meu perfil para receber solicitações de hospedagem, creche e passeios.

### História 3
Como visitante, quero pesquisar cuidadores por cidade ou CEP para encontrar opções próximas de mim.

### História 4
Como dono de pet, quero ver o perfil completo do cuidador com avaliações, preço e disponibilidade para escolher com segurança.

### História 5
Como dono de pet, quero solicitar um agendamento com data, hora e tipo de serviço para garantir o cuidado do meu animal.

### História 6
Como usuário autenticado, quero acessar contatos e agendar diretamente com o cuidador para confirmar o serviço.

### História 7
Como visitante, quero usar um chatbot para esclarecer dúvidas rápidas sobre cadastro, serviços e suporte.

### História 8
Como visitante, quero enviar uma mensagem para o time de suporte quando tiver dúvidas ou precisar de ajuda.

### História 9
Como cuidador, quero entender os benefícios e exigências antes de me cadastrar para oferecer um serviço responsável.

### História 10
Como administrador, quero garantir que a interface seja moderna, segura e responsiva para todos os dispositivos.

---

## 5. Plano de Testes

### 5.1 Testes Funcionais

#### TC1 - Cadastro válido
- Ação: preencher o formulário de cadastro com dados válidos.
- Resultado esperado: conta criada, mensagem de sucesso exibida e campos de formulário limpos.

#### TC2 - Cadastro com e-mail duplicado
- Ação: tentar cadastrar com um e-mail já usado.
- Resultado esperado: o sistema mostra alerta de e-mail já cadastrado.

#### TC3 - Cadastro com senha diferente da confirmação
- Ação: informar senhas diferentes.
- Resultado esperado: mensagem de erro orientando a correção.

#### TC4 - Login bem-sucedido
- Ação: fazer login com credenciais válidas.
- Resultado esperado: autenticação realizada e conteúdo protegido liberado.

#### TC5 - Login inválido
- Ação: fazer login com senha errada.
- Resultado esperado: erro de credenciais e login recusado.

#### TC6 - Busca de cuidadores
- Ação: pesquisar por cidade ou CEP.
- Resultado esperado: lista filtrada de cuidadores exibida corretamente.

#### TC7 - Visualizar perfil do cuidador
- Ação: abrir o perfil de um cuidador.
- Resultado esperado: modal exibe informações completas e disponibilidade.

#### TC8 - Agendamento válido
- Ação: solicitar serviço com data e hora válidas.
- Resultado esperado: agendamento é criado e mensagem de confirmação aparece.

#### TC9 - Formulário de contato
- Ação: enviar mensagem de contato com todos os campos preenchidos.
- Resultado esperado: formulário aceita e confirma envio.

#### TC10 - Chatbot interativo
- Ação: enviar perguntas comuns ao chatbot.
- Resultado esperado: respostas automáticas informativas.

### 5.2 Testes de Interface e Usabilidade

- Verificar carregamento do site em desktop e mobile.
- Confirmar responsividade da navbar, hero, cards e modais.
- Validar contraste de cores e legibilidade do tema futurista.
- Testar navegação por âncoras e links rápidos.
- Garantir que o chatbot abre e fecha corretamente.

### 5.3 Testes de Integração (Backend)

#### TC11 - API de cadastro
- Endpoint: `POST /api/v1/usuarios/cadastro`
- Dados: usuário válido.
- Resultado: resposta 200, usuário persistido no banco.

#### TC12 - API de login
- Endpoint: `POST /api/v1/usuarios/login`
- Dados: credenciais válidas.
- Resultado: resposta 200 com token JWT.

#### TC13 - API de lista de cuidadores
- Endpoint: `GET /api/v1/cuidadores`
- Resultado: lista de cuidadores retornada.

#### TC14 - API de agendamentos
do usuário
- Endpoint: `GET /api/v1/agendamentos/usuario/{usuarioId}`
- Resultado: agendamentos válidos retornados.

#### TC15 - API de criação de agendamento
- Endpoint: `POST /api/v1/agendamentos`
- Resultado: agendamento criado e persistido.

#### TC16 - Health check
- Endpoint: `GET /api/v1/health`
- Resultado: retorno 200 e informação de status.

### 5.4 Requisitos Não Funcionais Testados

- Tempo de carregamento da página em menos de 3 segundos.
- Navegador compatível com Chrome, Edge e Firefox.
- UI responsiva em celular, tablet e desktop.
- Validação de formulários no cliente e no servidor.

---

## 6. Observações

- O plano de testes deve ser atualizado sempre que novas funcionalidades forem adicionadas, como pagamentos, avaliações ou área de administração.
- Os casos de uso devem ser revisados junto com o backlog para priorizar entregas.
