/**
 * Main - Arquivo de Inicialização Principal
 * Carrega todos os módulos e inicializa a aplicação
 */

import { CuidadoresService } from './services/cuidadoresService.js';
import { AuthService } from './services/authService.js';
import { PasswordToggle } from './modules/passwordToggle.js';
import { Navigation } from './modules/navigation.js';
import { ChatBot } from './modules/chatbot.js';
import { Scheduling } from './modules/scheduling.js';
import { UIRenderer } from './modules/uiRenderer.js';
import { AuthForms } from './modules/authForms.js';

/**
 * Inicializa toda a aplicação
 */
async function initializeApp() {
  console.log('🚀 Inicializando PetConexão...');

  try {
    // 1. Inicializar AOS (Animate On Scroll)
    if (typeof AOS !== 'undefined') {
      AOS.init({
        duration: 1000,
        once: true,
        offset: 100
      });
      console.log('✅ AOS inicializado');
    }

    // 2. Configurar autenticação
    const usuario = AuthService.getUser();
    if (usuario) {
      UIRenderer.atualizarNavbarUsuario(usuario);
      console.log('✅ Usuário autenticado:', usuario.nome);
    }

    // 3. Carregar cuidadores
    const cuidadores = await CuidadoresService.listar();
    UIRenderer.renderizarCuidadores(cuidadores);
    console.log('✅ Cuidadores carregados:', cuidadores.length);

    // 4. Carregar depoimentos
    UIRenderer.renderizarDepoimentos();
    console.log('✅ Depoimentos carregados');

    // 5. Inicializar formulários
    AuthForms.init();
    AuthForms.setupAdminReset();
    console.log('✅ Formulários inicializados');

    // 6. Inicializar toggle de senha
    PasswordToggle.init();
    console.log('✅ Toggle de senha inicializado');

    // 7. Inicializar navegação
    Navigation.init();
    console.log('✅ Navegação inicializada');

    // 8. Inicializar agendamento
    Scheduling.init();
    console.log('✅ Agendamento inicializado');

    // 9. Inicializar chatbot
    const chatBot = new ChatBot();
    chatBot.init();
    console.log('✅ Chatbot inicializado');

    // 10. Expor funções globais para serem acessíveis do HTML
    window.UIRenderer = UIRenderer;
    window.Scheduling = Scheduling;
    window.AuthService = AuthService;

    console.log('✅ PetConexão inicializado com sucesso!');
  } catch (error) {
    console.error('❌ Erro ao inicializar aplicação:', error);
  }
}

// Aguardar DOM estar pronto
if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', initializeApp);
} else {
  initializeApp();
}

// Expose modules for debugging
if (process.env.NODE_ENV === 'development') {
  window.__modules__ = {
    CuidadoresService,
    AuthService,
    UIRenderer,
    Scheduling
  };
}
