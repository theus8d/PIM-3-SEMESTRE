# Etapa 8 — Comunicação, Liderança, Negociação e LIBRAS

## Estratégias de Comunicação no Projeto

Durante o desenvolvimento do PetConexão, as seguintes estratégias de comunicação foram adotadas:

**Comunicação técnica:**
- Documentação estruturada em `/DOCUMENTACAO` com 30+ arquivos cobrindo todos os módulos
- README.md atualizado com arquitetura, endpoints e guia rápido de execução
- Comentários de código em linguagem natural para facilitar manutenção futura
- Commits organizados por funcionalidade (backend, frontend, segurança, LGPD)

**Comunicação com o usuário final (produto):**
- Chatbot embutido na plataforma para dúvidas frequentes
- Formulário de contato direto na landing page
- Toasts de feedback para todas as ações (sucesso, erro, aviso)
- Mensagens de erro específicas e humanizadas (ex: "E-mail já cadastrado. Tente fazer login.")

---

## Liderança e Negociação — Situações Simuladas

### Definição de Prioridades (Sprint Planning)
Durante o planejamento do projeto, foi necessário decidir entre implementar **pagamento real via gateway** ou **sistema de avaliações completo**. A decisão foi priorizar as avaliações, pois impactam diretamente a confiança na plataforma — que é o diferencial do negócio — e o pagamento pode usar um gateway externo posteriormente.

> Resultado: sistema de avaliações e reputação implementado; pagamento simulado com estrutura pronta para integração real.

### Negociação de Escopo — LGPD
Surgiu a necessidade de implementar conformidade com a LGPD, mas o prazo era limitado. A solução negociada foi implementar os módulos críticos (consentimento, exclusão de dados, exportação) sem a interface de usuário completa, priorizando o backend seguro.

> Resultado: `LgpdController`, `ConsentManagementService` e `DataDeletionService` implementados e funcionais.

### Liderança Técnica — Decisão de Arquitetura
A escolha de separar o frontend (HTML/CSS/JS) do backend (API C#) em vez de usar um framework fullstack foi uma decisão de liderança técnica baseada em: familiaridade da equipe, clareza de separação de responsabilidades e facilidade de apresentação para avaliação.

---

## Acessibilidade e LIBRAS

### Proposta de Ação

A PetConexão adota uma abordagem inclusiva com três camadas de acessibilidade:

**1. Nível de código (implementado):**
- HTML semântico com `lang="pt-br"`, `alt` em todas as imagens, `label` em todos os formulários
- Contraste de cores adequado (fundo escuro com texto claro de alto contraste)
- Navegação por teclado funcional

**2. Nível de interface (implementado):**
- Botão **LIBRAS** visível na navbar, acessível em qualquer ponto da navegação
- Modal dedicado com 4 cards de vídeo explicando os principais serviços em Língua Brasileira de Sinais:
  - Como usar a plataforma
  - Como agendar um serviço
  - Nossos serviços (hospedagem, creche e passeios)
  - Segurança e confiança
- Canal de contato dedicado para solicitar intérprete de LIBRAS (`petconexaooficial@gmail.com`)

**3. Nível de backend (implementado):**
- `LibrasController` com endpoints para gerenciamento de vídeos em LIBRAS
- `LibrasService` com lógica de busca e categorização
- Migration `AddLibrasVideosTable` — tabela pronta para armazenar URLs de vídeos reais

### Justificativa
A inclusão de pessoas com deficiência auditiva amplia o público da plataforma e está alinhada com a Lei Brasileira de Inclusão (Lei 13.146/2015), que determina que produtos e serviços digitais devem garantir acessibilidade.
