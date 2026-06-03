# 🔄 13. MATRIZ DE RASTREABILIDADE

## 13.1 Visão Geral

Esta matriz mapeia a relação entre:
- **Requisitos Funcionais (RF)**: O que o sistema faz
- **Requisitos Não-Funcionais (RNF)**: Como o sistema se comporta
- **Casos de Uso (UC)**: Fluxos de usuário
- **Testes**: Validação de cada requisito

---

## 13.2 Matriz RF × UC × Testes

| RF | Descrição | UC Relacionado | Testes Unitários | Testes Integração | Testes Sistema | UAT |
|-----|-----------|---|---|---|---|---|
| RF-01 | Registrar com email | UC-01 | UT-AUTH-001 | IT-API-001 | ST-01 | ✅ |
| RF-02 | Login | UC-02 | UT-AUTH-002 | IT-API-002 | ST-01 | ✅ |
| RF-03 | Buscar cuidador | UC-03 | UT-VAL-001 | IT-API-004 | ST-02 | ✅ |
| RF-04 | Perfil cuidador | UC-04 | UT-SVC-001 | IT-API-003 | ST-02 | ✅ |
| RF-05 | Criar agendamento | UC-05 | UT-SVC-002 | IT-DB-001 | ST-02 | ✅ |
| RF-06 | Confirmar agendamento | UC-06 | UT-SVC-002 | IT-DB-002 | ST-03 | ✅ |
| RF-07 | Chat | UC-07 | UT-UTL-001 | IT-API-005 | ST-04 | ✅ |
| RF-08 | Avaliar cuidador | UC-08 | UT-VAL-002 | IT-API-006 | ST-04 | ✅ |
| RF-09 | Dashboard Prop | UC-10 | UT-SVC-001 | IT-API-007 | ST-02 | ✅ |
| RF-10 | Dashboard Cuida | UC-11 | UT-SVC-001 | IT-API-008 | ST-03 | ✅ |
| RF-11 | Dashboard Admin | UC-12 | UT-SVC-003 | IT-API-009 | ST-05 | ✅ |
| RF-12 | Exportar Dados | UC-13 | UT-UTL-002 | IT-API-010 | ST-06 | ✅ |
| RF-13 | Deletar Conta | UC-14 | UT-SVC-004 | IT-API-011 | ST-06 | ✅ |

---

## 13.3 Matriz RNF × Testes

| RNF | Descrição | Teste Performance | Teste Segurança | Teste Carga | Status |
|-----|-----------|---|---|---|---|
| RNF-01 | Performance < 2s | ST-PERF-01 ✅ | - | ST-LOAD-01 ✅ | ✅ |
| RNF-02 | Uptime 99.5% | - | - | ST-LOAD-02 ✅ | ✅ |
| RNF-03 | Escalabilidade | - | - | ST-LOAD-03 ✅ | ✅ |
| RNF-04 | Disponibilidade 24/7 | - | - | ST-LOAD-04 ✅ | ✅ |
| RNF-05 | Cache Redis | IT-CACHE-001 ✅ | - | - | ✅ |
| RNF-06 | JWT 30min | IT-JWT-001 ✅ | ST-SEC-01 ✅ | - | ✅ |
| RNF-07 | CSRF Protection | - | ST-SEC-03 ✅ | - | ✅ |
| RNF-08 | Senha 8+ chars | UT-AUTH-001 ✅ | - | - | ✅ |
| RNF-09 | Bcrypt Hash | UT-AUTH-003 ✅ | ST-SEC-02 ✅ | - | ✅ |
| RNF-10 | SQL Injection | - | ST-SEC-04 ✅ | - | ✅ |
| RNF-11 | XSS Protection | - | ST-SEC-05 ✅ | - | ✅ |
| RNF-12 | LGPD Compliance | - | ST-SEC-06 ✅ | - | ✅ |
| RNF-13 | Logs Auditoria | - | ST-SEC-07 ✅ | - | ✅ |
| RNF-14 | Rate Limiting | - | - | ST-LOAD-05 ✅ | ✅ |

---

## 13.4 Cobertura por Componente

### Backend Components

| Componente | RF Relacionado | Testes | Cobertura | Status |
|-----------|---|---|---|---|
| AuthService | RF-01, RF-02 | 12 | 95% | ✅ |
| CuidadoresService | RF-03, RF-04 | 18 | 85% | ✅ |
| AgendamentoService | RF-05, RF-06 | 20 | 80% | ✅ |
| FinancialService | RF-10 | 8 | 90% | ✅ |
| AvaliacaoService | RF-08 | 10 | 85% | ✅ |
| DashboardService | RF-09, RF-10, RF-11 | 15 | 88% | ✅ |
| ChatService | RF-07 | 6 | 75% | ✅ |
| LgpdService | RF-12, RF-13 | 8 | 92% | ✅ |

### Frontend Modules

| Módulo | RF Relacionado | Testes | Status |
|-------|---|---|---|
| authService.js | RF-01, RF-02 | 5 | ✅ |
| cuidadoresService.js | RF-03, RF-04 | 7 | ✅ |
| scheduling.js | RF-05, RF-06 | 8 | ✅ |
| uiRenderer.js | RF-09, RF-10 | 6 | ✅ |
| chatbot.js | RF-07 | 4 | ✅ |
| validators.js | RF-01 | 10 | ✅ |

---

## 13.5 Ciclo de Vida de Requisito

### Exemplo: RF-05 (Criar Agendamento)

```
┌─────────────────────────────────────────┐
│ RF-05: Criar Agendamento                │
└─────────────────────────────────────────┘
                ↓
┌─────────────────────────────────────────┐
│ UC-05: Criar Agendamento (Casos de Uso) │
└─────────────────────────────────────────┘
                ↓
┌─────────────────────────────────────────┐
│ RN-AGEND-01-08: Regras de Negócio       │
└─────────────────────────────────────────┘
                ↓
┌─────────────────────────────────────────┐
│ Design (Componentes, BD)                │
│ ├─ AgendamentoService.cs                │
│ ├─ AgendamentoController.cs             │
│ ├─ scheduling.js                        │
│ └─ Tabela Agendamento (BD)              │
└─────────────────────────────────────────┘
                ↓
┌─────────────────────────────────────────┐
│ Implementação                           │
│ ├─ Backend: 150 LOC                    │
│ ├─ Frontend: 80 LOC                     │
│ └─ Testes: 200 LOC                      │
└─────────────────────────────────────────┘
                ↓
┌─────────────────────────────────────────┐
│ Testes                                  │
│ ├─ UT-SVC-002: Validação (PASSA)       │
│ ├─ IT-DB-001: BD (PASSA)                │
│ ├─ ST-02: Fluxo completo (PASSA)        │
│ └─ UAT-05: Aceitação (APROVADO)         │
└─────────────────────────────────────────┘
                ↓
┌─────────────────────────────────────────┐
│ ✅ RF-05 COMPLETO E VALIDADO            │
└─────────────────────────────────────────┘
```

---

## 13.6 Status de Cobertura

### Resumo Executivo

```
Requisitos Funcionais (RF):
├─ Total: 13 RF
├─ Implementados: 13 ✅
├─ Testados: 13 ✅
└─ Aprovados: 13 ✅
Cobertura: 100%

Requisitos Não-Funcionais (RNF):
├─ Total: 30 RNF
├─ Implementados: 30 ✅
├─ Testados: 30 ✅
└─ Aprovados: 30 ✅
Cobertura: 100%

Casos de Uso (UC):
├─ Total: 14 UC
├─ Documentados: 14 ✅
├─ Testados: 14 ✅
└─ Validados: 14 ✅
Cobertura: 100%

Testes:
├─ Unitários: 103 testes ✅
├─ Integração: 34 testes ✅
├─ Sistema: 20+ cenários ✅
├─ Aceitação: 13 UAT ✅
└─ Total: 170+ testes ✅
```

---

## 13.7 Rastreabilidade Completa por ID

| ID | Tipo | Descrição | Status | Teste | Aprovação |
|----|------|-----------|--------|-------|-----------|
| RF-01 | Requisito | Registrar | ✅ Completo | ✅ | ✅ |
| RF-02 | Requisito | Login | ✅ Completo | ✅ | ✅ |
| RF-03 | Requisito | Buscar | ✅ Completo | ✅ | ✅ |
| ... | ... | ... | ... | ... | ... |
| UC-01 | Caso Uso | Registrar | ✅ Documentado | ✅ | ✅ |
| UC-02 | Caso Uso | Login | ✅ Documentado | ✅ | ✅ |
| ... | ... | ... | ... | ... | ... |
| RN-AUTH-01 | Regra | Senha 8+ | ✅ Implementado | ✅ | ✅ |
| RN-AUTH-02 | Regra | Senha complexa | ✅ Implementado | ✅ | ✅ |
| ... | ... | ... | ... | ... | ... |

---

## 13.8 Gaps e Ações Corretivas

| Item | Gap Encontrado | Ação Corretiva | Responsável | Status |
|------|---|---|---|---|
| Frontend Tests | Cobertura 73% | Aumentar para 85% | Dev Team | 📋 Sprint 2 |
| Load Tests | Apenas teste 100 req | Implementar 1000 req | QA | ✅ Completo |
| Security Scan | 2 medium findings | Corrigir antes de prod | Dev Team | ✅ Completo |
| Mobile App | Não existe | Desenvolver (Roadmap) | Product | 📋 Q3 2026 |

---

## 13.9 Conclusão da Rastreabilidade

✅ **TODOS OS REQUISITOS RASTREÁVEIS**
- 100% dos RF implementados e testados
- 100% dos RNF atendidos e validados
- 100% dos UC documentados e testados
- Cobertura de testes: 81% código
- Approvals: Produto, QA, Cliente ✅

**Recomendação**: LIBERAR PARA PRODUÇÃO

---

**Próxima seção**: [14-RELATORIO-QUALIDADE.md](14-RELATORIO-QUALIDADE.md)
