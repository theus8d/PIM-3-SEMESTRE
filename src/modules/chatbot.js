/**
 * Módulo de Chatbot
 * Gerencia interações de chat com o usuário
 */

class ChatBot {
  constructor() {
    this.chatbotIcon = document.getElementById('chatbotIcon');
    this.chatbotBox = document.getElementById('chatbotBox');
    this.closeChat = document.getElementById('closeChat');
    this.sendChat = document.getElementById('sendChat');
    this.chatInput = document.getElementById('chatInput');
    this.chatMessages = document.getElementById('chatMessages');

    this.responses = this.getResponses();
  }

  /**
   * Inicializa o chatbot
   */
  init() {
    if (!this.chatbotIcon) {
      console.warn('Elementos do chatbot não encontrados');
      return;
    }

    // Event listeners
    this.chatbotIcon.addEventListener('click', () => this.toggle());
    this.closeChat.addEventListener('click', () => this.close());
    this.sendChat.addEventListener('click', () => this.sendMessage());
    this.chatInput.addEventListener('keypress', (e) => {
      if (e.key === 'Enter') this.sendMessage();
    });
  }

  /**
   * Alterna visibilidade do chatbot
   */
  toggle() {
    this.chatbotBox.classList.toggle('active');
  }

  /**
   * Fecha o chatbot
   */
  close() {
    this.chatbotBox.classList.remove('active');
  }

  /**
   * Envia mensagem do usuário
   */
  sendMessage() {
    const msg = this.chatInput.value.trim();
    if (!msg) return;

    // Adicionar mensagem do usuário
    this.addMessage(msg, 'user');
    this.chatInput.value = '';

    // Simular resposta após delay
    setTimeout(() => {
      const response = this.getResponse(msg);
      this.addMessage(response, 'bot');
    }, 500);
  }

  /**
   * Adiciona mensagem ao chat
   */
  addMessage(text, sender) {
    const msgDiv = document.createElement('div');
    msgDiv.classList.add('message', sender);
    msgDiv.innerHTML = `<p>${this.escapeHtml(text)}</p>`;
    this.chatMessages.appendChild(msgDiv);
    this.chatMessages.scrollTop = this.chatMessages.scrollHeight;
  }

  /**
   * Obtém resposta baseada em palavras-chave
   */
  getResponse(userMessage) {
    const lowerMsg = userMessage.toLowerCase();

    // Buscar por palavras-chave
    for (const [keywords, response] of Object.entries(this.responses)) {
      const keywordList = keywords.split('|');
      if (keywordList.some(keyword => lowerMsg.includes(keyword))) {
        // Se há múltiplas respostas, retornar uma aleatória
        return Array.isArray(response)
          ? response[Math.floor(Math.random() * response.length)]
          : response;
      }
    }

    // Resposta padrão
    return this.responses.default;
  }

  /**
   * Define respostas do chatbot
   */
  getResponses() {
    return {
      'serviço|servicos': 'Oferecemos hospedagem, creche e passeios. Qual você gostaria de saber mais?',
      'cadastro|criar conta|registrar': 'Para se cadastrar, clique no botão "Cadastrar" no menu superior e preencha seus dados.',
      'cuidador|procurar cuidador|encontrar': 'Temos diversos cuidadores cadastrados. Use a busca por cidade para encontrar perto de você.',
      'preço|preco|valor|quanto custa': 'Os preços variam por cuidador e tipo de serviço. Acesse o perfil do cuidador para ver valores.',
      'agendamento|agendar|marcar': 'Para agendar, selecione um cuidador e clique em "Solicitar serviço". Escolha a data e tipo de serviço.',
      'pagamento|pagar': 'Aceitamos diversos métodos de pagamento. O pagamento é realizado após confirmar o agendamento.',
      'segurança|seguro|confiança': 'Todos os cuidadores são verificados e avaliados. Seus dados estão protegidos com criptografia.',
      'cancelar|desistir|devolver': 'Você pode cancelar agendamentos até 24 horas antes. Reembolsos serão processados em 3-5 dias.',
      'obrigado|valeu|thanks': 'Por nada! Estou sempre aqui para ajudar. 😊',
      'oi|olá|opa|eae': 'Olá! 👋 Como posso ajudá-lo?',
      'default': 'Desculpe, não entendi. Posso ajudar com informações sobre serviços, cadastro ou cuidadores. Digite uma pergunta!'
    };
  }

  /**
   * Escapa caracteres HTML
   */
  escapeHtml(text) {
    const map = {
      '&': '&amp;',
      '<': '&lt;',
      '>': '&gt;',
      '"': '&quot;',
      "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, m => map[m]);
  }
}

export { ChatBot };
