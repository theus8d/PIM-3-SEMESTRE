// PetConexão — lógica da página principal
// CORREÇÃO: todas as funções chamadas via onclick="..." precisam estar no escopo window

const API_BASE_URL = 'http://localhost:5000/api/v1';
let usuarioLogado = null;
let tentativasLogin = JSON.parse(localStorage.getItem('tentativasLogin') || '{}');
const GOOGLE_API_KEY = '';

// =====================================================================
// TOAST — notificações flutuantes
// =====================================================================
function showToast(msg, tipo) {
    const c = document.getElementById('toastContainer');
    if (!c) return;
    const cores = { success: '#10b981', error: '#ef4444', info: '#4158D0', warning: '#f59e0b' };
    const icons = { success: 'fas fa-check-circle', error: 'fas fa-times-circle', info: 'fas fa-info-circle', warning: 'fas fa-exclamation-circle' };
    const t = document.createElement('div');
    t.style.cssText = 'background:' + (cores[tipo] || cores.info) + ';color:white;padding:14px 22px;border-radius:12px;font-size:14px;font-weight:600;box-shadow:0 8px 24px rgba(0,0,0,0.25);min-width:280px;text-align:center;opacity:1;transition:opacity 0.4s;';
    t.innerHTML = '<i class="' + (icons[tipo] || icons.info) + '" style="margin-right:8px"></i>' + msg;
    c.appendChild(t);
    setTimeout(() => { t.style.opacity = '0'; setTimeout(() => t.remove(), 400); }, 3500);
}
window.showToast = showToast;

// =====================================================================
// VALIDAÇÕES GLOBAIS — regras aplicadas em todos os formulários
// =====================================================================

/** Validadores individuais */
const Validar = {
    /** Nome: apenas letras, acentos, espaços e hífen. Mín 2 chars. */
    nome(v) {
        if (!v || v.trim().length < 2) return 'Por favor, informe seu nome completo.';
        if (/\d/.test(v)) return 'O nome não pode conter números.';
        if (/[^a-zA-ZÀ-ÿ\s\-]/.test(v)) return 'Use apenas letras no campo de nome.';
        return null;
    },
    /** E-mail: formato padrão RFC. */
    email(v) {
        if (!v) return 'Por favor, informe seu e-mail.';
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(v)) return 'Por favor, informe um e-mail válido.';
        return null;
    },
    /** Senha: 8+ chars, 1 maiúscula, 1 número, 1 especial. */
    senha(v) {
        if (!v) return 'A senha não pode estar vazia.';
        if (v.length < 8) return 'A senha deve ter no mínimo 8 caracteres.';
        if (!/[A-Z]/.test(v)) return 'A senha precisa ter pelo menos 1 letra maiúscula.';
        if (!/[0-9]/.test(v)) return 'A senha precisa ter pelo menos 1 número.';
        if (!/[!@#$%^&*()_\-+=\[\]{};':"\\|,.<>\/?]/.test(v)) return 'A senha precisa ter pelo menos 1 caractere especial (!@#$...).';
        return null;
    },
    /** Confirmação de senha: deve coincidir. */
    confirma(v, original) {
        if (!v) return 'Por favor, confirme sua senha.';
        if (v !== original) return 'As senhas não conferem.';
        return null;
    },
    /** Campo obrigatório genérico. */
    obrigatorio(v, label) {
        if (!v || v.trim().length === 0) return `Por favor, informe ${label || 'este campo'}.`;
        return null;
    }
};

/**
 * Aplica ou remove erro visual num campo.
 * @param {string} id      - id do input
 * @param {string|null} err - mensagem de erro (null = válido)
 */
function setFieldError(id, err) {
    const el = document.getElementById(id);
    if (!el) return;
    const feedback = el.parentElement?.querySelector('.invalid-feedback')
                  || el.closest('.mb-3')?.querySelector('.invalid-feedback');
    if (err) {
        el.classList.add('is-invalid');
        el.classList.remove('is-valid');
        if (feedback) feedback.textContent = err;
    } else {
        el.classList.remove('is-invalid');
        el.classList.add('is-valid');
        if (feedback) feedback.textContent = '';
    }
}

/**
 * Adiciona validação em tempo real (blur) num input.
 * @param {string} id        - id do input
 * @param {Function} fn      - função que retorna erro|null
 */
function addRealtimeValidation(id, fn) {
    const el = document.getElementById(id);
    if (!el) return;
    el.addEventListener('blur', () => setFieldError(id, fn(el.value)));
    el.addEventListener('input', () => {
        if (el.classList.contains('is-invalid')) setFieldError(id, fn(el.value));
    });
}

// =====================================================================
// LIBRAS
// =====================================================================
function toggleLibras() {
    new bootstrap.Modal(document.getElementById('librasModal')).show();
}
window.toggleLibras = toggleLibras;

// =====================================================================
// NEWSLETTER
// =====================================================================
function assinarNewsletter() {
    const email = document.getElementById('newsletterEmail')?.value.trim();
    const msg = document.getElementById('newsletterMsg');
    if (!email || !/^[^@]+@[^@]+\.[^@]+$/.test(email)) {
        if (msg) { msg.style.display = 'block'; msg.innerHTML = '<small style="color:#ef4444"><i class="fas fa-times-circle"></i> Digite um e-mail válido.</small>'; }
        return;
    }
    if (msg) { msg.style.display = 'block'; msg.innerHTML = '<small style="color:#10b981"><i class="fas fa-check-circle"></i> Inscrito com sucesso! Obrigado.</small>'; }
    document.getElementById('newsletterEmail').value = '';
    showToast('Inscrição realizada com sucesso!', 'success');
}
window.assinarNewsletter = assinarNewsletter;

// =====================================================================
// GEOLOCALIZAÇÃO
// =====================================================================
async function reverseGeocode(latitude, longitude) {
    try {
        const response = await fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${latitude}&longitude=${longitude}&localityLanguage=pt`);
        const data = await response.json();
        if (data.city) return data.city;
        if (data.locality) return data.locality;
        if (data.principalSubdivision) return data.principalSubdivision;
        return null;
    } catch (error) { console.error('Fallback de reverse geocode falhou:', error); return null; }
}

async function getLocationByIp() {
    try {
        const response = await fetch('https://ipapi.co/json/');
        const data = await response.json();
        if (!data || !data.city) return null;
        return data.city;
    } catch (error) { console.error('Erro ao obter localização por IP:', error); return null; }
}

async function buscarPorLocalizacaoAtual() {
    const input = document.getElementById('buscaCidade');
    if (!navigator.geolocation) {
        const cidadeIp = await getLocationByIp();
        if (cidadeIp) { input.value = cidadeIp; buscarCuidadores(cidadeIp); }
        else { showToast('Não foi possível obter sua localização. Digite manualmente.', 'warning'); }
        return;
    }
    navigator.geolocation.getCurrentPosition(async position => {
        const { latitude, longitude } = position.coords;
        const localidade = await reverseGeocode(latitude, longitude);
        if (localidade) { input.value = localidade; buscarCuidadores(localidade); return; }
        const cidadeIp = await getLocationByIp();
        if (cidadeIp) { input.value = cidadeIp; buscarCuidadores(cidadeIp); return; }
        showToast('Não foi possível determinar sua localização. Informe manualmente.', 'warning');
    }, async error => {
        const cidadeIp = await getLocationByIp();
        if (cidadeIp) { input.value = cidadeIp; buscarCuidadores(cidadeIp); }
        else { showToast('Localização automática indisponível. Digite sua cidade ou CEP.', 'warning'); }
    }, { enableHighAccuracy: true, timeout: 10000, maximumAge: 0 });
}
window.buscarPorLocalizacaoAtual = buscarPorLocalizacaoAtual;

// =====================================================================
// BUSCA DE CUIDADORES
// =====================================================================
async function buscarCuidadores(localidade) {
    const query = (localidade || '').trim();
    const container = document.getElementById('listaCuidadores');
    if (!container) return;
    if (!query) { carregarCuidadores(cuidadoresData); return; }

    const digits = query.replace(/\D/g, '');
    const isCep  = digits.length >= 5; // pode ser CEP parcial ou completo

    // --- Busca por CEP via ViaCEP ---
    if (digits.length === 8) {
        // Mostra loading
        container.innerHTML = `<div class="col-12 text-center py-4">
            <div class="spinner-border text-primary" role="status"></div>
            <p class="mt-2 text-muted">Buscando cuidadores pelo CEP...</p></div>`;
        try {
            const resp = await fetch(`https://viacep.com.br/ws/${digits}/json/`);
            const data = await resp.json();
            if (data.erro) {
                container.innerHTML = `<div class="col-12 text-center"><div class="alert alert-warning">CEP <strong>${query}</strong> não encontrado. Verifique e tente novamente.</div></div>`;
                return;
            }
            // Filtra por cidade (localidade) ou UF
            const cidade = data.localidade?.toLowerCase() || '';
            const uf     = data.uf?.toLowerCase() || '';
            const filtered = cuidadoresData.filter(c => {
                const cc = c.cidade.toLowerCase();
                return cc.includes(cidade) || cc.includes(uf);
            });
            if (!filtered.length) {
                container.innerHTML = `<div class="col-12 text-center"><div class="alert alert-info">Nenhum cuidador encontrado em <strong>${data.localidade} - ${data.uf}</strong>.<br>Mostrando todos os cuidadores disponíveis:</div></div>`;
                setTimeout(() => carregarCuidadores(cuidadoresData), 1800);
                return;
            }
            carregarCuidadores(filtered);
            showToast(`${filtered.length} cuidador(es) encontrado(s) em ${data.localidade}!`, 'success');
            return;
        } catch(err) {
            showToast('Erro ao consultar CEP. Tentando busca por texto...', 'warning');
        }
    }

    // --- Busca por texto (cidade, bairro ou CEP parcial) ---
    const q = query.toLowerCase();
    const filtered = cuidadoresData.filter(c => {
        return c.cidade.toLowerCase().includes(q)
            || (c.bairro || '').toLowerCase().includes(q)
            || (c.cep || '').replace(/\D/g,'').startsWith(digits);
    });

    if (!filtered.length) {
        container.innerHTML = `<div class="col-12 text-center"><div class="alert alert-info">Nenhum cuidador encontrado para <strong>"${query}"</strong>. Tente outra cidade ou use sua localização.</div></div>`;
        return;
    }
    carregarCuidadores(filtered);
}
window.buscarCuidadores = buscarCuidadores;

// =====================================================================
// DADOS DOS CUIDADORES
// =====================================================================
const cuidadoresData = [
    {
        id: 1, nome: 'Bruno Meneguella',
        cidade: 'Sao Paulo, SP', bairro: 'Tatuapé',
        cep: '03572-180',
        img: './imagens cuidadores/Bruno Meneguella.png',
        avaliacoes: 48, estrelas: 4.5, preco: 50,
        telefone: '11999999999', whatsapp: '11988887777',
        sobre: 'Amante de animais há 10 anos, experiência com cães e gatos. Tenho casa com quintal e trabalho em casa.',
        disponibilidade: ['2026-03-10','2026-03-11','2026-03-12','2026-03-15','2026-03-16']
    },
    {
        id: 2, nome: 'Gustavo Felicio',
        cidade: 'Rio de Janeiro, RJ', bairro: 'Copacabana',
        cep: '22071-900',
        img: './imagens cuidadores/Gustavo Felicio.png',
        avaliacoes: 73, estrelas: 5, preco: 60,
        telefone: '21988887777', whatsapp: '21999996666',
        sobre: 'Veterinária e apaixonada por pets. Ofereço cuidados especiais e acompanhamento.',
        disponibilidade: ['2026-03-10','2026-03-13','2026-03-14','2026-03-17']
    },
    {
        id: 3, nome: 'Igor Castro',
        cidade: 'Belo Horizonte, MG', bairro: 'Savassi',
        cep: '30112-000',
        img: './imagens cuidadores/Igor Castro.png',
        avaliacoes: 27, estrelas: 4, preco: 45,
        telefone: '31977776666', whatsapp: '31988885555',
        sobre: 'Cuidador profissional, adoro passeios e atividades ao ar livre. Pets bem cuidados.',
        disponibilidade: ['2026-03-11','2026-03-12','2026-03-18','2026-03-19']
    },
    {
        id: 4, nome: 'Matheus Gallego',
        cidade: 'Porto Alegre, RS', bairro: 'Moinós de Vento',
        cep: '90570-020',
        img: './imagens cuidadores/Matheus Gallego.png',
        avaliacoes: 62, estrelas: 4.8, preco: 55,
        telefone: '51966665555', whatsapp: '51977774444',
        sobre: 'Especialista em cães de porte pequeno. Casa adaptada com brinquedos e espaço seguro.',
        disponibilidade: ['2026-03-13','2026-03-14','2026-03-20','2026-03-21']
    },
    {
        id: 5, nome: 'Pietro Selucio',
        cidade: 'Salvador, BA', bairro: 'Barra',
        cep: '40140-130',
        img: './imagens cuidadores/Pietro Selucio.png',
        avaliacoes: 41, estrelas: 4.2, preco: 48,
        telefone: '71955554444', whatsapp: '71966663333',
        sobre: 'Experiência com animais resgatados. Amor incondicional e paciência infinita.',
        disponibilidade: ['2026-03-15','2026-03-16','2026-03-22','2026-03-23']
    },
    {
        id: 7, nome: 'Yuri Galotto',
        cidade: 'Curitiba, PR', bairro: 'Batel',
        cep: '80420-090',
        img: './imagens cuidadores/Yuri Galotto.png',
        avaliacoes: 35, estrelas: 4.3, preco: 52,
        telefone: '41933332222', whatsapp: '41944441111',
        sobre: 'Amante de passeios na natureza. Seu pet terá aventuras diárias comigo.',
        disponibilidade: ['2026-03-19','2026-03-20','2026-03-26','2026-03-27']
    },
];

// =====================================================================
// MODAL DE SERVIÇO — "Saiba mais" (Imagem 1 corrigida)
// =====================================================================
function abrirModalServico(tipo) {
    const servicos = {
        hospedagem: {
            titulo: 'Hospedagem',
            icone: 'fas fa-home',
            descricao: 'Seu pet fica na casa do cuidador, recebendo atenção e carinho enquanto você viaja ou trabalha.',
            detalhes: ['Alimentação conforme rotina do pet', 'Passeios diários inclusos', 'Fotos e atualizações enviadas ao dono', 'Ambiente seguro e familiar', 'Suporte 24 horas'],
            preco: 'A partir de R$ 45/noite'
        },
        creche: {
            titulo: 'Creche',
            icone: 'fas fa-sun',
            descricao: 'Cuidados durante o dia. Perfeito para quem trabalha fora e quer que o pet tenha companhia.',
            detalhes: ['Atividades recreativas e socialização', 'Alimentação e hidratação monitoradas', 'Supervisão contínua', 'Ambiente com outros pets', 'Relatório diário de atividades'],
            preco: 'A partir de R$ 35/dia'
        },
        passeios: {
            titulo: 'Passeios',
            icone: 'fas fa-dog',
            descricao: 'Caminhadas diárias para gastar energia e manter seu pet saudável e feliz.',
            detalhes: ['Passeios individuais ou em grupo', 'Duração de 30 a 60 minutos', 'GPS em tempo real', 'Foto no início e fim do passeio', 'Cuidadores verificados e treinados'],
            preco: 'A partir de R$ 25/passeio'
        }
    };

    const s = servicos[tipo];
    if (!s) return;

    document.getElementById('servicoModalTitle').innerText = s.titulo;
    document.getElementById('servicoModalBody').innerHTML = `
        <div class="text-center mb-4">
            <div style="width:80px;height:80px;background:linear-gradient(135deg,#667eea,#764ba2);border-radius:50%;display:flex;align-items:center;justify-content:center;margin:0 auto 15px;">
                <i class="${s.icone}" style="font-size:36px;color:white;"></i>
            </div>
            <p class="fs-5">${s.descricao}</p>
        </div>
        <h6 class="fw-bold mb-3"><i class="fas fa-check-circle text-success me-2"></i>O que está incluído:</h6>
        <ul class="list-group list-group-flush mb-4">
            ${s.detalhes.map(d => `<li class="list-group-item"><i class="fas fa-paw text-primary me-2"></i>${d}</li>`).join('')}
        </ul>
        <div class="alert alert-primary d-flex align-items-center gap-2">
            <i class="fas fa-tag fs-5"></i>
            <strong>${s.preco}</strong>
        </div>
        <div class="d-flex gap-2 flex-wrap">
            <button class="btn btn-primary flex-grow-1" data-bs-dismiss="modal" data-bs-toggle="modal" data-bs-target="#loginModal">
                <i class="fas fa-calendar-check me-1"></i> Agendar agora
            </button>
            <a href="https://wa.me/5511915390006" target="_blank" class="btn btn-success flex-grow-1">
                <i class="fab fa-whatsapp me-1"></i> WhatsApp
            </a>
        </div>`;
    new bootstrap.Modal(document.getElementById('servicoModal')).show();
}
window.abrirModalServico = abrirModalServico;

// =====================================================================
// PERFIL DO CUIDADOR
// =====================================================================
function abrirPerfilCuidador(id) {
    const cuidador = cuidadoresData.find(c => c.id === id);
    if (!cuidador) return;
    const estrelasInt = Math.floor(cuidador.estrelas);
    const meia = cuidador.estrelas % 1 !== 0;
    let estrelasHtml = '';
    for (let i = 1; i <= 5; i++) {
        if (i <= estrelasInt) estrelasHtml += '<i class="fas fa-star text-warning"></i>';
        else if (meia && i === estrelasInt + 1) estrelasHtml += '<i class="fas fa-star-half-alt text-warning"></i>';
        else estrelasHtml += '<i class="far fa-star text-warning"></i>';
    }
    let disponibilidadeHtml = '<ul class="list-group mb-3">';
    cuidador.disponibilidade.forEach(data => {
        disponibilidadeHtml += '<li class="list-group-item"><i class="fas fa-calendar-check text-success me-2"></i>' + new Date(data + 'T00:00:00').toLocaleDateString('pt-BR') + '</li>';
    });
    disponibilidadeHtml += '</ul>';
    const contatoHtml = usuarioLogado ?
        `<div class="mt-3 d-flex gap-2 flex-wrap">
            <a href="https://wa.me/${cuidador.whatsapp}" target="_blank" class="contact-btn" style="color:#fff!important;background:#25D366"><i class="fab fa-whatsapp" style="color:#fff"></i> WhatsApp</a>
            <a href="tel:${cuidador.telefone}" class="contact-btn phone-btn" style="color:#fff!important;background:linear-gradient(135deg,#4f46e5,#7c3aed)"><i class="fas fa-phone" style="color:#fff"></i> Ligar</a>
        </div>` :
        '<div class="alert alert-info"><i class="fas fa-lock me-2"></i>Faça login para ver os contatos e agendar.</div>';
    const btnAgendar = usuarioLogado ? `<button class="btn btn-primary w-100 mt-2" onclick="abrirAgendamento(${cuidador.id})"><i class="fas fa-calendar-check me-1"></i>Solicitar serviço</button>` : '';
    document.getElementById('perfilCuidadorBody').innerHTML = `
        <div class="row">
            <div class="col-md-4 text-center">
                <img src="${cuidador.img}" class="img-fluid rounded-3 mb-3" alt="${cuidador.nome}" style="max-height:250px;object-fit:cover;">
                <p class="fw-bold fs-5 mb-1">${cuidador.nome}</p>
                <p class="text-muted"><i class="fas fa-map-marker-alt text-primary me-1"></i>${cuidador.cidade}</p>
                <div class="mb-2">${estrelasHtml} <small class="text-muted">(${cuidador.avaliacoes} avaliações)</small></div>
                <p class="fw-bold text-primary fs-5">R$ ${cuidador.preco}/noite</p>
            </div>
            <div class="col-md-8">
                <h5 class="fw-bold mb-2">Sobre</h5>
                <p class="text-muted mb-3">${cuidador.sobre}</p>
                ${contatoHtml}
                <hr>
                <h5 class="fw-bold mb-2">Disponibilidade</h5>
                ${disponibilidadeHtml}
                ${btnAgendar}
            </div>
        </div>`;
    new bootstrap.Modal(document.getElementById('perfilCuidadorModal')).show();
}
window.abrirPerfilCuidador = abrirPerfilCuidador;

// =====================================================================
// AGENDAMENTO
// =====================================================================
// =====================================================================
// AGENDAMENTO — Fluxo guiado em 3 etapas
// =====================================================================
<<<<<<< HEAD
let agState = { cuidadorId: null, cuidador: null, petNome: '', petTipo: 'Cão', petPorte: 'Médio', petIdade: '', notas: '', dataCheckIn: null, dataCheckOut: null, servicos: ['hospedagem'] };
=======
let agState = { cuidadorId: null, cuidador: null, petNome: '', petTipo: 'Cão', petPorte: 'Médio', petIdade: '', notas: '', dataCheckIn: null, dataCheckOut: null, servico: 'hospedagem' };
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

function abrirAgendamento(cuidadorId) {
    if (!usuarioLogado) {
        showToast('Faça login para agendar um serviço.', 'info');
        setTimeout(() => new bootstrap.Modal(document.getElementById('loginModal')).show(), 600);
        return;
    }
    const perfil = (usuarioLogado.perfil || usuarioLogado.tipo || '').toLowerCase();
    if (perfil === 'cuidador') {
        showToast('Cuidadores não fazem agendamentos. Acesse seu portal!', 'info');
        setTimeout(() => { window.location.href = 'cuidador.html'; }, 800);
        return;
    }
    const cuidador = cuidadoresData.find(c => c.id === cuidadorId);
    if (!cuidador) return;
<<<<<<< HEAD
    agState = { cuidadorId, cuidador, petNome: '', petTipo: 'Cão', petPorte: 'Médio', petIdade: '', notas: '', dataCheckIn: null, dataCheckOut: null, servicos: ['hospedagem'] };
=======
    agState = { cuidadorId, cuidador, petNome: '', petTipo: 'Cão', petPorte: 'Médio', petIdade: '', notas: '', dataCheckIn: null, dataCheckOut: null, servico: 'hospedagem' };
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    const banner = document.getElementById('agCuidadorBanner');
    if (banner) {
        const stars = Math.round(cuidador.estrelas);
        banner.innerHTML = `<i class="fas fa-user-circle me-1"></i><strong>${cuidador.nome}</strong> &nbsp;·&nbsp; <i class="fas fa-map-marker-alt"></i> ${cuidador.cidade} &nbsp;·&nbsp; R$ ${cuidador.preco}/noite &nbsp;·&nbsp; ${'⭐'.repeat(stars)} ${cuidador.estrelas}`;
    }
    renderAgStep(1);
    new bootstrap.Modal(document.getElementById('agendamentoModal')).show();
}
window.abrirAgendamento = abrirAgendamento;

function renderAgStep(step) {
    [1,2,3].forEach(i => {
        const p = document.getElementById(`agStep${i}Pill`);
        if (!p) return;
        p.classList.remove('active','completed');
        if (i < step) p.classList.add('completed');
        if (i === step) p.classList.add('active');
    });
    const body = document.getElementById('agendamentoBody');
    if (!body) return;
    if (step === 1) body.innerHTML = agRenderStep1();
    if (step === 2) body.innerHTML = agRenderStep2();
    if (step === 3) body.innerHTML = agRenderStep3();
}
window.renderAgStep = renderAgStep;

function agRenderStep1() {
    return `<div>
        <h6 class="ag-section-title"><i class="fas fa-paw me-2 text-primary"></i>Dados do seu Pet</h6>
        <p class="text-muted small mb-3">Informe os dados do seu pet para que o cuidador possa se preparar! 🐾</p>
        <div class="row g-3">
            <div class="col-12">
                <label class="form-label fw-semibold">Nome do pet <span class="text-danger">*</span></label>
                <div class="input-group">
                    <span class="input-group-text"><i class="fas fa-paw"></i></span>
                    <input type="text" class="form-control" id="agPetNome" placeholder="Ex: Rex, Bolinha..." value="${agState.petNome}">
                </div>
                <div class="invalid-feedback d-none" id="agPetNomeErr">Informe o nome do seu pet.</div>
            </div>
            <div class="col-md-4">
                <label class="form-label fw-semibold">Tipo</label>
                <select class="form-select" id="agPetTipo">
                    ${['Cão','Gato','Pássaro','Coelho','Outro'].map(t=>`<option ${agState.petTipo===t?'selected':''}>${t}</option>`).join('')}
                </select>
            </div>
            <div class="col-md-4">
                <label class="form-label fw-semibold">Porte</label>
                <select class="form-select" id="agPetPorte">
                    ${['Pequeno','Médio','Grande','Gigante'].map(t=>`<option ${agState.petPorte===t?'selected':''}>${t}</option>`).join('')}
                </select>
            </div>
            <div class="col-md-4">
                <label class="form-label fw-semibold">Idade</label>
                <div class="input-group">
                    <input type="number" class="form-control" id="agPetIdade" placeholder="Ex: 3" min="0" max="30" value="${agState.petIdade}">
                    <span class="input-group-text">anos</span>
                </div>
            </div>
            <div class="col-12">
                <label class="form-label fw-semibold">Observações</label>
                <textarea class="form-control" id="agPetObs" rows="2" placeholder="Alergias, medicações, comportamento especial...">${agState.notas}</textarea>
            </div>
        </div>
        <div class="ag-tip mt-3"><i class="fas fa-lightbulb text-warning"></i><span>Quanto mais detalhes você informar, melhor o cuidador poderá atender seu pet!</span></div>
        <div class="ag-footer-btns mt-4">
            <button class="btn btn-outline-secondary" data-bs-dismiss="modal">Cancelar</button>
            <button class="btn btn-primary" onclick="agNextStep(1)">Próximo <i class="fas fa-arrow-right ms-1"></i></button>
        </div>
    </div>`;
}

<<<<<<< HEAD
function agToggleService(s) {
    if (!agState.servicos) agState.servicos = [];
    const idx = agState.servicos.indexOf(s);
    if (idx > -1) {
        if (agState.servicos.length > 1) {
            agState.servicos.splice(idx, 1);
        } else {
            showToast('Selecione pelo menos um serviço.', 'warning');
            const checkbox = document.querySelector(`input[name="agServico"][value="${s}"]`);
            if (checkbox) checkbox.checked = true;
            return;
        }
    } else {
        agState.servicos.push(s);
    }
    
    // Atualiza label do resumo na tela
    const elText = document.getElementById('agSelectedServicesText');
    if (elText) {
        const labels = {hospedagem:'Hospedagem',creche:'Creche',passeio:'Passeio'};
        elText.textContent = agState.servicos.map(x => labels[x]).join(', ');
    }
    
    agUpdatePriceDisplay();
}
window.agToggleService = agToggleService;

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
function agRenderStep2() {
    const c = agState.cuidador;
    const precos = { hospedagem: c.preco, creche: Math.round(c.preco*0.7), passeio: Math.round(c.preco*0.5) };
    const disp = c.disponibilidade || [];
    const nights = agState.dataCheckIn && agState.dataCheckOut
        ? Math.max(1, Math.round((new Date(agState.dataCheckOut) - new Date(agState.dataCheckIn)) / 86400000))
        : (agState.dataCheckIn ? 1 : 0);
<<<<<<< HEAD
    
    let sumServicos = 0;
    (agState.servicos || ['hospedagem']).forEach(s => {
        sumServicos += precos[s] || 0;
    });
    const total = nights * sumServicos;

=======
    const total = nights * (precos[agState.servico] || c.preco);
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    const datesHtml = disp.length === 0
        ? '<div class="alert alert-warning">Nenhuma data disponível para este cuidador no momento.</div>'
        : '<div class="ag-dates-grid">' + disp.map(d => {
            const dt = new Date(d + 'T12:00:00');
            const sel = agState.dataCheckIn === d || agState.dataCheckOut === d;
            const inR = agState.dataCheckIn && agState.dataCheckOut && d > agState.dataCheckIn && d < agState.dataCheckOut;
            return `<button type="button" class="ag-date-btn ${sel?'selected':''} ${inR?'in-range':''}" onclick="agSelectDate('${d}')">
                <span class="ag-date-weekday">${dt.toLocaleDateString('pt-BR',{weekday:'short'})}</span>
                <span class="ag-date-day">${dt.toLocaleDateString('pt-BR',{day:'2-digit'})}</span>
                <span class="ag-date-month">${dt.toLocaleDateString('pt-BR',{month:'short'})}</span>
            </button>`;
        }).join('') + '</div><p class="text-muted small mt-2"><i class="fas fa-info-circle me-1"></i>Clique no check-in e depois no check-out. Para passeio/creche selecione 1 dia.</p>';
    const dateDisplay = agState.dataCheckIn
        ? `<div class="ag-selected-dates">
            <div><i class="fas fa-sign-in-alt text-success me-1"></i><strong>Check-in:</strong> ${new Date(agState.dataCheckIn+'T12:00:00').toLocaleDateString('pt-BR',{weekday:'long',day:'2-digit',month:'long'})}</div>
            ${agState.dataCheckOut ? `<div><i class="fas fa-sign-out-alt text-danger me-1"></i><strong>Check-out:</strong> ${new Date(agState.dataCheckOut+'T12:00:00').toLocaleDateString('pt-BR',{weekday:'long',day:'2-digit',month:'long'})}</div>` : '<div class="text-muted small"><i class="fas fa-hand-point-right me-1"></i>Selecione o check-out ou deixe para 1 dia.</div>'}
          </div>`
        : '<div class="ag-no-date"><i class="fas fa-calendar-plus me-2"></i>Selecione a data de check-in acima</div>';
<<<<<<< HEAD
    
    const serviceList = ['hospedagem','creche','passeio'];
    const icons = {hospedagem:'fas fa-home',creche:'fas fa-sun',passeio:'fas fa-dog'};
    const labels = {hospedagem:'Hospedagem',creche:'Creche',passeio:'Passeio'};

    return `<div>
        <div class="row g-3">
            <div class="col-12">
                <h6 class="ag-section-title"><i class="fas fa-concierge-bell me-2 text-primary"></i>Tipo de Serviço (Múltiplas opções permitidas)</h6>
                <div class="ag-service-grid">
                    ${serviceList.map(s => {
                        const isSel = (agState.servicos || ['hospedagem']).includes(s);
                        return `<label class="ag-service-option ${isSel?'selected':''}">
                            <input type="checkbox" name="agServico" value="${s}" ${isSel?'checked':''} onchange="agToggleService('${s}')">
=======
    return `<div>
        <div class="row g-3">
            <div class="col-12">
                <h6 class="ag-section-title"><i class="fas fa-concierge-bell me-2 text-primary"></i>Tipo de Serviço</h6>
                <div class="ag-service-grid">
                    ${['hospedagem','creche','passeio'].map(s => {
                        const icons = {hospedagem:'fas fa-home',creche:'fas fa-sun',passeio:'fas fa-dog'};
                        const labels = {hospedagem:'Hospedagem',creche:'Creche',passeio:'Passeio'};
                        return `<label class="ag-service-option ${agState.servico===s?'selected':''}">
                            <input type="radio" name="agServico" value="${s}" ${agState.servico===s?'checked':''} onchange="agState.servico=this.value;agUpdatePriceDisplay()">
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                            <i class="${icons[s]}"></i>
                            <span class="ag-svc-name">${labels[s]}</span>
                            <span class="ag-svc-price">R$ ${precos[s]}/${s==='hospedagem'?'noite':'dia'}</span>
                        </label>`;
                    }).join('')}
                </div>
            </div>
            <div class="col-12">
                <h6 class="ag-section-title"><i class="fas fa-calendar-alt me-2 text-primary"></i>Datas Disponíveis</h6>
                ${datesHtml}
            </div>
            <div class="col-12">${dateDisplay}</div>
        </div>
        <div class="ag-price-box mt-3">
<<<<<<< HEAD
            <div class="ag-price-row"><span>Serviços selecionados: <strong id="agSelectedServicesText">${(agState.servicos || ['hospedagem']).map(s=>labels[s]).join(', ')}</strong></span><span>${nights > 0 ? nights + ' dia(s)' : '—'}</span></div>
=======
            <div class="ag-price-row"><span>Serviço: <strong>${agState.servico}</strong></span><span>${nights > 0 ? nights + ' dia(s)' : '—'}</span></div>
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
            <div class="ag-price-row ag-price-total"><span><i class="fas fa-tag me-1"></i>Total estimado</span><span id="agTotalPrice">${nights > 0 ? 'R$ ' + total.toFixed(2).replace('.',',') : '—'}</span></div>
        </div>
        <div id="agStep2Err" class="alert alert-danger d-none mt-2"></div>
        <div class="ag-footer-btns mt-4">
            <button class="btn btn-outline-secondary" onclick="renderAgStep(1)"><i class="fas fa-arrow-left me-1"></i>Voltar</button>
            <button class="btn btn-primary" onclick="agNextStep(2)">Revisar pedido <i class="fas fa-arrow-right ms-1"></i></button>
        </div>
    </div>`;
}

function agRenderStep3() {
    const c = agState.cuidador;
    const precos = { hospedagem: c.preco, creche: Math.round(c.preco*0.7), passeio: Math.round(c.preco*0.5) };
    const nights = agState.dataCheckIn && agState.dataCheckOut
        ? Math.max(1, Math.round((new Date(agState.dataCheckOut) - new Date(agState.dataCheckIn)) / 86400000)) : 1;
<<<<<<< HEAD
    
    let sumServicos = 0;
    (agState.servicos || ['hospedagem']).forEach(s => {
        sumServicos += precos[s] || 0;
    });
    const total = nights * sumServicos;
    const fmtDate = d => new Date(d+'T12:00:00').toLocaleDateString('pt-BR',{weekday:'long',day:'2-digit',month:'long',year:'numeric'});
    
    const labelsMap = { hospedagem: 'Hospedagem', creche: 'Creche', passeio: 'Passeio' };
    const servicosFmt = (agState.servicos || ['hospedagem']).map(s => labelsMap[s] || s).join(', ');

    const rows = [
        ['fas fa-user-circle','Cuidador',`${c.nome} — ${c.cidade}`],
        ['fas fa-paw','Pet',`${agState.petNome} (${agState.petTipo}, porte ${agState.petPorte}${agState.petIdade?' · '+agState.petIdade+' anos':''})`],
        ['fas fa-concierge-bell','Serviços', servicosFmt],
=======
    const total = nights * (precos[agState.servico] || c.preco);
    const fmtDate = d => new Date(d+'T12:00:00').toLocaleDateString('pt-BR',{weekday:'long',day:'2-digit',month:'long',year:'numeric'});
    const rows = [
        ['fas fa-user-circle','Cuidador',`${c.nome} — ${c.cidade}`],
        ['fas fa-paw','Pet',`${agState.petNome} (${agState.petTipo}, porte ${agState.petPorte}${agState.petIdade?' · '+agState.petIdade+' anos':''})`],
        ['fas fa-concierge-bell','Serviço',agState.servico.charAt(0).toUpperCase()+agState.servico.slice(1)],
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        ['fas fa-sign-in-alt','Check-in', agState.dataCheckIn ? fmtDate(agState.dataCheckIn) : '—'],
        ...(agState.dataCheckOut ? [['fas fa-sign-out-alt','Check-out',fmtDate(agState.dataCheckOut)]] : []),
        ['fas fa-moon','Duração',nights + ' dia(s) / noite(s)'],
        ...(agState.notas ? [['fas fa-sticky-note','Observações',agState.notas]] : [])
    ];
    return `<div>
        <h6 class="ag-section-title"><i class="fas fa-check-circle me-2 text-success"></i>Revisão do Pedido</h6>
        <div class="ag-summary-card">
            ${rows.map(([ic,lb,vl])=>`<div class="ag-summary-row"><span class="ag-summary-label"><i class="${ic} me-2"></i>${lb}</span><span class="ag-summary-value">${vl}</span></div>`).join('')}
            <div class="ag-summary-row ag-summary-total">
                <span class="ag-summary-label"><i class="fas fa-tag me-2"></i>Valor estimado</span>
                <span class="ag-summary-value text-primary fw-bold fs-5">R$ ${total.toFixed(2).replace('.',',')}</span>
            </div>
        </div>
        <div class="ag-tip mt-3"><i class="fas fa-shield-alt text-success"></i><span>Após confirmar, o cuidador recebe sua solicitação e pode aceitar ou propor alterações em até 24h.</span></div>
        <div id="agStep3Err" class="alert alert-danger d-none mt-2"></div>
        <div class="ag-footer-btns mt-4">
            <button class="btn btn-outline-secondary" onclick="renderAgStep(2)"><i class="fas fa-arrow-left me-1"></i>Voltar</button>
            <button class="btn btn-success btn-lg" onclick="agConfirmar()"><i class="fas fa-check-circle me-2"></i>Confirmar Solicitação</button>
        </div>
    </div>`;
}

function agSelectDate(d) {
    if (!agState.dataCheckIn || (agState.dataCheckIn && agState.dataCheckOut)) {
        agState.dataCheckIn = d; agState.dataCheckOut = null;
    } else if (d > agState.dataCheckIn) {
        agState.dataCheckOut = d;
    } else {
        agState.dataCheckIn = d; agState.dataCheckOut = null;
    }
    renderAgStep(2);
}
window.agSelectDate = agSelectDate;

function agUpdatePriceDisplay() {
    const c = agState.cuidador;
    const precos = { hospedagem: c.preco, creche: Math.round(c.preco*0.7), passeio: Math.round(c.preco*0.5) };
    const nights = agState.dataCheckIn && agState.dataCheckOut
        ? Math.max(1, Math.round((new Date(agState.dataCheckOut) - new Date(agState.dataCheckIn)) / 86400000))
        : (agState.dataCheckIn ? 1 : 0);
<<<<<<< HEAD
    
    let sumServicos = 0;
    (agState.servicos || ['hospedagem']).forEach(s => {
        sumServicos += precos[s] || 0;
    });
    const total = nights * sumServicos;
    const el = document.getElementById('agTotalPrice');
    if (el) el.textContent = nights > 0 ? 'R$ ' + total.toFixed(2).replace('.',',') : '—';
=======
    const el = document.getElementById('agTotalPrice');
    if (el) el.textContent = nights > 0 ? 'R$ ' + (nights*(precos[agState.servico]||c.preco)).toFixed(2).replace('.',',') : '—';
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    document.querySelectorAll('.ag-service-option').forEach(o => o.classList.toggle('selected', o.querySelector('input')?.checked));
}
window.agUpdatePriceDisplay = agUpdatePriceDisplay;

function agNextStep(cur) {
    if (cur === 1) {
        const nome = document.getElementById('agPetNome')?.value.trim();
        if (!nome) {
            const el = document.getElementById('agPetNome');
            if (el) el.classList.add('is-invalid');
            const err = document.getElementById('agPetNomeErr');
            if (err) err.classList.remove('d-none');
            showToast('Informe o nome do seu pet!', 'warning'); return;
        }
        agState.petNome = nome;
        agState.petTipo = document.getElementById('agPetTipo')?.value || 'Cão';
        agState.petPorte = document.getElementById('agPetPorte')?.value || 'Médio';
        agState.petIdade = document.getElementById('agPetIdade')?.value || '';
        agState.notas = document.getElementById('agPetObs')?.value || '';
        renderAgStep(2);
    } else if (cur === 2) {
<<<<<<< HEAD
        if (!agState.servicos || agState.servicos.length === 0) {
            const err = document.getElementById('agStep2Err');
            if (err) { err.classList.remove('d-none'); err.textContent = 'Selecione ao menos um serviço para continuar.'; }
            return;
        }
=======
        agState.servico = document.querySelector('input[name="agServico"]:checked')?.value || 'hospedagem';
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        if (!agState.dataCheckIn) {
            const err = document.getElementById('agStep2Err');
            if (err) { err.classList.remove('d-none'); err.textContent = 'Selecione ao menos uma data de check-in para continuar.'; }
            return;
        }
        renderAgStep(3);
    }
}
window.agNextStep = agNextStep;

function agConfirmar() {
    const c = agState.cuidador;
    const precos = { hospedagem: c.preco, creche: Math.round(c.preco*0.7), passeio: Math.round(c.preco*0.5) };
    const nights = agState.dataCheckIn && agState.dataCheckOut
        ? Math.max(1, Math.round((new Date(agState.dataCheckOut) - new Date(agState.dataCheckIn)) / 86400000)) : 1;
<<<<<<< HEAD
    
    let sumServicos = 0;
    (agState.servicos || ['hospedagem']).forEach(s => {
        sumServicos += precos[s] || 0;
    });
    const total = nights * sumServicos;
    
    const token = localStorage.getItem('token');
    const isDemo = !token || token.startsWith('demo-');

    if (!isDemo) {
        // Fluxo Online via API do banco de dados
        const payload = {
            usuarioId: usuarioLogado.id,
            cuidadorId: c.id,
            data: agState.dataCheckIn + 'T12:00:00',
            status: 'pendente',
            petNome: agState.petNome,
            petTipo: agState.petTipo,
            petPorte: agState.petPorte,
            servico: (agState.servicos || ['hospedagem']).map(s => {
                const lbl = {hospedagem:'Hospedagem',creche:'Creche',passeio:'Passeio'};
                return lbl[s] || s;
            }).join(', '),
            checkIn: agState.dataCheckIn + 'T12:00:00',
            checkOut: agState.dataCheckOut ? agState.dataCheckOut + 'T12:00:00' : null,
            notas: agState.notas || '',
            total: total
        };

        const headers = window.CSRFManager ? window.CSRFManager.getHeaders() : {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        };

        fetch(API_BASE_URL + '/agendamentos', {
            method: 'POST',
            headers: headers,
            body: JSON.stringify(payload)
        })
        .then(async res => {
            if (res.ok) {
                bootstrap.Modal.getInstance(document.getElementById('agendamentoModal'))?.hide();
                showToast('Solicitação enviada com sucesso ao banco!', 'success');
                setTimeout(() => {
                    document.getElementById('valorTotal').innerText = 'R$ ' + total.toFixed(2).replace('.',',');
                    new bootstrap.Modal(document.getElementById('pagamentoModal')).show();
                }, 700);
            } else {
                const err = await res.json().catch(() => ({}));
                showToast(err.mensagem || 'Erro ao enviar solicitação ao banco.', 'danger');
            }
        })
        .catch(err => {
            console.error(err);
            showToast('Erro de conexão ao salvar agendamento.', 'danger');
        });
        return;
    }

    // Salva no localStorage (Modo Demo Offline)
    const lista = JSON.parse(localStorage.getItem('meusAgendamentos') || '[]');
    lista.push({
        id: Date.now(),
        donoId: usuarioLogado?.id || 2,
        clienteNome: usuarioLogado?.nome || 'Usuário Teste',
        clienteEmail: usuarioLogado?.email || 'usuario@petconexao.com',
        cuidadorId: c.id,
        cuidadorNome: c.nome,
        cidade: c.cidade,
        petNome: agState.petNome,
        petTipo: agState.petTipo,
        petPorte: agState.petPorte,
        servico: (agState.servicos || ['hospedagem']).map(s => {
            const lbl = {hospedagem:'Hospedagem',creche:'Creche',passeio:'Passeio'};
            return lbl[s] || s;
        }).join(', '),
        servicos: agState.servicos || ['hospedagem'],
        checkIn: agState.dataCheckIn,
        checkOut: agState.dataCheckOut,
        notas: agState.notas,
        total,
        status: 'pendente',
        criadoEm: new Date().toISOString()
    });
=======
    const total = nights * (precos[agState.servico] || c.preco);
    // Salva no localStorage
    const lista = JSON.parse(localStorage.getItem('meusAgendamentos') || '[]');
    lista.push({ id: Date.now(), cuidadorId: c.id, cuidadorNome: c.nome, cidade: c.cidade, petNome: agState.petNome, petTipo: agState.petTipo, petPorte: agState.petPorte, servico: agState.servico, checkIn: agState.dataCheckIn, checkOut: agState.dataCheckOut, notas: agState.notas, total, status: 'pendente', criadoEm: new Date().toISOString() });
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    localStorage.setItem('meusAgendamentos', JSON.stringify(lista));
    bootstrap.Modal.getInstance(document.getElementById('agendamentoModal'))?.hide();
    showToast('Solicitação enviada! Aguarde confirmação do cuidador.', 'success');
    setTimeout(() => {
        document.getElementById('valorTotal').innerText = 'R$ ' + total.toFixed(2).replace('.',',');
        new bootstrap.Modal(document.getElementById('pagamentoModal')).show();
    }, 700);
}
window.agConfirmar = agConfirmar;

// =====================================================================
// BLOG POSTS — "Leia mais" (Imagem 2 corrigida)
// =====================================================================
function abrirBlogPost(id) {
    const posts = {
        1: {
            titulo: '5 cuidados essenciais com cães no verão',
            badge: 'Saúde',
            conteudo: `
                <div class="alert alert-warning mb-3"><i class="fas fa-sun me-2"></i><strong>Atenção redobrada no verão!</strong> Cães são mais sensíveis ao calor do que nós.</div>
                <h6><i class="fas fa-tint text-primary me-2"></i>1. Hidratação constante</h6>
                <p>Certifique-se de que seu cão tenha sempre água fresca disponível. No verão, aumente a frequência de troca e coloque vasilhas em vários pontos da casa.</p>
                <h6><i class="fas fa-clock text-primary me-2"></i>2. Evite passeios nas horas mais quentes</h6>
                <p>Prefira caminhadas pela manhã cedo (antes das 9h) ou à noite (após as 18h), evitando o asfalto quente que pode queimar as patinhas.</p>
                <h6><i class="fas fa-shower text-primary me-2"></i>3. Banho refrescante</h6>
                <p>Dê banhos mornos para refrescar seu pet. Evite água muito fria, pois pode causar choque térmico.</p>
                <h6><i class="fas fa-home text-primary me-2"></i>4. Ambiente fresco</h6>
                <p>Mantenha seu cão em locais frescos, sombreados e com boa ventilação. Nunca o deixe dentro de carros.</p>
                <h6><i class="fas fa-utensils text-primary me-2"></i>5. Alimentação leve</h6>
                <p>No calor, prefira refeições menores e mais frequentes. Consulte seu veterinário para ajustar a dieta.</p>`
        },
        2: {
            titulo: 'Como lidar com a ansiedade de separação',
            badge: 'Comportamento',
            conteudo: `
                <div class="alert alert-info mb-3"><i class="fas fa-heart me-2"></i><strong>Você não está sozinho!</strong> A ansiedade de separação afeta até 20% dos cães.</div>
                <h6><i class="fas fa-brain text-primary me-2"></i>Entendendo o problema</h6>
                <p>A ansiedade de separação é uma condição em que o cão fica extremamente estressado quando separado do dono. Sinais: latidos excessivos, destruição, salivação e eliminações inadequadas.</p>
                <h6><i class="fas fa-clock text-primary me-2"></i>Crie uma rotina</h6>
                <p>Estabeleça horários fixos para alimentação, passeios e brincadeiras. Previsibilidade reduz a ansiedade.</p>
                <h6><i class="fas fa-walking text-primary me-2"></i>Despedidas discretas</h6>
                <p>Evite fazer muita festa na hora de sair. Uma saída calma e neutra ajuda o pet a entender que é algo normal.</p>
                <h6><i class="fas fa-dumbbell text-primary me-2"></i>Exercícios físicos</h6>
                <p>Cães cansados tendem a ter menos ansiedade. Um bom passeio antes de você sair pode fazer toda a diferença.</p>
                <h6><i class="fas fa-stethoscope text-primary me-2"></i>Consulte um profissional</h6>
                <p>Se a ansiedade for grave, um veterinário comportamentalista pode indicar terapias e, se necessário, medicação.</p>`
        },
        3: {
            titulo: 'Alimentação natural x ração: o que escolher?',
            badge: 'Nutrição',
            conteudo: `
                <div class="alert alert-success mb-3"><i class="fas fa-leaf me-2"></i><strong>Não existe resposta única!</strong> O ideal depende do seu pet e estilo de vida.</div>
                <h6><i class="fas fa-seedling text-primary me-2"></i>Alimentação natural (BARF/Cozida)</h6>
                <p><strong>Vantagens:</strong> Controle total dos ingredientes, sem conservantes artificiais, maior palatabilidade, benefícios relatados para pelo, digestão e disposição.</p>
                <p><strong>Desvantagens:</strong> Requer mais tempo e conhecimento, risco de desequilíbrio nutricional sem acompanhamento, custo geralmente maior.</p>
                <h6><i class="fas fa-box-open text-primary me-2"></i>Ração comercial</h6>
                <p><strong>Vantagens:</strong> Nutricionalmente balanceada (se for premium), prática, fácil de armazenar, ampla disponibilidade.</p>
                <p><strong>Desvantagens:</strong> Algumas marcas contêm aditivos e conservantes, variação grande de qualidade entre marcas.</p>
                <h6><i class="fas fa-balance-scale text-primary me-2"></i>Como escolher?</h6>
                <p>Considere a idade, porte, condição de saúde e sua disponibilidade de tempo. <strong>Sempre consulte um veterinário ou nutrólogo animal</strong> antes de mudar a dieta do seu pet.</p>`
        }
    };

    const post = posts[id];
    if (!post) return;
    document.getElementById('blogModalTitle').innerHTML = `<span class="badge bg-primary me-2" style="font-size:12px;">${post.badge}</span>${post.titulo}`;
    document.getElementById('blogModalBody').innerHTML = post.conteudo;
    new bootstrap.Modal(document.getElementById('blogModal')).show();
}
window.abrirBlogPost = abrirBlogPost;

// =====================================================================
// CHATBOT
// =====================================================================
const chatbotIcon = document.getElementById('chatbotIcon');
const chatbotBox = document.getElementById('chatbotBox');
const closeChat = document.getElementById('closeChat');
const sendChat = document.getElementById('sendChat');
const chatInput = document.getElementById('chatInput');
const chatMessages = document.getElementById('chatMessages');

if (chatbotIcon) chatbotIcon.addEventListener('click', () => chatbotBox.classList.toggle('active'));
if (closeChat) closeChat.addEventListener('click', () => chatbotBox.classList.remove('active'));
if (sendChat) sendChat.addEventListener('click', sendMessage);
if (chatInput) chatInput.addEventListener('keypress', (e) => { if (e.key === 'Enter') sendMessage(); });

function sendMessage() {
    const msg = chatInput.value.trim();
    if (!msg) return;
    addMessage(msg, 'user');
    chatInput.value = '';
    setTimeout(() => {
        let resposta = 'Desculpe, não entendi. Posso ajudar com informações sobre serviços, cadastro ou cuidadores.';
        const lowerMsg = msg.toLowerCase();
        if (lowerMsg.includes('servico') || lowerMsg.includes('serviço') || lowerMsg.includes('servicos')) resposta = 'Oferecemos hospedagem, creche e passeios. Qual você gostaria de saber mais?';
        else if (lowerMsg.includes('preco') || lowerMsg.includes('preço') || lowerMsg.includes('valor') || lowerMsg.includes('custo')) resposta = 'Os preços variam por cuidador. Hospedagem a partir de R$45/noite, Creche R$35/dia e Passeios R$25. Veja o perfil de cada cuidador!';
        else if (lowerMsg.includes('cadastro') || lowerMsg.includes('criar conta') || lowerMsg.includes('registrar')) resposta = "Para se cadastrar, clique no botão 'Cadastrar' no menu superior. É rápido e gratuito!";
        else if (lowerMsg.includes('cuidador')) resposta = 'Temos diversos cuidadores verificados. Use a busca por cidade para encontrar o mais próximo de você.';
        else if (lowerMsg.includes('hospedagem')) resposta = 'Na hospedagem, seu pet fica na casa do cuidador. Inclui alimentação, passeios e fotos diárias. A partir de R$45/noite.';
        else if (lowerMsg.includes('creche')) resposta = 'A creche é ideal para quem trabalha fora. Seu pet fica sob supervisão o dia todo. A partir de R$35/dia.';
        else if (lowerMsg.includes('passeio')) resposta = 'Os passeios têm duração de 30-60 min e incluem GPS. A partir de R$25 por passeio.';
        else if (lowerMsg.includes('seguro') || lowerMsg.includes('confiavel') || lowerMsg.includes('confiável')) resposta = 'Todos os nossos cuidadores são verificados e avaliados pela comunidade. Você pode ver as notas antes de contratar!';
        else if (lowerMsg.includes('contato') || lowerMsg.includes('telefone') || lowerMsg.includes('whatsapp')) resposta = 'Fale conosco: (11) 91539-0006 ou petconexaooficial@gmail.com. Ou clique em "Contato" no menu!';
        else if (lowerMsg.includes('obrigado') || lowerMsg.includes('valeu')) resposta = 'De nada! Estou aqui sempre que precisar. 🐾';
        addMessage(resposta, 'bot');
    }, 500);
}

function addMessage(text, sender) {
    const msgDiv = document.createElement('div');
    msgDiv.classList.add('message', sender);
    msgDiv.innerHTML = '<p>' + text + '</p>';
    chatMessages.appendChild(msgDiv);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

// =====================================================================
// CEP AUTOMÁTICO
// =====================================================================
document.getElementById('regCep')?.addEventListener('blur', async function () {
    const cep = this.value.replace(/\D/g, '');
    if (cep.length !== 8) return;
    try {
        const response = await fetch('https://viacep.com.br/ws/' + cep + '/json/');
        const data = await response.json();
        if (!data.erro) {
            document.getElementById('regEndereco').value = (data.logradouro || '') + (data.bairro ? ', ' + data.bairro : '');
            document.getElementById('regCidade').value = data.localidade || '';
            document.getElementById('regUf').value = data.uf || '';
            showToast('Endereço preenchido automaticamente!', 'success');
        } else { showToast('CEP não encontrado. Verifique e tente novamente.', 'error'); }
    } catch (error) { showToast('Erro ao buscar CEP. Verifique sua conexão.', 'warning'); }
});

// =====================================================================
// TOGGLE SENHA
// =====================================================================
function togglePassword(inputId, buttonId) {
    const input = document.getElementById(inputId);
    const button = document.getElementById(buttonId);
    if (!input || !button) return;
    const icon = button.querySelector('i');
    if (!icon) return;
    if (input.type === 'password') { input.type = 'text'; icon.classList.replace('fa-eye', 'fa-eye-slash'); }
    else { input.type = 'password'; icon.classList.replace('fa-eye-slash', 'fa-eye'); }
}

document.getElementById('toggleRegSenha')?.addEventListener('click', () => togglePassword('regSenha', 'toggleRegSenha'));
document.getElementById('toggleRegConfirmaSenha')?.addEventListener('click', () => togglePassword('regConfirmaSenha', 'toggleRegConfirmaSenha'));
document.getElementById('toggleLoginSenha')?.addEventListener('click', () => togglePassword('loginSenha', 'toggleLoginSenha'));

// =====================================================================
// CADASTRO — validação completa + envio de arquivos via FormData
// =====================================================================
document.addEventListener('DOMContentLoaded', function () {
    // Validação em tempo real — Register Form
    addRealtimeValidation('regNome',          v => Validar.nome(v));
    addRealtimeValidation('regEmail',         v => Validar.email(v));
    addRealtimeValidation('regSenha',         v => Validar.senha(v));
    addRealtimeValidation('regConfirmaSenha', v => {
        const s = document.getElementById('regSenha')?.value || '';
        return Validar.confirma(v, s);
    });
    // Validação em tempo real — Contact Form
    addRealtimeValidation('contatoNome',     v => Validar.nome(v));
    addRealtimeValidation('contatoEmail',    v => Validar.email(v));
    addRealtimeValidation('contatoAssunto',  v => Validar.obrigatorio(v, 'o assunto'));
    addRealtimeValidation('contatoMensagem', v => Validar.obrigatorio(v, 'sua mensagem'));
    // Validação em tempo real — Login Form
    addRealtimeValidation('loginEmail', v => Validar.email(v));
    addRealtimeValidation('loginSenha', v => (!v ? 'Informe sua senha.' : null));
});

document.getElementById('registerForm')?.addEventListener('submit', async function (e) {
    e.preventDefault();
    const nome     = document.getElementById('regNome')?.value.trim() || '';
    const email    = document.getElementById('regEmail')?.value.trim() || '';
    const senha    = document.getElementById('regSenha')?.value || '';
    const confirma = document.getElementById('regConfirmaSenha')?.value || '';
    const tipo     = document.getElementById('regTipo')?.value || 'dono';
    const cep      = document.getElementById('regCep')?.value.trim() || '';
    const errorDiv = document.getElementById('registerError');
    const btnSubmit = this.querySelector('button[type="submit"]');

    // --- Validação completa ---
    const erroNome     = Validar.nome(nome);
    const erroEmail    = Validar.email(email);
    const erroSenha    = Validar.senha(senha);
    const erroConfirma = Validar.confirma(confirma, senha);

    setFieldError('regNome',          erroNome);
    setFieldError('regEmail',         erroEmail);
    setFieldError('regSenha',         erroSenha);
    setFieldError('regConfirmaSenha', erroConfirma);

    if (erroNome || erroEmail || erroSenha || erroConfirma) {
        const first = erroNome || erroEmail || erroSenha || erroConfirma;
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = first;
        return;
    }

    // Validação extra para cuidador
    if (tipo === 'cuidador' && !curriculoFiles.length) {
        showToast('Envie seu currículo para se candidatar como cuidador.', 'warning');
        document.getElementById('dropCurriculo')?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        return;
    }
    if (tipo === 'cuidador') {
        const termo = document.getElementById('checkTermosCuidador');
        if (termo && !termo.checked) {
            showToast('Aceite os termos de cuidador para continuar.', 'warning');
            termo.closest('.cuidador-termo')?.scrollIntoView({ behavior: 'smooth', block: 'center' });
            return;
        }
    }

    errorDiv.classList.add('d-none');

    try {
        btnSubmit.disabled = true;
        btnSubmit.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Registrando...';

        let response;
        if (tipo === 'cuidador') {
            // --- Envia dados + arquivos via FormData (multipart) ---
            const fd = new FormData();
            fd.append('nome',  nome);
            fd.append('email', email);
            fd.append('senha', senha);
            fd.append('tipo',  tipo);
            fd.append('cep',   cep);
            fd.append('endereco', document.getElementById('regEndereco')?.value || '');
            fd.append('cidade',   document.getElementById('regCidade')?.value || '');
            fd.append('uf',       document.getElementById('regUf')?.value || '');
            if (curriculoFiles[0]) fd.append('curriculo', curriculoFiles[0], curriculoFiles[0].name);
            cursosFiles.forEach((f, i) => fd.append(`cursos[${i}]`, f, f.name));

            response = await fetch(API_BASE_URL + '/usuarios/cadastro-cuidador', {
                method: 'POST',
                body: fd   // sem Content-Type: browser seta boundary automaticamente
            });
        } else {
            // --- Dono de pet: JSON simples ---
            response = await fetch(API_BASE_URL + '/usuarios/cadastro', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ nome, email, senha, tipo, cep,
                    endereco: document.getElementById('regEndereco')?.value || '',
                    cidade:   document.getElementById('regCidade')?.value || '',
                    uf:       document.getElementById('regUf')?.value || '' })
            });
        }

        if (response.ok) {
            showToast('Cadastro realizado com sucesso! Faça login para continuar.', 'success');
            bootstrap.Modal.getInstance(document.getElementById('registerModal'))?.hide();
            this.reset();
            // Limpa arquivos
            curriculoFiles.length = 0; cursosFiles.length = 0;
            renderFileList(curriculoFiles, 'listaCurriculo');
            renderFileList(cursosFiles,    'listaCursos');
        } else {
            const result = await response.json().catch(() => ({}));
            errorDiv.classList.remove('d-none');
            if (result.erros)         { errorDiv.textContent = Object.values(result.erros).flat().join(', '); }
            else if (response.status === 409) { errorDiv.textContent = 'Este e-mail já está cadastrado. Tente fazer login.'; }
            else { errorDiv.textContent = result.message || result.mensagem || 'Erro ao registrar. Verifique os dados.'; }
        }
    } catch (error) {
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = 'Sem conexão com o servidor. Tente novamente.';
    } finally {
        btnSubmit.disabled = false;
        btnSubmit.innerHTML = '<i class="fas fa-user-plus me-2"></i>Criar minha conta';
    }
});

// =====================================================================
// VALIDAR E-MAIL
// =====================================================================
document.getElementById('validarEmailForm')?.addEventListener('submit', async function (e) {
    e.preventDefault();
    const codigo = document.getElementById('codigoValidacao').value;
    const errorDiv = document.getElementById('validacaoError');
    const btnSubmit = this.querySelector('button[type="submit"]');
    try {
        btnSubmit.disabled = true;
        const email = document.getElementById('emailEnviado').textContent;
        const response = await fetch(API_BASE_URL + '/usuarios/validar-email', {
            method: 'POST', headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, codigo })
        });
        if (response.ok) {
            sessionStorage.removeItem('tempCadastro');
            showToast('E-mail validado com sucesso! Faça o login.', 'success');
            bootstrap.Modal.getInstance(document.getElementById('validarEmailModal')).hide();
            errorDiv.classList.add('d-none');
        } else {
            const result = await response.json();
            errorDiv.classList.remove('d-none'); errorDiv.textContent = result.message || 'Código inválido.';
        }
    } catch (error) { errorDiv.classList.remove('d-none'); errorDiv.textContent = 'Erro: ' + error.message; }
    finally { btnSubmit.disabled = false; }
});

// =====================================================================
// DESBLOQUEAR ADMIN
// =====================================================================
function resetarBloqueioAdmin() {
    localStorage.removeItem('tentativasLogin');
    tentativasLogin = {};
    showToast('Bloqueio removido! A conta admin foi desbloqueada.', 'success');
}
window.resetarBloqueioAdmin = resetarBloqueioAdmin;

// =====================================================================
// LOGIN — com redirecionamento para dashboard se for admin
// =====================================================================
document.getElementById('loginForm')?.addEventListener('submit', async function (e) {
    e.preventDefault();
    const email = document.getElementById('loginEmail').value.trim();
    const senha = document.getElementById('loginSenha').value;
    const errorDiv = document.getElementById('loginError');
    const btnSubmit = this.querySelector('button[type="submit"]');

    // Verificar bloqueio
    if (tentativasLogin[email]?.bloqueadoAte) {
        const bloqueio = new Date(tentativasLogin[email].bloqueadoAte);
        if (bloqueio > new Date()) {
            errorDiv.classList.remove('d-none');
            errorDiv.textContent = 'Conta bloqueada temporariamente. Tente mais tarde.';
            return;
        } else { delete tentativasLogin[email]; localStorage.setItem('tentativasLogin', JSON.stringify(tentativasLogin)); }
    }

    // --- LOGIN DEMO OFFLINE (funciona sem servidor / via file://) ---
    // Admin:        admin@petconexao.com     / Admin@123
    // Dono de Pet:  usuario@petconexao.com   / Usuario@123
    // Cuidador:     cuidador@petconexao.com  / Cuidador@123
    // (Usuários reais no banco: admin@petconexao.com.br | usuario@example.com | cuidador@example.com)
    const DEMO_ADMIN    = { email: 'admin@petconexao.com',    senha: 'Admin@123'    };
    const DEMO_DONO     = { email: 'usuario@petconexao.com',  senha: 'Usuario@123'  };
    const DEMO_CUIDADOR = { email: 'cuidador@petconexao.com', senha: 'Cuidador@123' };

    if (email === DEMO_ADMIN.email && senha === DEMO_ADMIN.senha) {
        const adminUser = { id: 0, nome: 'Administrador', email: DEMO_ADMIN.email, tipo: 'admin', perfil: 'Admin' };
        localStorage.setItem('usuarioLogado', JSON.stringify(adminUser));
        localStorage.setItem('token', 'demo-admin-token');
        usuarioLogado = adminUser;
        showToast('Bem-vindo, Administrador! Redirecionando...', 'success');
        bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
        setTimeout(() => { window.location.href = 'dashboard.html'; }, 1200);
        return;
    }

    // Demo — Dono de Pet (espelho de usuario@example.com no banco)
    if (email === DEMO_DONO.email && senha === DEMO_DONO.senha) {
        const donoUser = { id: 2, nome: 'Usuário Teste', email: DEMO_DONO.email, tipo: 'dono', perfil: 'User' };
        localStorage.setItem('usuarioLogado', JSON.stringify(donoUser));
        localStorage.setItem('token', 'demo-dono-token');
        usuarioLogado = donoUser;
        errorDiv.classList.add('d-none');
        bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
        showToast('Bem-vindo, ' + donoUser.nome + '! (Demo Dono de Pet)', 'success');
        const btnLD = document.querySelector('.btn-login');
        if (btnLD) btnLD.innerHTML = '<i class="fas fa-user"></i> ' + donoUser.nome;
        return;
    }

    // Demo — Cuidador (espelho de cuidador@example.com no banco)
    if (email === DEMO_CUIDADOR.email && senha === DEMO_CUIDADOR.senha) {
        const cuidadorUser = { id: 1, nome: 'Cuidador Teste', email: DEMO_CUIDADOR.email, tipo: 'cuidador', perfil: 'Cuidador' };
        localStorage.setItem('usuarioLogado', JSON.stringify(cuidadorUser));
        localStorage.setItem('token', 'demo-cuidador-token');
        usuarioLogado = cuidadorUser;
        errorDiv.classList.add('d-none');
        showToast('Bem-vindo, Cuidador Teste! Abrindo seu portal...', 'success');
        bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
        setTimeout(() => { window.location.href = 'cuidador.html'; }, 1200);
        return;
    }


    try {
        btnSubmit.disabled = true;
        btnSubmit.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Entrando...';
        const response = await fetch(API_BASE_URL + '/usuarios/login', {
            method: 'POST', headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, senha })
        });

        if (response.ok) {
            const result = await response.json();
            localStorage.setItem('token', result.accessToken);
            localStorage.setItem('usuarioLogado', JSON.stringify(result.usuario));
            usuarioLogado = result.usuario;

<<<<<<< HEAD
            // Inicializar CSRFManager para requisições seguras
            if (window.CSRFManager && result.accessToken) {
                await window.CSRFManager.initialize(result.accessToken).catch(err => console.error(err));
            }

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
            delete tentativasLogin[email];
            localStorage.setItem('tentativasLogin', JSON.stringify(tentativasLogin));
            errorDiv.classList.add('d-none');
            bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
            
            // Redirecionar admin para o dashboard, cuidador para o portal
<<<<<<< HEAD
            const perfil = (usuarioLogado.perfil || usuarioLogado.tipo || usuarioLogado.role || '').toLowerCase();
=======
            const perfil = (usuarioLogado.perfil || usuarioLogado.tipo || '').toLowerCase();
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
            if (perfil === 'admin' || perfil === 'administrador') {
                showToast('Bem-vindo, Administrador! Redirecionando...', 'success');
                setTimeout(() => { window.location.href = 'dashboard.html'; }, 1200);
            } else if (perfil === 'cuidador') {
                showToast('Bem-vindo, ' + usuarioLogado.nome + '! Abrindo seu portal...', 'success');
                setTimeout(() => { window.location.href = 'cuidador.html'; }, 1200);
            } else {
                // Usuário comum: atualizar botão na navbar
                showToast('Bem-vindo, ' + usuarioLogado.nome + '!', 'success');
                const btnL = document.querySelector('.btn-login');
                if (btnL) btnL.innerHTML = '<i class="fas fa-user"></i> ' + usuarioLogado.nome;
            }
        } else {
            if (!tentativasLogin[email]) tentativasLogin[email] = { tentativas: 1 };
            else tentativasLogin[email].tentativas++;
            const rest = 5 - tentativasLogin[email].tentativas;
            if (tentativasLogin[email].tentativas >= 5) {
                const bloqueio = new Date(); bloqueio.setMinutes(bloqueio.getMinutes() + 30);
                tentativasLogin[email].bloqueadoAte = bloqueio;
                errorDiv.textContent = 'Muitas tentativas. Conta bloqueada por 30 minutos.';
            } else if (response.status === 401) {
                errorDiv.textContent = 'E-mail ou senha incorretos. ' + (rest > 0 ? rest + ' tentativa(s) restante(s).' : '');
            } else {
                const result = await response.json().catch(() => ({}));
                errorDiv.textContent = result.message || 'E-mail ou senha inválidos.';
            }
            localStorage.setItem('tentativasLogin', JSON.stringify(tentativasLogin));
            errorDiv.classList.remove('d-none');
        }
    } catch (error) {
        // Erro de conexão (servidor offline): exibir mensagem clara
        errorDiv.classList.remove('d-none');
        errorDiv.textContent = 'Servidor offline. Use as credenciais demo:\n• Admin: admin@petconexao.com / Admin@123\n• Dono: usuario@petconexao.com / Usuario@123\n• Cuidador: cuidador@petconexao.com / Cuidador@123';
    } finally { btnSubmit.disabled = false; btnSubmit.innerHTML = 'Entrar'; }
});

// =====================================================================
// ESQUECI SENHA
// =====================================================================
document.getElementById('esqueciSenha')?.addEventListener('click', function (e) {
    e.preventDefault();
    bootstrap.Modal.getInstance(document.getElementById('loginModal')).hide();
    setTimeout(() => new bootstrap.Modal(document.getElementById('esqueciSenhaModal')).show(), 500);
});

document.getElementById('esqueciSenhaForm')?.addEventListener('submit', async function (e) {
    e.preventDefault();
    const email = document.getElementById('recuperarEmail').value.trim();
    const errorDiv = document.getElementById('recuperarError');
    const btnSubmit = this.querySelector('button[type="submit"]');
    try {
        btnSubmit.disabled = true;
        const response = await fetch(API_BASE_URL + '/usuarios/esqueci-senha', {
            method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ email })
        });
        if (response.ok) {
            showToast('Link de recuperação enviado para ' + email + '.', 'success');
            bootstrap.Modal.getInstance(document.getElementById('esqueciSenhaModal')).hide();
        } else if (response.status === 404) {
            errorDiv.classList.remove('d-none'); errorDiv.textContent = 'E-mail não encontrado em nossa base.';
        } else {
            errorDiv.classList.remove('d-none'); errorDiv.textContent = 'Erro ao enviar. Tente novamente.';
        }
    } catch (error) { errorDiv.classList.remove('d-none'); errorDiv.textContent = 'Sem conexão com o servidor.'; }
    finally { btnSubmit.disabled = false; }
});

// =====================================================================
// RENDERIZAR CUIDADORES
// =====================================================================
function carregarCuidadores(cuidadores) {
    if (!cuidadores) cuidadores = cuidadoresData;
    const container = document.getElementById('listaCuidadores');
    if (!container) return;
    let html = '';
    cuidadores.forEach((c, index) => {
        const estrelasInt = Math.floor(c.estrelas);
        const meia = c.estrelas % 1 !== 0;
        let estrelasHtml = '';
        for (let i = 1; i <= 5; i++) {
            if (i <= estrelasInt) estrelasHtml += '<i class="fas fa-star"></i>';
            else if (meia && i === estrelasInt + 1) estrelasHtml += '<i class="fas fa-star-half-alt"></i>';
            else estrelasHtml += '<i class="far fa-star"></i>';
        }
        html += `<div class="col-lg-4 col-md-6" data-aos="fade-up" data-aos-delay="${100 * (index + 1)}">
            <div class="sitter-card">
                <div class="sitter-img"><img src="${c.img}" alt="${c.nome}"></div>
                <div class="sitter-info">
                    <h4>${c.nome}</h4>
                    <p class="location">
                        <i class="fas fa-map-marker-alt"></i> ${c.cidade}
                        ${c.bairro ? `<span class="sitter-bairro">&mdash; ${c.bairro}</span>` : ''}
                    </p>
                    ${c.cep ? `<p class="sitter-cep"><i class="fas fa-map-pin"></i> CEP: ${c.cep}</p>` : ''}
                    <div class="rating">${estrelasHtml} <span>(${c.avaliacoes} avaliações)</span></div>
                    <p class="price">R$ ${c.preco} <small>/ noite</small></p>
                    <a class="btn-profile" onclick="abrirPerfilCuidador(${c.id})">Ver perfil</a>
                </div>
            </div>
        </div>`;
    });
    container.innerHTML = html;
}

// =====================================================================
// RENDERIZAR DEPOIMENTOS
// =====================================================================
function carregarDepoimentos() {
    const container = document.getElementById('listaDepoimentos');
    if (!container) return;
    const depoimentos = [
        { nome: 'Mariana Costa', img: 'https://images.unsplash.com/photo-1438761681033-6461ffad8d80', texto: 'Encontrei a cuidadora perfeita para meu cachorro. Ela mandava fotos todos os dias e meu pet ficou super feliz. Recomendo muito!', estrelas: 5 },
        { nome: 'Rafael Mendes', img: 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e', texto: 'Como cuidador, a plataforma me ajudou a organizar minha agenda e conseguir novos clientes. O sistema é muito intuitivo.', estrelas: 5 },
        { nome: 'Juliana Lima', img: 'https://monterre.com.br/app/uploads/2018/07/223229-x-dicas-de-como-cuidar-de-cachorro-em-apartamento.jpg', texto: 'Precisei viajar de última hora e consegui uma hospedagem em menos de 2 horas. Atendimento excelente e preço justo!', estrelas: 4.5 }
    ];
    let html = '';
    depoimentos.forEach((d, index) => {
        const estrelasInt = Math.floor(d.estrelas);
        const meia = d.estrelas % 1 !== 0;
        let starsHtml = '';
        for (let i = 1; i <= 5; i++) {
            if (i <= estrelasInt) starsHtml += '<i class="fas fa-star"></i>';
            else if (meia && i === estrelasInt + 1) starsHtml += '<i class="fas fa-star-half-alt"></i>';
            else starsHtml += '<i class="far fa-star"></i>';
        }
        html += `<div class="col-lg-4" data-aos="fade-up" data-aos-delay="${100 * (index + 1)}">
            <div class="testimonial-card">
                <div class="quote"><i class="fas fa-quote-right"></i></div>
                <p>"${d.texto}"</p>
                <div class="testimonial-author">
                    <img src="${d.img}?ixlib=rb-4.0.3&auto=format&fit=crop&w=100&q=80" alt="${d.nome}">
                    <div class="author-info"><h6>${d.nome}</h6><div class="stars">${starsHtml}</div></div>
                </div>
            </div>
        </div>`;
    });
    container.innerHTML = html;
}

// =====================================================================
// AGENDAMENTO FORM
// =====================================================================
// agendamentoForm submit removido — lógica migrada para agNextStep / agConfirmar

document.getElementById('pagamentoForm')?.addEventListener('submit', function (e) {
    e.preventDefault();
    const forma = document.getElementById('formaPagamento')?.value || 'pix';
    const formaLabel = { pix: 'PIX', cartao: 'Cartão de Crédito', debito: 'Cartão de Débito' }[forma] || forma;
    showToast('Pagamento via ' + formaLabel + ' confirmado! Cuidador notificado.', 'success');
    bootstrap.Modal.getInstance(document.getElementById('pagamentoModal')).hide();
});

// =====================================================================
// FORMULÁRIO DE CONTATO — validação completa com regras globais
// =====================================================================
document.getElementById('contatoForm')?.addEventListener('submit', function (e) {
    e.preventDefault();
    const nome     = document.getElementById('contatoNome')?.value.trim() || '';
    const email    = document.getElementById('contatoEmail')?.value.trim() || '';
    const assunto  = document.getElementById('contatoAssunto')?.value.trim() || '';
    const mensagem = document.getElementById('contatoMensagem')?.value.trim() || '';
    const feedback = document.getElementById('contatoFeedback');
    const btn      = document.getElementById('btnEnviarContato');

    const erroNome     = Validar.nome(nome);
    const erroEmail    = Validar.email(email);
    const erroAssunto  = Validar.obrigatorio(assunto, 'o assunto');
    const erroMensagem = Validar.obrigatorio(mensagem, 'sua mensagem');

    setFieldError('contatoNome',     erroNome);
    setFieldError('contatoEmail',    erroEmail);
    setFieldError('contatoAssunto',  erroAssunto);
    setFieldError('contatoMensagem', erroMensagem);

    if (erroNome || erroEmail || erroAssunto || erroMensagem) return;

    // Feedback de envio
    if (btn) { btn.disabled = true; btn.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>Enviando...'; }
    setTimeout(() => {
        if (feedback) {
            feedback.style.display = 'block';
            feedback.innerHTML = `<div class="alert alert-success d-flex align-items-center gap-2 mb-0">
                <i class="fas fa-check-circle fs-5"></i>
                <div><strong>Mensagem enviada!</strong> Entraremos em contato em até 24 horas no e-mail <strong>${email}</strong>.</div>
            </div>`;
        }
        showToast('Mensagem enviada com sucesso!', 'success');
        this.reset();
        if (btn) { btn.disabled = false; btn.innerHTML = '<i class="fas fa-paper-plane"></i> Enviar mensagem'; }
        setTimeout(() => { if (feedback) feedback.style.display = 'none'; }, 6000);
    }, 1200);
});

// =====================================================================
// INICIALIZAÇÃO
// =====================================================================
carregarCuidadores();
carregarDepoimentos();

// AOS Animations
if (typeof AOS !== 'undefined') AOS.init({ duration: 800, once: true, offset: 80 });

<<<<<<< HEAD
// =====================================================================
// LOGOUT & HISTÓRICO DE AGENDAMENTOS (DONO DE PET)
// =====================================================================
function logout() {
    if (confirm('Deseja realmente sair da sua conta?')) {
        localStorage.removeItem('token');
        localStorage.removeItem('usuarioLogado');
        sessionStorage.removeItem('petconexao_token');
        if (window.CSRFManager) window.CSRFManager.clear();
        window.location.reload();
    }
}
window.logout = logout;

function renderizarMeusAgendamentosList(meus, listContainer) {
    if (meus.length === 0) {
        listContainer.innerHTML = `
            <div class="text-center py-5">
                <i class="fas fa-calendar-times text-muted mb-3" style="font-size:48px; opacity:0.6;"></i>
                <p class="text-muted">Você ainda não solicitou nenhum agendamento.</p>
                <button class="btn btn-primary btn-sm mt-2" data-bs-dismiss="modal" onclick="document.getElementById('cuidadores').scrollIntoView({behavior:'smooth'})">Buscar Cuidadores</button>
            </div>`;
        return;
    }
    
    meus.sort((a, b) => new Date(b.criadoEm) - new Date(a.criadoEm));
    
    const statusBadges = {
        pendente: '<span class="badge bg-warning text-dark"><i class="fas fa-clock me-1"></i>Pendente</span>',
        confirmado: '<span class="badge bg-success"><i class="fas fa-check-circle me-1"></i>Confirmado</span>',
        concluido: '<span class="badge bg-primary"><i class="fas fa-star me-1"></i>Concluído</span>',
        cancelado: '<span class="badge bg-danger"><i class="fas fa-times-circle me-1"></i>Recusado</span>'
    };
    
    let html = '<div class="d-flex flex-column gap-3">';
    meus.forEach(ag => {
        const fmtDate = d => d ? new Date(d.split('T')[0] + 'T12:00:00').toLocaleDateString('pt-BR', { day: '2-digit', month: 'short' }) : '—';
        const dataIn  = fmtDate(ag.checkIn);
        const dataOut = ag.checkOut ? ' → ' + fmtDate(ag.checkOut) : '';
        const servicosList = ag.servico || 'Serviço';
        const total = ag.total ? 'R$ ' + ag.total.toFixed(2).replace('.', ',') : '—';
        const badge = statusBadges[ag.status] || `<span class="badge bg-secondary">${ag.status}</span>`;
        
        html += `
            <div class="card p-3" style="background:rgba(255,255,255,0.05); border:1px solid rgba(255,255,255,0.08); border-radius:12px; text-align:left;">
                <div class="d-flex justify-content-between align-items-start mb-2 flex-wrap gap-2">
                    <div>
                        <h6 class="fw-bold mb-1" style="color:#fff;"><i class="fas fa-user-circle text-primary me-2"></i>Cuidador: ${ag.cuidadorNome}</h6>
                        <span class="text-muted small"><i class="fas fa-map-marker-alt me-1"></i>${ag.cidade || ''}</span>
                    </div>
                    <div>
                        ${badge}
                    </div>
                </div>
                <div class="row g-2 mt-2 pt-2" style="border-top: 1px solid rgba(255,255,255,0.05);">
                    <div class="col-sm-6">
                        <p class="mb-1 text-muted small"><i class="fas fa-paw me-1"></i> Pet: <strong class="text-white">${ag.petNome}</strong> (${ag.petTipo}, ${ag.petPorte})</p>
                        <p class="mb-1 text-muted small"><i class="fas fa-concierge-bell me-1"></i> Serviços: <span class="text-white">${servicosList}</span></p>
                    </div>
                    <div class="col-sm-6 text-sm-end">
                        <p class="mb-1 text-muted small"><i class="fas fa-calendar me-1"></i> Período: <span class="text-white">${dataIn}${dataOut}</span></p>
                        <p class="mb-0 text-muted small"><i class="fas fa-tag me-1"></i> Total: <strong class="text-white">${total}</strong></p>
                    </div>
                </div>
                ${ag.notas ? `<p class="mt-2 mb-0 small text-muted font-italic" style="background:rgba(0,0,0,0.1); padding:8px; border-radius:6px;"><i class="fas fa-sticky-note me-1"></i>Obs: ${ag.notas}</p>` : ''}
            </div>
        `;
    });
    html += '</div>';
    listContainer.innerHTML = html;
}

function abrirMeusAgendamentos() {
    const listContainer = document.getElementById('meusAgendamentosLista');
    if (!listContainer) return;
    
    if (!usuarioLogado) {
        showToast('Faça login para ver seus agendamentos.', 'info');
        return;
    }
    
    const token = localStorage.getItem('token');
    const isDemo = !token || token.startsWith('demo-');

    if (!isDemo) {
        // Carregamento via API (Online)
        listContainer.innerHTML = `
            <div class="text-center py-5">
                <span class="spinner-border spinner-border-sm me-2 text-primary"></span>Carregando agendamentos...
            </div>`;
        new bootstrap.Modal(document.getElementById('meusAgendamentosModal')).show();

        fetch(API_BASE_URL + '/agendamentos/usuario/' + usuarioLogado.id, {
            method: 'GET',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        })
        .then(res => {
            if (!res.ok) throw new Error('Erro ao obter agendamentos da API');
            return res.json();
        })
        .then(resData => {
            const meus = resData.data || [];
            renderizarMeusAgendamentosList(meus, listContainer);
        })
        .catch(err => {
            console.error(err);
            listContainer.innerHTML = `
                <div class="text-center py-5 text-danger">
                    <i class="fas fa-exclamation-triangle mb-2" style="font-size:32px;"></i>
                    <p>Erro ao conectar com o banco de dados para listar agendamentos.</p>
                </div>`;
        });
        return;
    }

    // Carregamento via LocalStorage (Demo Offline)
    const all = JSON.parse(localStorage.getItem('meusAgendamentos') || '[]');
    const meus = all.filter(a => a.donoId === usuarioLogado.id);
    renderizarMeusAgendamentosList(meus, listContainer);
    new bootstrap.Modal(document.getElementById('meusAgendamentosModal')).show();
}
window.abrirMeusAgendamentos = abrirMeusAgendamentos;

=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
// Restaurar sessão e ajustar navbar por tipo de usuário
const logado = localStorage.getItem('usuarioLogado');
if (logado) {
    try {
        usuarioLogado = JSON.parse(logado);
<<<<<<< HEAD
        const token = localStorage.getItem('token');
        if (window.CSRFManager && token && !token.startsWith('demo-')) {
            window.CSRFManager.initialize(token).catch(err => console.error(err));
        }
        const perfil = (usuarioLogado?.perfil || usuarioLogado?.tipo || usuarioLogado?.role || '').toLowerCase();
        const nome   = usuarioLogado?.nome || '';

        const btnPortal   = document.getElementById('btnMeuPortal');
        const btnLabel    = document.getElementById('btnPortalLabel');
        const btnNavLogin = document.getElementById('btnNavLogin');
        const btnL        = document.querySelector('.btn-login');
        const btnRegister = document.querySelector('.btn-register');
        const btnLogout   = document.getElementById('btnNavLogout');
        const btnAgend    = document.getElementById('btnNavAgendamentos');

        if (btnLogout) btnLogout.classList.remove('d-none');
        if (btnRegister) btnRegister.classList.add('d-none');
=======
        const perfil = (usuarioLogado?.perfil || usuarioLogado?.tipo || '').toLowerCase();
        const nome   = usuarioLogado?.nome || '';

        const btnPortal  = document.getElementById('btnMeuPortal');
        const btnLabel   = document.getElementById('btnPortalLabel');
        const btnNavLogin = document.getElementById('btnNavLogin');
        const btnL       = document.querySelector('.btn-login');
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

        if (perfil === 'admin' || perfil === 'administrador') {
            // Admin: mostra botão "Dashboard" na navbar
            if (btnPortal) { btnPortal.href = 'dashboard.html'; btnPortal.classList.remove('d-none'); }
            if (btnLabel) btnLabel.textContent = 'Dashboard';
            if (btnNavLogin) btnNavLogin.style.display = 'none';
        } else if (perfil === 'cuidador') {
            // Cuidador: mostra botão "Meu Portal" na navbar
            if (btnPortal) { btnPortal.href = 'cuidador.html'; btnPortal.classList.remove('d-none'); }
            if (btnLabel) btnLabel.textContent = 'Meu Portal';
            if (btnNavLogin) btnNavLogin.style.display = 'none';
        } else {
            // Dono de pet: atualiza o botão de login com o nome
<<<<<<< HEAD
            if (btnL && nome) {
                btnL.innerHTML = '<i class="fas fa-user"></i> ' + nome;
                btnNavLogin.removeAttribute('data-bs-toggle');
                btnNavLogin.removeAttribute('data-bs-target');
                btnNavLogin.addEventListener('click', function(e) {
                    e.preventDefault();
                    abrirMeusAgendamentos();
                });
            }
            if (btnAgend) btnAgend.classList.remove('d-none');
=======
            if (btnL && nome) btnL.innerHTML = '<i class="fas fa-user"></i> ' + nome;
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        }
    } catch (e) { localStorage.removeItem('usuarioLogado'); }
}

// Scroll suave
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        const href = this.getAttribute('href');
        if (href === '#') return;
        const target = document.querySelector(href);
        if (target) { e.preventDefault(); target.scrollIntoView({ behavior: 'smooth' }); }
    });
});

// Navbar scroll
window.addEventListener('scroll', function () {
    const navbar = document.querySelector('.navbar');
    if (!navbar) return;
    if (window.scrollY > 50) { navbar.style.background = 'rgba(255,255,255,0.98)'; navbar.style.boxShadow = '0 2px 20px rgba(0,0,0,0.1)'; }
    else { navbar.style.background = 'rgba(255,255,255,0.95)'; navbar.style.boxShadow = 'none'; }

    const sections = document.querySelectorAll('section');
    const navLinks = document.querySelectorAll('.nav-link');
    let current = '';
    sections.forEach(section => { if (scrollY >= section.offsetTop - 100) current = section.getAttribute('id'); });
    navLinks.forEach(link => {
        link.classList.remove('active');
        if (link.getAttribute('href') === '#' + current) link.classList.add('active');
    });
});

// Busca de cuidadores
document.getElementById('btnBuscar')?.addEventListener('click', function () {
    const query = document.getElementById('buscaCidade').value;
    if (!query.trim()) { showToast('Digite sua cidade ou CEP para buscar cuidadores.', 'info'); return; }
    buscarCuidadores(query);
});

document.getElementById('btnMinhaLocalizacao')?.addEventListener('click', buscarPorLocalizacaoAtual);

// =====================================================================
// SEÇÃO CUIDADOR — Toggle, Upload com Drag-and-Drop e Gestão de Arquivos
// =====================================================================

// Armazena os arquivos selecionados em memória
let curriculoFiles = [];
let cursosFiles = [];

/**
 * Exibe ou oculta a seção de cuidador conforme o tipo selecionado
 * Chamada pelo onchange do select #regTipo
 */
function toggleCuidadorSection() {
    const tipo = document.getElementById('regTipo')?.value;
    const secao = document.getElementById('secaoCuidador');
    if (!secao) return;

    if (tipo === 'cuidador') {
        secao.style.display = 'block';
        // Inicializa drag-and-drop na primeira abertura
        setupDropArea('dropCurriculo', 'fileCurriculo', curriculoFiles, 'listaCurriculo', false);
        setupDropArea('dropCursos', 'fileCursos', cursosFiles, 'listaCursos', true);
    } else {
        secao.style.display = 'none';
        // Limpa arquivos ao trocar de tipo
        curriculoFiles.length = 0;
        cursosFiles.length = 0;
        renderFileList(curriculoFiles, 'listaCurriculo');
        renderFileList(cursosFiles, 'listaCursos');
    }
}
window.toggleCuidadorSection = toggleCuidadorSection;

/**
 * Configura drag-and-drop e input file para uma área de upload
 * @param {string} dropId   - ID do div .upload-drop-area
 * @param {string} inputId  - ID do <input type="file">
 * @param {Array}  arr      - Array de arquivos compartilhado
 * @param {string} listId   - ID do div .file-list-container
 * @param {boolean} multiple - Permite múltiplos arquivos
 */
function setupDropArea(dropId, inputId, arr, listId, multiple) {
    const drop = document.getElementById(dropId);
    const input = document.getElementById(inputId);
    if (!drop || !input || drop._ready) return;
    drop._ready = true;

    // Highlight ao arrastar
    ['dragenter', 'dragover'].forEach(ev => {
        drop.addEventListener(ev, e => { e.preventDefault(); drop.classList.add('dragover'); });
    });
    ['dragleave', 'drop'].forEach(ev => {
        drop.addEventListener(ev, e => { e.preventDefault(); drop.classList.remove('dragover'); });
    });

    // Soltar arquivos na área
    drop.addEventListener('drop', e => {
        const dropped = Array.from(e.dataTransfer.files);
        addFiles(dropped, arr, listId, multiple);
    });

    // Seleção via clique
    input.addEventListener('change', function () {
        addFiles(Array.from(this.files), arr, listId, multiple);
        this.value = ''; // reset para permitir re-selecionar o mesmo arquivo
    });
}

/**
 * Adiciona arquivos ao array com validação de tamanho e duplicatas
 */
function addFiles(newFiles, arr, listId, multiple) {
    const MAX = 5 * 1024 * 1024; // 5 MB

    newFiles.forEach(file => {
        // Validação de tamanho
        if (file.size > MAX) {
            showToast(`"${file.name}" é muito grande. Tamanho máximo: 5MB.`, 'error');
            return;
        }
        // Modo único: substitui o arquivo existente
        if (!multiple) {
            arr.length = 0;
            arr.push(file);
            return;
        }
        // Modo múltiplo: evita duplicatas
        const isDup = arr.some(f => f.name === file.name && f.size === file.size);
        if (!isDup) arr.push(file);
    });

    renderFileList(arr, listId);
}
window.addFiles = addFiles;

/**
 * Renderiza a lista de arquivos adicionados com botão de remover
 */
function renderFileList(arr, listId) {
    const container = document.getElementById(listId);
    if (!container) return;

    if (!arr.length) { container.innerHTML = ''; return; }

    // Ícones por extensão
    const iconMap = {
        pdf:  'fas fa-file-pdf pdf-icon',
        doc:  'fas fa-file-word',
        docx: 'fas fa-file-word',
        jpg:  'fas fa-file-image img-icon',
        jpeg: 'fas fa-file-image img-icon',
        png:  'fas fa-file-image img-icon',
    };

    container.innerHTML = arr.map((file, idx) => {
        const ext = file.name.split('.').pop().toLowerCase();
        const iconCls = iconMap[ext] || 'fas fa-file-alt';
        const kb = (file.size / 1024).toFixed(0);
        return `<div class="file-item">
            <i class="${iconCls} file-icon"></i>
            <span class="file-name" title="${file.name}">${file.name}</span>
            <span class="file-size">${kb} KB</span>
            <button type="button" class="btn-remove-file"
                onclick="removeFile('${listId}', ${idx})"
                title="Remover arquivo">
                <i class="fas fa-times-circle"></i>
            </button>
        </div>`;
    }).join('');
}
window.renderFileList = renderFileList;

/**
 * Remove um arquivo da lista pelo índice
 */
function removeFile(listId, idx) {
    let arr;
    if (listId === 'listaCurriculo') arr = curriculoFiles;
    else if (listId === 'listaCursos')   arr = cursosFiles;
    else return;

    arr.splice(idx, 1);
    renderFileList(arr, listId);
    showToast('Arquivo removido.', 'info');
}
window.removeFile = removeFile;

// =====================================================================
// Validação extra no submit do cadastro para cuidadores
// =====================================================================
(function patchRegisterFormCuidador() {
    const form = document.getElementById('registerForm');
    if (!form) return;

    form.addEventListener('submit', function checkCuidador(e) {
        const tipo = document.getElementById('regTipo')?.value;
        if (tipo !== 'cuidador') return; // só valida se for cuidador

        const termo = document.getElementById('checkTermosCuidador');
        if (termo && !termo.checked) {
            e.stopImmediatePropagation();
            e.preventDefault();
            showToast('Você precisa aceitar os termos de cuidador para continuar.', 'warning');
            termo.closest('.cuidador-termo')?.scrollIntoView({ behavior: 'smooth', block: 'center' });
            return;
        }

        if (!curriculoFiles.length) {
            e.stopImmediatePropagation();
            e.preventDefault();
            showToast('Envie seu currículo para se candidatar como cuidador.', 'warning');
            document.getElementById('dropCurriculo')?.scrollIntoView({ behavior: 'smooth', block: 'center' });
        }
    }, true); // captura antes do handler principal
})();
