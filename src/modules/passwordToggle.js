/**
 * Módulo de Toggle de Senha
 * Gerencia visualização/ocultação de campos de senha
 */

class PasswordToggle {
  /**
   * Inicializa todos os toggle de senha da página
   */
  static init() {
    this.attachEventListeners();
  }

  /**
   * Alterna visibilidade de um campo de senha
   */
  static toggle(inputId, buttonId) {
    const input = document.getElementById(inputId);
    const button = document.getElementById(buttonId);

    if (!input || !button) {
      console.warn(`Elementos não encontrados: ${inputId}, ${buttonId}`);
      return;
    }

    const icon = button.querySelector('i');
    if (!icon) {
      console.warn(`Ícone não encontrado em ${buttonId}`);
      return;
    }

    if (input.type === 'password') {
      input.type = 'text';
      icon.classList.remove('fa-eye');
      icon.classList.add('fa-eye-slash');
    } else {
      input.type = 'password';
      icon.classList.remove('fa-eye-slash');
      icon.classList.add('fa-eye');
    }
  }

  /**
   * Anexa event listeners a todos os botões de toggle
   */
  static attachEventListeners() {
    const toggleButtons = {
      toggleRegSenha: 'regSenha',
      toggleRegConfirmaSenha: 'regConfirmaSenha',
      toggleLoginSenha: 'loginSenha'
    };

    Object.entries(toggleButtons).forEach(([buttonId, inputId]) => {
      const button = document.getElementById(buttonId);
      if (button) {
        button.addEventListener('click', (e) => {
          e.preventDefault();
          this.toggle(inputId, buttonId);
        });
      }
    });
  }
}

export { PasswordToggle };
