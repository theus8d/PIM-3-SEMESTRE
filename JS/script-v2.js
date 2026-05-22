// script-v2.js - PetConexão com Integração Real à API

// ==================== CONFIGURAÇÃO ====================
const API_BASE_URL = 'http://localhost:5000/api/v1';
const TOKEN_KEY = 'petconexao_token';
let usuarioLogado = null;
let cuidadoresCache = [];

// ==================== UTILITY FUNCTIONS ====================
function getToken() {
    return sessionStorage.getItem(TOKEN_KEY);
}

function setToken(token) {
    sessionStorage.setItem(TOKEN_KEY, token);
    usuarioLogado = parseJWT(token);
}

function removeToken() {
    sessionStorage.removeItem(TOKEN_KEY);
    usuarioLogado = null;
}

function parseJWT(token) {
    try {
        const base64Url = token.split('.')[1];
        const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(atob(base64).split('').map(c => {
            return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(''));
        return JSON.parse(jsonPayload);
    } catch (e) {
        console.error('Erro ao fazer parse do JWT:', e);
        removeToken();
        return null;
    }
}

function isTokenExpired(token) {
    const payload = parseJWT(token);
    if (!payload || !payload.exp) return true;
    return Date.now() >= payload.exp * 1000;
}

async function apiCall(endpoint, options = {}) {
    const token = getToken();
    
    // Verificar se token expirou
    if (token && isTokenExpired(token)) {
        removeToken();
        alert('Sessão expirada. Faça login novamente.');
        new bootstrap.Modal(document.getElementById('loginModal')).show();
        throw new Error('Token expirado');
    }
    
    const headers = {
        'Content-Type': 'application/json',
        ...options.headers
    };
    
    // Adicionar Authorization header se tiver token
    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }
    
    const config = {
        ...options,
        headers
    };
    
    try {
        const response = await fetch(`${API_BASE_URL}${endpoint}`, config);
        const data = await response.json();
        
        if (!response.ok) {
            if (response.status === 429) {
                throw new Error('Muitas tentativas de login. Tente novamente más tarde.');
            }
            throw new Error(data.mensagem || data.message || 'Erro na requisição');
        }
        
        return data;
    } catch (error) {
        console.error(`Erro ao chamar ${endpoint}:`, error);
        throw error;
    }
}

// ==================== INICIALIZAÇÃO ====================
document.addEventListener('DOMContentLoaded', () => {
    AOS.init({
        duration: 1000,
        once: true,
        offset: 100
    });
    
    // Restaurar usuário logado se tiver token válido
    const token = getToken();
    if (token && !isTokenExpired(token)) {
        usuarioLogado = parseJWT(token);
        updateNavbarLogin();
    }
    
    // Carregar cuidadores
    carregarCuidadores();
    
    // Setup de event listeners
    setupEventListeners();
});

function updateNavbarLogin() {
    const btnLogin = document.querySelector('.btn-login');
    if (usuarioLogado) {
        btnLogin.innerHTML = `<i class="fas fa-user"></i> ${usuarioLogado.name || 'Usuário'}`;
        btnLogin.onclick = showLogoutMenu;
    }
}

function showLogoutMenu() {
    const token = getToken();
    if (token) {
        const logout = confirm('Deseja fazer logout?');
        if (logout) {
            removeToken();
            location.reload();
        }
    }
}

// ==================== CADASTRO ====================
async function handleCadastro(event) {
    event.preventDefault();
    
    const nome = document.getElementById('regNome').value;
    const email = document.getElementById('regEmail').value;
    const senha = document.getElementById('regSenha').value;
    const confirma = document.getElementById('regConfirmaSenha').value;
    const telefone = document.getElementById('regTelefone')?.value || '';
    const errorDiv = document.getElementById('registerError');
    
    // Validações
    if (!nome || !email || !senha) {
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = '❌ Preencha todos os campos obrigatórios.';
        return;
    }
    
    if (senha !== confirma) {
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = '❌ As senhas não conferem.';
        return;
    }
    
    if (senha.length < 8) {
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = '❌ Senha deve ter no mínimo 8 caracteres.';
        return;
    }
    
    try {
        const novoUsuario = {
            nome,
            email,
            senha,
            telefone,
            dataNascimento: document.getElementById('regDataNascimento')?.value || null
        };
        
        const response = await apiCall('/usuarios/cadastro', {
            method: 'POST',
            body: JSON.stringify(novoUsuario)
        });
        
        alert('✅ Cadastro realizado com sucesso! Faça o login.');
        bootstrap.Modal.getInstance(document.getElementById('registerModal')).hide();
        document.getElementById('registerForm').reset();
        
    } catch (error) {
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = `❌ ${error.message}`;
    }
}

// ==================== LOGIN ====================
async function handleLogin(event) {
    event.preventDefault();
    
    const email = document.getElementById('loginEmail').value;
    const senha = document.getElementById('loginSenha').value;
    const errorDiv = document.getElementById('loginError');
    
    if (!email || !senha) {
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = '❌ Digite e-mail e senha.';
        return;
    }
    
    try {
        const response = await apiCall('/usuarios/login', {
            method: 'POST',
            body: JSON.stringify({ email, senha })
        });
        
        // Salvar token
        setToken(response.accessToken);
        updateNavbarLogin();
        
        alert(`✅ Bem-vindo, ${usuarioLogado.name}!`);
        bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
        document.getElementById('loginForm').reset();
        
    } catch (error) {
        errorDiv.classList.remove('d-none');
        if (error.message.includes('Muitas tentativas')) {
            errorDiv.textContent = error.message;
        } else {
            errorDiv.textContent = '❌ Usuário ou senha inválidos';
        }
    }
}

// ==================== CUIDADORES ====================
async function carregarCuidadores() {
    try {
        const response = await apiCall('/cuidadores');
        cuidadoresCache = response.data || response;
        renderizarCuidadores();
    } catch (error) {
        console.error('Erro ao carregar cuidadores:', error);
        // Fallback para dados demo
        mostrarFallbackCuidadores();
    }
}

function renderizarCuidadores() {
    const container = document.getElementById('cuidadoresContainer');
    if (!container) return;
    
    container.innerHTML = '';
    
    (cuidadoresCache.slice(0, 6) || []).forEach(cuidador => {
        const card = document.createElement('div');
        card.className = 'col-md-6 col-lg-4 mb-4';
        card.innerHTML = `
            <div class="sitter-card">
                <div class="sitter-img">
                    <img src="https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=500&h=500&fit=crop" alt="${cuidador.nome}">
                </div>
                <div class="sitter-content">
                    <h5>${cuidador.nome}</h5>
                    <p class="sitter-location"><i class="fas fa-map-marker-alt"></i> ${cuidador.cidade}</p>
                    <div class="sitter-stars">
                        <i class="fas fa-star"></i>
                        <i class="fas fa-star"></i>
                        <i class="fas fa-star"></i>
                        <i class="fas fa-star"></i>
                        <i class="fas fa-star-half-alt"></i>
                        <span class="sitter-rating">${cuidador.avaliacao || 4.5}</span>
                    </div>
                    <p class="sitter-about">${cuidador.descricao}</p>
                    <p class="sitter-price">R$ ${cuidador.preco}/noite</p>
                    <button class="sitter-btn" onclick="abrirPerfilCuidador(${cuidador.id})">Ver Perfil</button>
                </div>
            </div>
        `;
        container.appendChild(card);
    });
}

function mostrarFallbackCuidadores() {
    // Dados de demo se API falhar
    const fallbackCuidadores = [
        { id: 1, nome: 'Carlos Oliveira', cidade: 'São Paulo, SP', preco: 50, avaliacao: 4.5, descricao: 'Amante de animais com 10 anos de experiência' },
        { id: 2, nome: 'Ana Silva', cidade: 'Rio de Janeiro, RJ', preco: 60, avaliacao: 5, descricao: 'Veterinária profissional' },
        { id: 3, nome: 'Pedro Santos', cidade: 'Belo Horizonte, MG', preco: 45, avaliacao: 4, descricao: 'Especialista em passeios' }
    ];
    cuidadoresCache = fallbackCuidadores;
    renderizarCuidadores();
}

async function abrirPerfilCuidador(id) {
    try {
        const response = await apiCall(`/cuidadores/${id}`);
        const cuidador = response.data || response;
        
        // Construir HTML do perfil
        const estrelasInt = Math.floor(cuidador.avaliacao || 4.5);
        let estrelasHtml = '';
        for (let i = 1; i <= 5; i++) {
            if (i <= estrelasInt) estrelasHtml += '<i class="fas fa-star text-warning"></i>';
            else estrelasHtml += '<i class="far fa-star text-warning"></i>';
        }
        
        const contatoHtml = usuarioLogado ? 
            `<div class="mt-3">
                <a href="https://wa.me/5511999999999" target="_blank" class="contact-btn" style="color:#fff"><i class="fab fa-whatsapp"></i> WhatsApp</a>
                <a href="tel:11999999999" class="contact-btn phone-btn" style="color:#fff"><i class="fas fa-phone"></i> Ligar</a>
            </div>` :
            `<div class="alert alert-info">Faça login para ver os contatos e agendar.</div>`;
        
        const perfilHtml = `
            <div class="row">
                <div class="col-md-4">
                    <img src="https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=500&h=500&fit=crop" class="img-fluid rounded">
                </div>
                <div class="col-md-8">
                    <h3>${cuidador.nome}</h3>
                    <p><i class="fas fa-map-marker-alt text-primary"></i> ${cuidador.cidade}</p>
                    <div class="mb-2">${estrelasHtml} (${cuidador.avaliacao || 'N/A'} avaliações)</div>
                    <p><strong>Sobre:</strong> ${cuidador.descricao}</p>
                    <p><strong>Preço:</strong> R$ ${cuidador.preco}/noite</p>
                    ${contatoHtml}
                    ${usuarioLogado ? `<button class="btn btn-primary mt-3" onclick="abrirAgendamento(${cuidador.id})">Solicitar serviço</button>` : ''}
                </div>
            </div>
        `;
        
        document.getElementById('perfilCuidadorBody').innerHTML = perfilHtml;
        new bootstrap.Modal(document.getElementById('perfilCuidadorModal')).show();
        
    } catch (error) {
        alert('Erro ao carregar perfil do cuidador: ' + error.message);
    }
}

// ==================== AGENDAMENTO ====================
async function abrirAgendamento(cuidadorId) {
    if (!usuarioLogado) {
        alert('Você precisa estar logado para agendar.');
        new bootstrap.Modal(document.getElementById('loginModal')).show();
        return;
    }
    document.getElementById('agendamentoForm').dataset.cuidadorId = cuidadorId;
    new bootstrap.Modal(document.getElementById('agendamentoModal')).show();
}

async function handleAgendamento(event) {
    event.preventDefault();
    
    if (!usuarioLogado) {
        alert('Você precisa estar logado.');
        return;
    }
    
    const cuidadorId = parseInt(document.getElementById('agendamentoForm').dataset.cuidadorId);
    const dataInicio = document.getElementById('agendamentoData').value;
    const dataFim = document.getElementById('agendamentoDataFim')?.value || dataInicio;
    const tipoServico = document.getElementById('agendamentoTipo').value;
    const descricao = document.getElementById('agendamentoDescricao').value;
    
    try {
        const agendamento = {
            usuarioId: usuarioLogado.nameid || usuarioLogado.sub,
            cuidadorId,
            dataInicio,
            dataFim,
            tipoServico,
            descricao,
            statusAgendamento: 'Pendente'
        };
        
        const response = await apiCall('/agendamentos', {
            method: 'POST',
            body: JSON.stringify(agendamento)
        });
        
        alert('✅ Agendamento realizado com sucesso!');
        bootstrap.Modal.getInstance(document.getElementById('agendamentoModal')).hide();
        document.getElementById('agendamentoForm').reset();
        
    } catch (error) {
        alert('❌ Erro ao agendар: ' + error.message);
    }
}

// ==================== EVENTOS ====================
function setupEventListeners() {
    // Campos de formulário
    document.getElementById('registerForm')?.addEventListener('submit', handleCadastro);
    document.getElementById('loginForm')?.addEventListener('submit', handleLogin);
    document.getElementById('agendamentoForm')?.addEventListener('submit', handleAgendamento);
    
    // CEP validation
    document.getElementById('regCep')?.addEventListener('blur', async function() {
        const cep = this.value.replace(/\D/g, '');
        if (cep.length !== 8) return;
        
        try {
            const response = await fetch(`https://viacep.com.br/ws/${cep}/json/`);
            const data = await response.json();
            
            if (!data.erro) {
                document.getElementById('regEndereco').value = data.logradouro || data.bairro;
                document.getElementById('regCidade').value = data.localidade;
                document.getElementById('regUf').value = data.uf;
            }
        } catch (error) {
            console.error('Erro ao buscar CEP:', error);
        }
    });
    
    // Serviços modais
    document.querySelectorAll('[data-servico]').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const tipo = e.target.dataset.servico;
            abrirModalServico(tipo);
        });
    });
    
    // Chatbot
    const chatbotIcon = document.getElementById('chatbotIcon');
    if (chatbotIcon) {
        chatbotIcon.addEventListener('click', () => {
            const chatbotBox = document.getElementById('chatbotBox');
            chatbotBox.classList.toggle('active');
        });
    }
    
    const sendChat = document.getElementById('sendChat');
    if (sendChat) {
        sendChat.addEventListener('click', sendMessage);
    }
}

function abrirModalServico(tipo) {
    let titulo = '';
    let descricao = '';
    if (tipo === 'hospedagem') {
        titulo = 'Hospedagem';
        descricao = 'Seu pet fica na casa do cuidador, recebendo atenção e carinho enquanto você viaja ou trabalha.';
    } else if (tipo === 'creche') {
        titulo = 'Creche';
        descricao = 'Cuidados durante o dia. Perfeito para quem trabalha fora e quer que o pet tenha companhia.';
    } else if (tipo === 'passeios') {
        titulo = 'Passeios';
        descricao = 'Caminhadas diárias para gastar energia e manter seu pet saudável e feliz.';
    }
    
    document.getElementById('servicoModalTitle').innerText = titulo;
    document.getElementById('servicoModalBody').innerHTML = `<p>${descricao}</p>`;
    new bootstrap.Modal(document.getElementById('servicoModal')).show();
}

function sendMessage() {
    const chatInput = document.getElementById('chatInput');
    const msg = chatInput.value.trim();
    if (!msg) return;
    
    addMessage(msg, 'user');
    chatInput.value = '';
    
    setTimeout(() => {
        let resposta = "Desculpe, não entendi. Posso ajudar com informações sobre serviços, cadastro ou cuidadores.";
        const lowerMsg = msg.toLowerCase();
        
        if (lowerMsg.includes('serviço') || lowerMsg.includes('servicos')) {
            resposta = "Oferecemos hospedagem, creche e passeios. Qual você gostaria de saber mais?";
        } else if (lowerMsg.includes('cadastro')) {
            resposta = "Para se cadastrar, clique no botão 'Cadastrar' no menu superior.";
        } else if (lowerMsg.includes('cuidador')) {
            resposta = "Temos diversos cuidadores cadastrados. Use a busca para encontrar perto de você.";
        }
        
        addMessage(resposta, 'bot');
    }, 500);
}

function addMessage(text, sender) {
    const chatMessages = document.getElementById('chatMessages');
    if (!chatMessages) return;
    
    const msgDiv = document.createElement('div');
    msgDiv.classList.add('message', sender);
    msgDiv.innerHTML = `<p>${text}</p>`;
    chatMessages.appendChild(msgDiv);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}
