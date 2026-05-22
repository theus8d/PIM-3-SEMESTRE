/**
 * Módulo de Formulários de Autenticação
 * Gerencia submit de login, cadastro, validação de email, etc
 */

import { AuthService } from '../services/authService.js';
import { CepService } from '../utils/cepService.js';
import { UIRenderer } from './uiRenderer.js';

class AuthForms {
  /**
   * Inicializa todos os formulários de autenticação
   */
  static init() {
    this.setupRegisterForm();
    this.setupValidateEmailForm();
    this.setupLoginForm();
    this.setupForgotPasswordForm();
    this.setupCepListener();
  }

  /**
   * Configura formulário de cadastro
   */
  static setupRegisterForm() {
    const form = document.getElementById('registerForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      await this.handleRegister(form);
    });
  }

  /**
   * Processa cadastro
   */
  static async handleRegister(form) {
    const nome = document.getElementById('regNome')?.value;
    const email = document.getElementById('regEmail')?.value;
    const senha = document.getElementById('regSenha')?.value;
    const confirma = document.getElementById('regConfirmaSenha')?.value;
    const errorDiv = document.getElementById('registerError');
    const btnSubmit = form.querySelector('button[type="submit"]');

    try {
      // Validações locais
      if (!nome || !email || !senha || !confirma) {
        throw new Error('Preencha todos os campos obrigatórios.');
      }

      if (senha !== confirma) {
        throw new Error('As senhas não conferem.');
      }

      // Usar serviço de auth
      await AuthService.cadastro(nome, email, senha);

      // Sucesso
      alert('Cadastro realizado com sucesso! Você pode fazer login agora.');
      const modal = bootstrap.Modal.getInstance(
        document.getElementById('registerModal')
      );
      modal.hide();

      errorDiv.classList.add('d-none');
      form.reset();
    } catch (error) {
      errorDiv.classList.remove('d-none');
      errorDiv.textContent = error.message;
    } finally {
      btnSubmit.disabled = false;
      btnSubmit.innerHTML = 'Registrar';
    }
  }

  /**
   * Configura formulário de validação de email
   */
  static setupValidateEmailForm() {
    const form = document.getElementById('validarEmailForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      await this.handleValidateEmail(form);
    });
  }

  /**
   * Processa validação de email
   */
  static async handleValidateEmail(form) {
    const codigo = document.getElementById('codigoValidacao')?.value;
    const email = document.getElementById('emailEnviado')?.textContent;
    const errorDiv = document.getElementById('validacaoError');
    const btnSubmit = form.querySelector('button[type="submit"]');

    try {
      if (!codigo || !email) {
        throw new Error('Código de validação é obrigatório.');
      }

      await AuthService.validarEmail(email, codigo);

      alert('E-mail validado com sucesso! Faça o login.');
      const modal = bootstrap.Modal.getInstance(
        document.getElementById('validarEmailModal')
      );
      modal.hide();

      errorDiv.classList.add('d-none');
    } catch (error) {
      errorDiv.classList.remove('d-none');
      errorDiv.textContent = error.message;
    } finally {
      btnSubmit.disabled = false;
    }
  }

  /**
   * Configura formulário de login
   */
  static setupLoginForm() {
    const form = document.getElementById('loginForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      await this.handleLogin(form);
    });

    // Link de esquecimento de senha
    const forgotLink = document.getElementById('esqueciSenha');
    if (forgotLink) {
      forgotLink.addEventListener('click', (e) => {
        e.preventDefault();
        const loginModal = bootstrap.Modal.getInstance(
          document.getElementById('loginModal')
        );
        loginModal.hide();

        setTimeout(() => {
          const forgotModal = new bootstrap.Modal(
            document.getElementById('esqueciSenhaModal')
          );
          forgotModal.show();
        }, 500);
      });
    }
  }

  /**
   * Processa login
   */
  static async handleLogin(form) {
    const email = document.getElementById('loginEmail')?.value;
    const senha = document.getElementById('loginSenha')?.value;
    const errorDiv = document.getElementById('loginError');
    const btnSubmit = form.querySelector('button[type="submit"]');

    try {
      btnSubmit.disabled = true;
      btnSubmit.innerHTML =
        '<span class="spinner-border spinner-border-sm me-2"></span>Entrando...';

      const result = await AuthService.login(email, senha);

      errorDiv.classList.add('d-none');
      alert(`Bem-vindo, ${result.usuario.nome}!`);

      const modal = bootstrap.Modal.getInstance(
        document.getElementById('loginModal')
      );
      modal.hide();

      // Atualizar navbar
      UIRenderer.atualizarNavbarUsuario(result.usuario);

      // Recarregar página após 1s
      setTimeout(() => {
        window.location.reload();
      }, 1000);
    } catch (error) {
      errorDiv.classList.remove('d-none');
      errorDiv.textContent = error.message;
    } finally {
      btnSubmit.disabled = false;
      btnSubmit.innerHTML = 'Entrar';
    }
  }

  /**
   * Configura formulário de recuperação de senha
   */
  static setupForgotPasswordForm() {
    const form = document.getElementById('esqueciSenhaForm');
    if (!form) return;

    form.addEventListener('submit', async (e) => {
      e.preventDefault();
      await this.handleForgotPassword(form);
    });
  }

  /**
   * Processa esquecimento de senha
   */
  static async handleForgotPassword(form) {
    const email = document.getElementById('recuperarEmail')?.value;
    const errorDiv = document.getElementById('recuperarError');
    const btnSubmit = form.querySelector('button[type="submit"]');

    try {
      btnSubmit.disabled = true;

      await AuthService.esqueciSenha(email);

      alert(`Um link de recuperação foi enviado para ${email}.`);
      const modal = bootstrap.Modal.getInstance(
        document.getElementById('esqueciSenhaModal')
      );
      modal.hide();

      form.reset();
    } catch (error) {
      errorDiv.classList.remove('d-none');
      errorDiv.textContent = error.message;
    } finally {
      btnSubmit.disabled = false;
    }
  }

  /**
   * Configura listener de CEP (auto-preenche endereço)
   */
  static setupCepListener() {
    const cepInput = document.getElementById('regCep');
    if (!cepInput) return;

    cepInput.addEventListener('blur', async function () {
      const cep = this.value;
      if (!cep || cep.length < 8) return;

      try {
        CepService.preencherFormulario(cep);
      } catch (error) {
        console.error('Erro ao buscar CEP:', error);
      }
    });
  }

  /**
   * Expor função de reset de bloqueio admin para console
   */
  static setupAdminReset() {
    window.resetarBloqueioAdmin = (email = null) => {
      AuthService.resetarBloqueioAdmin(email);
      alert('✅ Bloqueio removido! Tente fazer login novamente.');
    };
  }
}

export { AuthForms };
