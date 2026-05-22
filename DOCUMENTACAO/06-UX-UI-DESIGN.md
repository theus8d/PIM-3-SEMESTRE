# 06 - UX/UI Design - PetConexao

## Visao Geral
Interface moderna, responsiva e acessivel. Stack: HTML5 + Bootstrap 5 + CSS vanilla (index.css + style.css). Sem frameworks JS externos alem do Bootstrap.

## Paleta de Cores
- Primary: #4158D0
- Secondary: #C850C0  
- Accent: #FF6B35
- Fundo claro: #f8f9ff / #fafbff
- Fundo escuro: #0d1224
- Texto principal: #1a1a2e
- Texto secundario: #555 / #6b7280
- Placeholder: #a0a8c0

## Arquitetura CSS
- Css/style.css: design system base
- Css/index.css: componentes especificos (sempre carregado por ultimo)
- Bloco final com !important garante contraste correto

## Componentes Principais

### Navbar
- Fundo branco com backdrop-filter
- Botao LIBRAS: ativa widget VLibras diretamente (sem modal)
- Botao login: abre loginModal
- Botao cadastrar: abre registerModal

### Acessibilidade - VLibras
- Widget oficial do Governo Federal (vlibras.gov.br)
- Posicao: canto inferior ESQUERDO (bottom: 24px, left: 24px)
- Botao: design padrao oficial do VLibras (sem estilizacao customizada — overrides conflitavam com HTML interno do widget)
- Botao LIBRAS da navbar conectado: clique ativa/fecha o widget
- Script carregado antes de </body>: vlibras-plugin.js
- Inicializacao: new window.VLibras.Widget('https://vlibras.gov.br/app')
- Fallback: se VLibras offline, abre modal informativo
- Modal librasModal mantido para conteudo informativo e videos

### Step Cards (Como Funciona)
- Fundo gradiente #fff -> #f5f7ff
- Borda colorida 4px no topo (gradiente)
- Border: 1.5px solid rgba(65,88,208,0.12)
- Hover: translateY(-8px)

### Blog Cards
- Fundo gradiente #fff -> #f8f9ff
- Link 'Leia mais': #1a1a2e (preto), hover: #4158D0
- Linha gradiente 3px no topo

### Sitter Cards
- Fundo gradiente #fff -> #f8f9ff
- Exibe: nome, cidade, bairro, CEP, estrelas, preco
- CEP: campo cep na estrutura de dados
- Botao 'Ver perfil': gradiente azul-roxo, seta

### Secao Contato

#### Painel Esquerdo (.contato-info)
- Icones: 48x48px, gradiente #4158D0->#C850C0, ícone branco
- Texto: cor #1a1a2e (preto) forcado com !important
- Labels das secoes em negrito

#### Formulario (.contato-form / .contato-input)
- Labels acima de cada campo com icone e texto (classe .contato-label)
- .contato-label: bold 13px, cor #0b0f24, icone #4158D0
- .contato-input: border 2px solid #d0d7ee, fundo #fafbff, texto #1a1a2e
- Placeholder: #a0a8c0
- Focus: border #4158D0, shadow rgba(65,88,208,0.12)
- is-invalid: border vermelho, fundo #fff8f8
- is-valid: border verde, fundo #f8fff9
- Campos: Seu nome (icone user), Seu e-mail (icone envelope), Assunto (icone tag), Mensagem (icone comment-alt)

### Modal de Registro (Dois Paineis)
- max-width: 960px, layout horizontal
- Painel esquerdo 38%: gradiente #4158D0->#C850C0->#FF6B35
- Painel direito 62%: formulario com grid 2 colunas
- Secao Cuidador: card dedicado com header gradiente

## Validacoes Globais (JS)
- Validar.nome(v): so letras, sem numeros, min 2 chars
- Validar.email(v): formato RFC
- Validar.senha(v): 8+ chars, maiuscula, numero, especial
- Validar.confirma(v, orig): deve coincidir
- Validar.obrigatorio(v, label): nao vazio
- setFieldError(id, err): aplica/remove is-invalid/is-valid
- addRealtimeValidation(id, fn): blur + input em tempo real
- Aplicado em: registerForm, loginForm, contatoForm

## Funcionalidades JS (index.js)
- buscarCuidadores(local): async, detecta CEP 8 digitos -> ViaCEP -> filtra cidade
- carregarCuidadores(arr): renderiza cards com CEP e bairro
- toggleCuidadorSection(): exibe/oculta secao cuidador
- abrirPerfilCuidador(id): modal de perfil
- Drag & Drop uploads (curriculo + certificados)
- CEP automatico via ViaCEP no cadastro
- VLibras ativado pelo botao navbar (DOMContentLoaded)

## Dados dos Cuidadores Demo
| Nome | Cidade | Bairro | CEP |
|------|--------|--------|-----|
| Bruno Meneguella | Sao Paulo, SP | Tatuape | 03572-180 |
| Gustavo Felicio | Rio de Janeiro, RJ | Copacabana | 22071-900 |
| Igor Castro | Belo Horizonte, MG | Savassi | 30112-000 |
| Matheus Gallego | Porto Alegre, RS | Moinos de Vento | 90570-020 |
| Pietro Selucio | Salvador, BA | Barra | 40140-130 |
| Yuri Galotto | Curitiba, PR | Batel | 80420-090 |

## Busca por CEP
1. 8 digitos detectados -> spinner
2. Consulta ViaCEP
3. Filtra cuidadores por cidade
4. Se nenhum: aviso + exibe todos apos 1.8s
5. Busca texto: filtra por cidade, bairro ou CEP parcial

## Upload Cuidador -> API
- Dono: JSON -> POST /api/v1/usuarios/cadastro
- Cuidador: FormData multipart -> POST /api/v1/usuarios/cadastro-cuidador
  - Arquivos: curriculo (PDF/DOC 5MB), cursos[] (PDF/JPG/PNG)

## Acessibilidade
- VLibras: widget oficial posicionado inferior esquerdo
- Modal librasModal: videos informativos e contato interprete
- Botao navbar LIBRAS: ativa VLibras widget
- Contraste validado por secao
- LGPD no modal de registro

## Responsividade
- <768px: modal empilhado, VLibras left:16px bottom:16px
- <480px: fontes reduzidas, padding menor
