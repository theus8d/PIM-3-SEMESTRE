# 📖 PROJETO INTEGRADO MULTIDISCIPLINAR (PIM III)
## RELATÓRIO TÉCNICO E ACADÊMICO OFICIAL
**Tema:** Desenvolvimento de um Sistema Web Integrado para um Negócio Fictício, com Ênfase em Qualidade, Dados, Usabilidade e Comunicação Organizacional.  
**Estudo de Caso:** Plataforma PetConexão

---

## 📌 ETAPA 1 – Definição e Caracterização do Negócio Fictício

### 1.1 Contexto Organizacional
O **PetConexão** é um marketplace digital estruturado na modalidade Software as a Service (SaaS), projetado para aproximar dois atores principais da cadeia de cuidados animais: os proprietários de animais de estimação (donos de pets) e prestadores de serviços especializados (cuidadores de pets, comumente denominados *pet sitters*). 
*   **Razão Social / Nome da Empresa:** PetConexão Marketplace de Serviços Animais Ltda.
*   **Segmento de Atuação:** Tecnologia de Consumo / Economia Colaborativa (Pet Services e Marketplace).
*   **Público-Alvo:** 
    *   **Proprietários de Pets:** Indivíduos de 25 a 65 anos, residentes em centros urbanos, que trabalham em rotinas presenciais ou viajam com frequência e demandam cuidadores capacitados para garantir a integridade dos seus animais na sua ausência.
    *   **Cuidadores de Pets (*Sitters*):** Profissionais de pet-care ou entusiastas qualificados de 20 a 70 anos em busca de monetizar tempo e espaço ocioso, necessitando de uma vitrine digital confiável para captação de clientes e gestão operacional.
*   **Descrição dos Serviços:** A plataforma gerencia a descoberta, triagem por geolocalização e CEP (ViaCEP), agendamento e reputação de cuidadores habilitados nas categorias de hospedagem de curta/longa duração, creche (*daycare*), passeios (*dog walking*) e higiene (*grooming*).

### 1.2 Justificativa de Existência do Sistema
O mercado brasileiro de pets tem se expandido exponencialmente, contudo, a contratação de cuidados terceirizados ainda é marcada pela informalidade e fragmentação. Os proprietários enfrentam dificuldades em validar a idoneidade física, o histórico criminal/profissional e a capacitação dos cuidadores. Por outro lado, cuidadores qualificados sofrem com a falta de canais eficientes de divulgação e gerenciamento operacional. O PetConexão resolve essa assimetria por meio de:
1.  **Validação Cadastral Automatizada:** Triagem no cadastro do cuidador com exigência de currículos, certificados de curso técnico e documentação oficial (com análise manual e aprovação em 5-10 dias úteis).
2.  **Sistema Bidirecional de Confiança:** Avaliações transparentes por estrelas atreladas a transações finalizadas, eliminando recomendações falsas.
3.  **Localização Precisa por CEP:** Resolução imediata de endereços via consumo de API pública de CEP, mitigando falhas logísticas no agendamento.

---

## 📌 ETAPA 2 – Engenharia de Software Ágil Aplicada

### 2.1 Stakeholders do Projeto
*   **Proprietários de Pets:** Usuários finais contratantes.
*   **Cuidadores de Pets:** Usuários prestadores de serviço.
*   **Administradores da Plataforma:** Equipe de moderação, auditoria financeira e suporte.
*   **Investidores/Diretoria da PetConexão:** Detentores da visão de negócios e receita sobre comissão (10% a 15% por agendamento).

### 2.2 Requisitos do Sistema

#### Requisitos Funcionais (RF)
*   **RF-01 (Cadastro Multifacetado):** Permite o cadastro diferenciado de donos de pets (JSON simples) e de cuidadores (FormData multipart, exigindo PDFs de currículos e certificados).
*   **RF-02 (Busca por Geolocalização/CEP):** Permite filtrar a listagem de cuidadores digitando um CEP de 8 dígitos (acionando a API ViaCEP para resolução de cidade e filtragem local) ou inserindo termos de texto (bairros e cidades).
*   **RF-03 (Gestão de Agendamentos):** Permite que donos solicitem hospedagem/passeio e cuidadores aprovem ou recusem através do Dashboard.
*   **RF-04 (Reputação e Avaliações):** Permite pontuar o cuidador de 1 a 5 estrelas após a finalização do serviço.
*   **RF-05 (Acessibilidade Integrada):** Disponibiliza tradução em tempo real para LIBRAS com o acionamento do widget VLibras e vídeos de suporte.

#### Requisitos Não Funcionais (RNF)
*   **RNF-01 (Desempenho de Resposta):** O sistema deve carregar os resultados da API em menos de 2 segundos. Para isso, usa cache Redis na camada backend.
*   **RNF-02 (Conformidade com a LGPD):** Deve obter consentimento explícito dos termos no registro (`UserConsent`) e prover direito à exclusão dos dados (`DataDeletionRequest`).
*   **RNF-03 (Segurança Criptográfica):** Senhas devem ser armazenadas com hash robusto (BCrypt) e as chamadas da API Web autenticadas com tokens JWT criptografados via TLS 1.2+.

### 2.3 Backlog Priorizado e Estimativa de Iterações (Sprints)
Utilizando a matriz de impacto versus esforço (Método MoSCoW), as funcionalidades foram agrupadas em 3 Sprints de 15 dias cada.

#### Critérios de Aceite Exemplares:
*   **Busca por CEP:** Ao digitar 8 dígitos válidos, o sistema exibe um spinner, busca as informações geográficas externas no ViaCEP e atualiza a interface com cuidadores daquela cidade. CEPs inexistentes devem exibir mensagem amigável sem quebrar o layout.

---

## 📌 ETAPA 3 – Modelagem de Banco de Dados e NoSQL

### 3.1 Justificativa de Arquitetura de Dados Híbrida (Relacional + NoSQL)
Para o armazenamento estruturado e transações financeiras críticas que necessitam de forte aderência às propriedades ACID (Atomicidade, Consistência, Isolamento e Durabilidade), adotou-se o **MySQL 8.0** como banco principal.
Para otimizar o tempo de resposta do sistema frente à alta taxa de leitura simultânea na busca de cuidadores, integrou-se o **Redis** como camada NoSQL de cache chave-valor na memória RAM (TTL de 1 hora para dados de cuidadores e 15 minutos para disponibilidade de busca).

### 3.2 Estrutura do Modelo Lógico (Schema Relacional)

```sql
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    Email VARCHAR(100) UNIQUE NOT NULL,
    SenhaHash VARCHAR(255) NOT NULL,
    Nome VARCHAR(100) NOT NULL,
    Telefone VARCHAR(20),
    Tipo ENUM('Proprietario', 'Cuidador') NOT NULL,
    CEP VARCHAR(8),
    Cidade VARCHAR(100),
    Ativo BOOLEAN DEFAULT TRUE,
    CriadoEm DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Cuidadores (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UsuarioId INT NOT NULL,
    Preco DECIMAL(10,2) NOT NULL,
    Descricao TEXT,
    Avaliacao DECIMAL(3,2) DEFAULT 0.00,
    Bairro VARCHAR(100),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id) ON DELETE CASCADE
);

CREATE TABLE Agendamentos (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    UsuarioId INT NOT NULL,
    CuidadorId INT NOT NULL,
    Data DATETIME NOT NULL,
    Status VARCHAR(50) DEFAULT 'Pendente',
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    FOREIGN KEY (CuidadorId) REFERENCES Cuidadores(Id)
);
```

---

## 📌 ETAPA 4 – Desenvolvimento do Sistema com POO (C#)

### 4.1 Arquitetura da Aplicação (Camadas/MVC)
O backend foi construído em **ASP.NET Core (C#)** segmentado em 3 camadas lógicas:
1.  **Controllers:** Gerenciamento dos endpoints HTTP e validações de payloads.
2.  **Services:** Contém o motor lógico da empresa (Regras de negócio, manipulação de arquivos e cache).
3.  **Data/Models:** Mapeamento objeto-relacional (ORM Entity Framework Core) e classes representativas da persistência.

### 4.2 Pilares de POO Aplicados à Regra de Negócio

*   **Encapsulamento:** Propriedades protegidas por métodos modificadores (`get` e `set`) e tratamento do hash da senha (`SenhaHash`) exposto apenas por métodos seguros do domínio.
*   **Herança:** Cuidadores compartilham da base comum de um usuário (`Usuario`). Embora mapeados em tabelas separadas para performance, estendem os dados biográficos da classe base.
*   **Polimorfismo:** Implementado em métodos de notificação e regras de taxas. Por exemplo, taxas de serviço podem ser calculadas de forma polimórfica para cuidadores normais e cuidadores "Premium".

### 4.3 Exemplo Prático de Código C#

```csharp
using System;

namespace PetConexaoAPI.Models
{
    // Pilar da Herança: Cuidador herda características de Usuário
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        private string _senhaHash; // Encapsulamento de campo crítico

        public void DefinirSenha(string senhaPura)
        {
            // Regra de Negócio: criptografar antes de atribuir
            _senhaHash = BCrypt.Net.BCrypt.HashPassword(senhaPura);
        }

        public bool ValidarSenha(string senhaPura)
        {
            return BCrypt.Net.BCrypt.Verify(senhaPura, _senhaHash);
        }
    }

    public class Cuidador : Usuario
    {
        public string Cidade { get; set; }
        public string Bairro { get; set; }
        public string CEP { get; set; }
        public decimal PrecoBase { get; set; }

        // Polimorfismo: Sobrescrita do método para cálculo de comissões
        public virtual decimal CalcularTaxaPlataforma(decimal valorTotal)
        {
            // Taxa padrão de 15% para cuidadores comuns
            return valorTotal * 0.15m;
        }
    }

    public class CuidadorPremium : Cuidador
    {
        // Polimorfismo: Taxa diferenciada de 10% para parceiros Premium
        public override decimal CalcularTaxaPlataforma(decimal valorTotal)
        {
            return valorTotal * 0.10m;
        }
    }
}
```

---

## 📌 ETAPA 5 – Desenvolvimento Web Responsivo

### 5.1 Adaptação Multidispositivo (Mobile, Tablet, Desktop)
O front-end utiliza **CSS Grid** e **Flexbox** acoplados ao grid dinâmico do **Bootstrap 5.3**, implementando técnicas de *Mobile-First*. O modal de registro (`registerModal`), por exemplo, utiliza duas colunas horizontais em monitores desktop (`modal-xl`), as quais se reorganizam de forma vertical e linear em telas pequenas.

```css
/* Media query para adaptação responsiva do painel de registro */
@media (max-width: 768px) {
    #registerModal .modal-content {
        flex-direction: column !important; /* Força empilhamento vertical no mobile */
    }
    .search-box {
        flex-direction: column; /* Inputs de CEP/busca verticalizados */
        gap: 10px;
    }
}
```

### 5.2 Integração Front-end e Back-end (Fetch API)
A integração realiza conexões assíncronas utilizando a API nativa do JavaScript (`fetch`). Veja o fluxo de integração ao realizar a busca por CEP na página inicial:

```javascript
async function buscarCuidadores(local) {
    const cepLimpo = local.replace(/\D/g, '');
    if (cepLimpo.length === 8) {
        exibirSpinnerLoading(true);
        try {
            // Requisição externa assíncrona ao ViaCEP
            const res = await fetch(`https://viacep.com.br/ws/${cepLimpo}/json/`);
            const data = await res.json();
            if (!data.erro) {
                filtrarPorCidade(data.localidade);
            }
        } catch (err) {
            console.error("Erro na busca de endereço", err);
        } finally {
            exibirSpinnerLoading(false);
        }
    } else {
        // Busca textual tradicional (cidade, bairro ou CEP parcial)
        filtrarTextoLocal(local);
    }
}
```

---

## 📌 ETAPA 6 – UX e UI Design

### 6.1 Personas Criadas
*   **Persona A (Helena Sousa - Proprietária):** 32 anos. Trabalha como analista e viaja bastante. Dor: medo de deixar o cachorro em hotéis frios de pet shop. Objetivo: achar alguém carinhoso em seu bairro com avaliações claras.
*   **Persona B (Renato Santos - Cuidador):** 45 anos. Cuida de cães no apartamento e busca renda extra. Dor: gerenciar agenda manualmente em papel. Objetivo: ter uma interface que liste sua agenda de forma visual.

### 6.2 Análise Heurística da Interface
1.  **Visibilidade do Status do Sistema (Heurística #1):** O campo de busca de CEP conta com um spinner de carregamento e mensagens de alerta informando se a busca está sendo feita ou se não foram encontrados cuidadores.
2.  **Prevenção de Erros (Heurística #5):** Validação em tempo real (evento `blur`) indica erro vermelho nos inputs do formulário de contato e login antes de o usuário tentar a submissão.

---

## 📌 ETAPA 7 – Machine Learning e Análise de Dados

### 7.1 Geração de Indicadores (KPIs)
O painel administrativo consome endpoints da API para consolidar 4 principais KPIs gerenciais:
*   **Total de Usuários Cadastrados** (volume do sistema).
*   **Cuidadores Ativos** (capacidade de atendimento).
*   **Agendamentos Confirmados/Pendentes** (volume financeiro/transações).
*   **Avaliação Média Global** (indicador de controle de qualidade).

### 7.2 Aplicação Prática de Recomendação (Machine Learning)
O sistema conta com o serviço `MLRecommenderService` integrado no backend em C# via biblioteca **ML.NET**. Ele aplica o algoritmo de **Filtragem Colaborativa (Matrix Factorization)** sobre a matriz `[UsuarioId, CuidadorId, NotaAvaliacao]`. A API expõe o endpoint `GET /api/v1/analytics/recomendar/{usuarioId}`, que retorna uma lista ordenada de cuidadores preditos com base na afinidade calculada.

---

## 📌 ETAPA 8 – Comunicação, Liderança, Negociação e LIBRAS

### 8.1 Comunicação e Negociação Interna da Equipe
Para garantir o alinhamento das atividades, a equipe adotou a metodologia **Scrum** auxiliada por quadros kanban (Trello) e comunicação via canais técnicos (commits de Git semânticos). 
Durante a Sprint 2, ocorreu um impasse sobre implementar um gateway de pagamento real ou priorizar a integridade dos dados da LGPD. Por decisão de liderança e negociação técnica, optou-se pela conformidade legislativa (LGPD), simulando a interface de checkout e implementando a criptografia real e serviços de exclusão de dados no banco.

### 8.2 Acessibilidade com VLibras e Vídeos de Suporte
Para acolher pessoas com deficiência auditiva, o PetConexão adicionou o **VLibras** no canto inferior esquerdo da tela (lado oposto ao Chatbot para evitar sobreposição).
O botão LIBRAS na navbar aciona a abertura e fechamento do widget oficial do Governo Federal via evento DOM de forma dinâmica:

```javascript
document.addEventListener('DOMContentLoaded', function () {
    const btnNavLibras = document.getElementById('btnLibras');
    if (btnNavLibras) {
        btnNavLibras.addEventListener('click', function (e) {
            e.preventDefault();
            const vlBtn = document.querySelector('[vw-access-button]');
            if (vlBtn) vlBtn.click(); // Abre o avatar virtual de LIBRAS
        });
    }
});
```

Além disso, a plataforma disponibiliza um modal informativo com tutoriais explicativos em vídeo para orientar o uso do marketplace.

---

## 📌 ETAPA 9 – Integração e Avaliação Final

### 9.1 Consolidação do Sistema
O PetConexão se consolidou como uma arquitetura unificada de 3 camadas (*3-Tier Architecture*):
*   **Front-end:** HTML5/CSS3/JavaScript assíncrono.
*   **Back-end:** API RESTful ASP.NET Core em C#.
*   **Banco:** Persistência em MySQL 8.0 com cache otimizado Redis.

### 9.2 Limitações do Projeto e Evolução
*   **Checkout Fictício:** O fluxo de pagamentos é apenas simulado via modal descritivo. Como evolução, propõe-se a integração direta com Stripe ou API Pix do Mercado Pago.
*   **Comunicação:** O suporte técnico é gerido por um bot estático. Pretende-se integrar WebSocket para viabilizar chat em tempo real direto entre contratante e cuidador.

---
**Fim do Documento Oficial de PIM III — PetConexão**  
*Desenvolvido em conformidade com as diretrizes acadêmicas multidisciplinares.*
