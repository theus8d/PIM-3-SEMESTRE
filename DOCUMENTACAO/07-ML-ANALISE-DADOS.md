# Etapa 7 — Machine Learning e Análise de Dados

## Tipos de Dados Relevantes

O sistema PetConexão gera e utiliza os seguintes dados para análise:

| Dado | Origem | Relevância |
|---|---|---|
| Avaliações dos cuidadores | Usuários após agendamento | Qualidade do serviço e reputação |
| Volume de agendamentos por mês | Tabela `agendamentos` | Crescimento e sazonalidade |
| Serviços mais solicitados | Tipo de agendamento | Priorização de oferta |
| Cidades com mais demanda | Localização dos usuários | Expansão geográfica |
| Taxa de cancelamento | Status dos agendamentos | Identificação de problemas |
| Tempo entre cadastro e primeiro agendamento | Usuários + agendamentos | Engajamento da plataforma |

---

## Técnicas de Análise e Machine Learning Aplicadas

### Análise Descritiva (Dashboard)
Implementada via **Chart.js** no `dashboard.html`:
- **Gráfico de barras:** volume de agendamentos por mês (tendência de crescimento)
- **Gráfico horizontal:** agendamentos por cuidador (identifica os mais requisitados)
- **Gráfico de rosca:** distribuição de avaliações por faixa de estrelas
- **Gráfico de linha:** evolução de usuários e cuidadores ao longo do tempo

### Machine Learning — Recomendação (Backend)
Implementado via **ML.NET** em `PetConexaoAPI/Services/ML/`:
- **Algoritmo:** filtragem colaborativa baseada em avaliações
- **Entrada:** histórico de agendamentos e notas do usuário
- **Saída:** lista ordenada de cuidadores recomendados por relevância
- **Serviço:** `MLRecommenderService` exposto via `AnalyticsController`

---

## Relatórios e Indicadores

Gerados na seção **Relatórios** do dashboard administrativo:

| Relatório | Conteúdo | Formato |
|---|---|---|
| Agendamentos | Lista completa com status e valores | CSV / TXT |
| Financeiro | Total de agendamentos e valor médio | CSV / TXT |
| Cuidadores | Desempenho, nota e volume de atendimentos | CSV / TXT |
| Satisfação | Distribuição de estrelas e média geral | CSV / TXT |
| Completo | Todos os dados consolidados | CSV / TXT |

**KPIs monitorados em tempo real no dashboard:**
- Total de usuários cadastrados
- Total de cuidadores ativos
- Agendamentos ativos (Confirmados + Pendentes)
- Satisfação média geral (calculada sobre todas as avaliações)

---

## Interpretação dos Resultados no Contexto do Negócio

**Crescimento consistente:** os dados simulados mostram aumento de 20 para 95 usuários em 6 meses (+375%), indicando que a plataforma tem boa aceitação e que a estratégia de aquisição está funcionando.

**Concentração de demanda:** Bruno Meneguella e Gustavo Felicio concentram mais de 40% dos agendamentos, sugerindo que cuidadores com avaliação 4.5+ recebem demanda desproporcional — o algoritmo de ML deve equilibrar isso nas recomendações.

**Sazonalidade:** picos de agendamento em março e junho coincidem com períodos de férias escolares, o que deve orientar campanhas de captação de novos cuidadores antes desses períodos.

**Taxa de cancelamento:** ~12% dos agendamentos são cancelados. Acima de 15% seria um sinal de alerta para revisar o processo de confirmação ou política de reembolso.
