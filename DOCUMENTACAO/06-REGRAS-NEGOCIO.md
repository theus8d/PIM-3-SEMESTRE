# 📏 6. REGRAS DE NEGÓCIO

## 6.1 Regras de Autenticação

| Regra | Descrição | Validação |
|-------|-----------|-----------|
| **RN-AUTH-01** | Senha deve ter mínimo 8 caracteres | RegEx: `^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)` |
| **RN-AUTH-02** | Senha deve conter maiúscula, minúscula e número | Validação em backend e frontend |
| **RN-AUTH-03** | Email deve ser único no sistema | Unique constraint no BD |
| **RN-AUTH-04** | Token JWT expira em 30 minutos | ClockSkew = 0, exp check rigoroso |
| **RN-AUTH-05** | Refresh token expira em 7 dias | Validação de expiração |
| **RN-AUTH-06** | Máximo 5 tentativas de login falhadas | Lock de 15 minutos após tentativas |
| **RN-AUTH-07** | Conta requer validação de email | Código 6 dígitos via email |
| **RN-AUTH-08** | Novo login invalida refresh tokens antigos | Cada novo login gera novo pair |

---

## 6.2 Regras de Perfis

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-PROF-01** | Cuidador deve ter CEP válido | Busca geográfica funciona |
| **RN-PROF-02** | Foto de perfil deve ser JPG/PNG | Validação de upload |
| **RN-PROF-03** | Tamanho máximo de foto: 5MB | Compressão automática |
| **RN-PROF-04** | Cuidador pode ter múltiplas especialidades | Filtro de busca |
| **RN-PROF-05** | Preço mínimo: R$ 30.00 | Validação de input |
| **RN-PROF-06** | Preço máximo: R$ 500.00 | Validação de input |
| **RN-PROF-07** | Descrição máximo 1000 caracteres | TextArea com limit |
| **RN-PROF-08** | Experiência expressa em anos | Tipo inteiro, mínimo 0 |

---

## 6.3 Regras de Agendamento

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-AGEND-01** | Agendamento deve ter mínimo 24h de antecedência | Validação de data |
| **RN-AGEND-02** | Data início deve ser menor que data fim | Validação de intervalo |
| **RN-AGEND-03** | Cuidador não pode ter agendamentos sobrepostos | Check de disponibilidade |
| **RN-AGEND-04** | Agendamento sem resposta expira em 48h | Cancelamento automático |
| **RN-AGEND-05** | Proprietário pode cancelar até 24h antes | Lock de cancelamento |
| **RN-AGEND-06** | Cuidador pode cancelar com justificativa | Audit de cancelamentos |
| **RN-AGEND-07** | Cancelamento < 24h gera multa de 10% | Desconto aplicado |
| **RN-AGEND-08** | Agendamento concluído cria obrigação de avaliação | Notificação após 24h |

---

## 6.4 Regras de Avaliação

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-AVAL-01** | Rating deve estar entre 1-5 estrelas | Dropdown select |
| **RN-AVAL-02** | Comentário máximo 500 caracteres | TextArea com limit |
| **RN-AVAL-03** | Apenas proprietário pode avaliar após agendamento | Permissão verificada |
| **RN-AVAL-04** | Avaliação não pode ser deletada (apenas arquivada) | Soft delete no BD |
| **RN-AVAL-05** | Cuidador pode responder avaliações | Comentário de resposta |
| **RN-AVAL-06** | Rating é média das últimas 50 avaliações | Cálculo ponderado |
| **RN-AVAL-07** | Avaliação inapropriada pode ser reportada | Moderação manual |
| **RN-AVAL-08** | Mínimo 5 avaliações para cuidador ser recomendado | Badge de "Recomendado" |

---

## 6.5 Regras Financeiras

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-FIN-01** | Comissão PetConexão: 10% do valor | Desconto automático |
| **RN-FIN-02** | Pagamento mínimo: R$ 10.00 | Validação |
| **RN-FIN-03** | Cuidador recebe 90% do valor do agendamento | Cálculo automático |
| **RN-FIN-04** | Saque mínimo: R$ 100.00 | Acumulação de ganhos |
| **RN-FIN-05** | Saque máximo: R$ 10.000.00 por semana | Limite por proteção |
| **RN-FIN-06** | Taxa de transferência: isenta | Benefício |
| **RN-FIN-07** | Pagamento processado em D+2 | SLA de pagamento |

---

## 6.6 Regras LGPD e Privacidade

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-LGPD-01** | Dados podem ser exportados em 15 dias | Direito do usuário |
| **RN-LGPD-02** | Dados podem ser deletados em 15 dias | Direito ao esquecimento |
| **RN-LGPD-03** | Consentimento deve ser explícito | Checkbox não pré-selecionado |
| **RN-LGPD-04** | Dados de menores: consentimento dos pais | Verificação de idade |
| **RN-LGPD-05** | Retenção de dados: máximo 2 anos após inatividade | Limpeza automática |
| **RN-LGPD-06** | Auditoria completa de acessos | Log imutável |

---

## 6.7 Regras de Segurança

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-SEG-01** | Toda requisição deve ter CSRF token | Validation middleware |
| **RN-SEG-02** | Logs de auditoria imutáveis | Append-only |
| **RN-SEG-03** | IP bloqueado após 10 falhas de login em 1h | Rate limiting |
| **RN-SEG-04** | Arquivo de foto escaneado por antivírus | VirusTotal API |
| **RN-SEG-05** | Nenhum dado sensível em logs | Mascaramento |
| **RN-SEG-06** | Timeout de sessão: 30 minutos inativo | Logout automático |
| **RN-SEG-07** | Força reCAPTCHA em login suspeito | Score > 0.7 |

---

## 6.8 Regras de Qualidade e Integridade

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-QUAL-01** | CEP deve ser validado com ViaCEP | Autocomplete de endereço |
| **RN-QUAL-02** | Coordenadas geográficas validadas | Mapa integrado |
| **RN-QUAL-03** | Telefone deve passar validação | Formato DD 9XXXX-XXXX |
| **RN-QUAL-04** | Email validado com teste de envio | Confirmação necessária |
| **RN-QUAL-05** | Duplicação de agendamento impedida | Check de chave composta |

---

## 6.9 Regras de Comunicação

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-COM-01** | Mensagens privadas entre usuários | Criptografia em trânsito |
| **RN-COM-02** | Histórico de chat por 1 ano | Retenção configurável |
| **RN-COM-03** | Notificação automática de novo agendamento | Email + SMS + In-app |
| **RN-COM-04** | Aviso 24h antes de agendamento | Lembretes automáticos |
| **RN-COM-05** | Feedback após conclusão de agendamento | Solicitar avaliação |

---

## 6.10 Regras de Restrição de Acesso

| Regra | Descrição | Impacto |
|-------|-----------|--------|
| **RN-ACESS-01** | Proprietário vê apenas seus agendamentos | Filter por userId |
| **RN-ACESS-02** | Cuidador vê apenas seus agendamentos | Filter por cuidadorId |
| **RN-ACESS-03** | Mensagens apenas entre participantes | Validação de autorização |
| **RN-ACESS-04** | Admin vê tudo (com auditoria) | Log de acesso admin |
| **RN-ACESS-05** | Perfil público limitado para cuidador | Sem dados financeiros |
| **RN-ACESS-06** | Email e telefone mascarados de estranhos | Exibição segura |

---

## 6.11 Exceções e Restrições Especiais

| Situação | Regra | Ação |
|----------|-------|------|
| Cuidador com < 4.0 estrelas | Suspensão automática | 30 dias de análise |
| Proprietário com 3+ cancelamentos | Aviso e supervisão | Validação manual |
| Chargeback de pagamento | Bloqueio total | Contato administrativo |
| Abuso de avaliação (spam) | Remoção de avaliação | Ban temporário |
| Violação de LGPD | Multa automática | Notificação |

---

**Próxima seção**: [07-CASOS-USO.md](07-CASOS-USO.md)
