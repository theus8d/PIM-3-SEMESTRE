/**
 * Módulo de Agendamento/Scheduling
 * Gerencia criação e validação de agendamentos
 */

import { CuidadoresService } from '../services/cuidadoresService.js';
import { AuthService } from '../services/authService.js';

class Scheduling {
  /**
   * Inicializa event listeners de agendamento
   */
  static init() {
    this.setupAgendamentoForm();
    this.setupPagamentoForm();
  }

  /**
   * Configura formulário de agendamento
   */
  static setupAgendamentoForm() {
    const form = document.getElementById('agendamentoForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      await this.handleAgendamento(form);
    });
  }

  /**
   * Configura formulário de pagamento
   */
  static setupPagamentoForm() {
    const form = document.getElementById('pagamentoForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      await this.handlePagamento(form);
    });
  }

  /**
   * Abre modal de agendamento para um cuidador
   */
  static abrirAgendamento(cuidadorId) {
    // Verificar se usuário está logado
    if (!AuthService.isAuthenticated()) {
      alert('Você precisa estar logado para agendar.');
      const loginModal = new bootstrap.Modal(
        document.getElementById('loginModal')
      );
      loginModal.show();
      return;
    }

    // Armazenar ID do cuidador para usar no submit
    const form = document.getElementById('agendamentoForm');
    if (form) {
      form.dataset.cuidadorId = cuidadorId;
    }

    // Abrir modal
    const agendamentoModal = new bootstrap.Modal(
      document.getElementById('agendamentoModal')
    );
    agendamentoModal.show();
  }

  /**
   * Processa agendamento
   */
  static async handleAgendamento(form) {
    const data = document.getElementById('agendamentoData').value;
    const hora = document.getElementById('agendamentoHora').value;
    const servico = document.getElementById('agendamentoServico').value;
    const cuidadorId = form.dataset.cuidadorId;
    const errorDiv = document.getElementById('agendamentoError');

    try {
      // Validações
      if (!data || !hora || !servico) {
        throw new Error('Preencha todos os campos obrigatórios.');
      }

      // Obter cuidador
      const cuidador = await CuidadoresService.obterPerfil(cuidadorId);

      // Validar disponibilidade
      if (!CuidadoresService.validarDisponibilidade(cuidador, data)) {
        throw new Error(
          'Data indisponível. Por favor, escolha outra data.'
        );
      }

      // Limpar erro
      errorDiv.classList.add('d-none');

      // Notificar sucesso
      alert('Solicitação enviada! Aguarde a confirmação do cuidador.');

      // Fechar modal de agendamento
      const agendamentoModal = bootstrap.Modal.getInstance(
        document.getElementById('agendamentoModal')
      );
      agendamentoModal.hide();

      // Abrir modal de pagamento
      setTimeout(() => {
        this.abrirModalPagamento(cuidador.preco);
      }, 500);
    } catch (error) {
      errorDiv.classList.remove('d-none');
      errorDiv.textContent = error.message;
    }
  }

  /**
   * Abre modal de pagamento
   */
  static abrirModalPagamento(preco) {
    const valorTotal = document.getElementById('valorTotal');
    if (valorTotal) {
      valorTotal.innerText = `R$ ${preco},00`;
    }

    const pagamentoModal = new bootstrap.Modal(
      document.getElementById('pagamentoModal')
    );
    pagamentoModal.show();
  }

  /**
   * Processa pagamento
   */
  static async handlePagamento(form) {
    try {
      // Simular processamento
      alert('Pagamento realizado com sucesso! O cuidador foi notificado.');

      // Fechar modal
      const pagamentoModal = bootstrap.Modal.getInstance(
        document.getElementById('pagamentoModal')
      );
      pagamentoModal.hide();

      // Limpar formulário
      form.reset();
    } catch (error) {
      console.error('Erro ao processar pagamento:', error);
      alert('Erro ao processar pagamento. Tente novamente.');
    }
  }

  /**
   * Cancela agendamento
   */
  static async cancelarAgendamento(agendamentoId) {
    if (!confirm('Tem certeza que deseja cancelar este agendamento?')) {
      return;
    }

    try {
      // Simular cancelamento
      alert('Agendamento cancelado com sucesso. Reembolso será processado em 3-5 dias.');
    } catch (error) {
      console.error('Erro ao cancelar agendamento:', error);
      alert('Erro ao cancelar agendamento. Tente novamente.');
    }
  }

  /**
   * Valida data de agendamento
   */
  static validarData(dataStr) {
    const data = new Date(dataStr);
    const hoje = new Date();
    hoje.setHours(0, 0, 0, 0);

    return data >= hoje;
  }
}

export { Scheduling };
