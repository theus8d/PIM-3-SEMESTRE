// PetConexão — Portal do Cuidador
// Lógica de autenticação, agendamentos e calendário

(function () {
    'use strict';

    // =====================================================================
    // ESTADO
    // =====================================================================
<<<<<<< HEAD
    const API_BASE_URL = 'http://localhost:5000/api/v1';
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    let agendamentos = [];
    let cuidadorUser = null;
    let calDate = new Date();
    let filtroAtivo = 'todos';

    // =====================================================================
    // INICIALIZAÇÃO
    // =====================================================================
<<<<<<< HEAD
    async function init() {
=======
    function init() {
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        const stored = localStorage.getItem('usuarioLogado');
        if (!stored) { window.location.href = 'index.html'; return; }

        try { cuidadorUser = JSON.parse(stored); } catch { window.location.href = 'index.html'; return; }

<<<<<<< HEAD
        const tipo = (cuidadorUser.perfil || cuidadorUser.tipo || cuidadorUser.role || '').toLowerCase();
        if (tipo !== 'cuidador') { window.location.href = 'index.html'; return; }

        aplicarDadosUsuario();
        await carregarAgendamentos();
=======
        const tipo = (cuidadorUser.perfil || cuidadorUser.tipo || '').toLowerCase();
        if (tipo !== 'cuidador') { window.location.href = 'index.html'; return; }

        aplicarDadosUsuario();
        carregarAgendamentos();
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        renderStats();
        renderLista();
        renderCal();
        iniciarFiltros();
    }

    // =====================================================================
    // DADOS DO USUÁRIO NA UI
    // =====================================================================
    function aplicarDadosUsuario() {
        const nome = cuidadorUser.nome || 'Cuidador';
        const inicial = nome.charAt(0).toUpperCase();

        setEl('welcomeName', nome);
        setEl('topbarName', nome);
        setEl('topbarAvatar', inicial);
        setEl('pfNome', nome);
        setEl('pfEmail', cuidadorUser.email || '—');

        const subtitle = document.getElementById('welcomeDate');
        if (subtitle) {
            const now = new Date();
            const hora = now.getHours();
            const saudacao = hora < 12 ? 'Bom dia' : hora < 18 ? 'Boa tarde' : 'Boa noite';
            subtitle.textContent = `${saudacao}! Hoje é ${now.toLocaleDateString('pt-BR', { weekday: 'long', day: 'numeric', month: 'long', year: 'numeric' })}.`;
        }
    }

    function setEl(id, text) {
        const el = document.getElementById(id);
        if (el) el.textContent = text;
    }

    // =====================================================================
    // AGENDAMENTOS
    // =====================================================================
<<<<<<< HEAD
    async function carregarAgendamentos() {
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');

        if (!isDemo) {
            try {
                const response = await fetch(API_BASE_URL + '/agendamentos/cuidador/meus-agendamentos', {
                    method: 'GET',
                    headers: {
                        'Authorization': `Bearer ${token}`
                    }
                });

                if (response.ok) {
                    agendamentos = await response.json();
                } else {
                    console.error('Erro ao obter agendamentos online');
                    mostrarToast('⚠️ Erro ao carregar agendamentos do banco de dados.', 'red');
                }
            } catch (err) {
                console.error(err);
                mostrarToast('❌ Erro de conexão com o banco de dados.', 'red');
            }
        } else {
            agendamentos = JSON.parse(localStorage.getItem('meusAgendamentos') || '[]');
        }
=======
    function carregarAgendamentos() {
        agendamentos = JSON.parse(localStorage.getItem('meusAgendamentos') || '[]');
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
    }

    function salvarAgendamentos() {
        localStorage.setItem('meusAgendamentos', JSON.stringify(agendamentos));
    }

    function renderStats() {
<<<<<<< HEAD
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');
        const meusAgs = isDemo ? agendamentos.filter(a => a.cuidadorId === cuidadorUser.id) : agendamentos;

        const pend  = meusAgs.filter(a => a.status === 'pendente').length;
        const conf  = meusAgs.filter(a => a.status === 'confirmado').length;
        const conc  = meusAgs.filter(a => a.status === 'concluido').length;
        const rec   = meusAgs.filter(a => a.status === 'concluido').reduce((s, a) => s + (a.total || 0), 0);
=======
        const pend  = agendamentos.filter(a => a.status === 'pendente').length;
        const conf  = agendamentos.filter(a => a.status === 'confirmado').length;
        const conc  = agendamentos.filter(a => a.status === 'concluido').length;
        const rec   = agendamentos.filter(a => a.status === 'concluido').reduce((s, a) => s + (a.total || 0), 0);
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

        setEl('statPendente',  pend);
        setEl('statConfirmado', conf);
        setEl('statConcluido', conc);
        setEl('statReceita',   'R$' + rec.toFixed(0));
    }

    function renderLista() {
        const el = document.getElementById('listaAgendamentos');
        if (!el) return;

<<<<<<< HEAD
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');
        const meusAgs = isDemo ? agendamentos.filter(a => a.cuidadorId === cuidadorUser.id) : agendamentos;

        const filtrado = filtroAtivo === 'todos'
            ? meusAgs
            : meusAgs.filter(a => a.status === filtroAtivo);
=======
        const filtrado = filtroAtivo === 'todos'
            ? agendamentos
            : agendamentos.filter(a => a.status === filtroAtivo);
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab

        if (!filtrado.length) {
            el.innerHTML = `<div class="empty-state">
                <i class="fas fa-calendar-plus"></i>
                <p>${filtroAtivo === 'todos'
                    ? 'Nenhuma solicitação ainda.<br>Quando donos de pet solicitarem seus serviços, elas aparecerão aqui!'
                    : 'Nenhum agendamento com status <strong>' + filtroAtivo + '</strong> no momento.'
                }</p>
            </div>`;
            return;
        }

        const sorted = [...filtrado].sort((a, b) => new Date(b.criadoEm) - new Date(a.criadoEm));
        el.innerHTML = sorted.map((ag) => {
            const origIdx = agendamentos.indexOf(ag);
            return buildAgItem(ag, origIdx);
        }).join('');
    }

    function buildAgItem(ag, idx) {
        const iconMap = { pendente: 'fa-clock', confirmado: 'fa-check-circle', concluido: 'fa-star', cancelado: 'fa-times-circle' };
        const icon = iconMap[ag.status] || 'fa-circle';

        const fmtDate = d => d ? new Date(d + 'T12:00:00').toLocaleDateString('pt-BR', { day: '2-digit', month: 'short' }) : '—';
        const dataIn  = fmtDate(ag.checkIn);
        const dataOut = ag.checkOut ? ' → ' + fmtDate(ag.checkOut) : '';
        const servico = ag.servico ? ag.servico.charAt(0).toUpperCase() + ag.servico.slice(1) : 'Serviço';
        const total   = ag.total ? 'R$ ' + ag.total.toFixed(2).replace('.', ',') : '—';
        const criadoEm = ag.criadoEm ? new Date(ag.criadoEm).toLocaleDateString('pt-BR') : '';

        let actions = '';
        if (ag.status === 'pendente') {
            actions = `<div class="ag-actions">
                <button class="btn-action btn-accept" onclick="aceitarAg(${idx})"><i class="fas fa-check"></i> Aceitar</button>
                <button class="btn-action btn-reject" onclick="recusarAg(${idx})"><i class="fas fa-times"></i> Recusar</button>
            </div>`;
        } else if (ag.status === 'confirmado') {
            actions = `<div class="ag-actions">
                <button class="btn-action btn-complete" onclick="concluirAg(${idx})"><i class="fas fa-flag-checkered"></i> Marcar concluído</button>
            </div>`;
        }

        return `<div class="ag-item">
            <div class="ag-icon ${ag.status}"><i class="fas ${icon}"></i></div>
            <div class="ag-info">
<<<<<<< HEAD
                <h6>🐾 ${ag.petNome || 'Pet'} (${ag.petTipo || ''}, ${ag.petPorte || ''}) &nbsp;·&nbsp; <i class="fas fa-user-circle"></i> ${ag.clienteNome || 'Dono de Pet'}</h6>
                <p><i class="fas fa-concierge-bell" style="margin-right:4px;color:#667eea"></i>${servico} &nbsp;·&nbsp; <i class="fas fa-calendar" style="margin-right:4px;color:#667eea"></i>${dataIn}${dataOut}</p>
                <p><i class="fas fa-tag" style="margin-right:4px;color:#C850C0"></i>${total} ${criadoEm ? '&nbsp;·&nbsp; Solicitado em ' + criadoEm : ''}</p>
                ${ag.notes || ag.notas ? `<p style="font-style:italic;color:rgba(255,255,255,0.45);margin-top:3px"><i class="fas fa-sticky-note" style="margin-right:4px"></i>${ag.notes || ag.notas}</p>` : ''}
=======
                <h6>🐾 ${ag.petNome || 'Pet'} (${ag.petTipo || ''}, porte ${ag.petPorte || ''})</h6>
                <p><i class="fas fa-concierge-bell" style="margin-right:4px;color:#667eea"></i>${servico} &nbsp;·&nbsp; <i class="fas fa-calendar" style="margin-right:4px;color:#667eea"></i>${dataIn}${dataOut}</p>
                <p><i class="fas fa-tag" style="margin-right:4px;color:#C850C0"></i>${total} ${criadoEm ? '&nbsp;·&nbsp; Solicitado em ' + criadoEm : ''}</p>
                ${ag.notas ? `<p style="font-style:italic;color:rgba(255,255,255,0.45);margin-top:3px"><i class="fas fa-sticky-note" style="margin-right:4px"></i>${ag.notas}</p>` : ''}
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                <div><span class="ag-badge badge-${ag.status}">${ag.status}</span></div>
                ${actions}
            </div>
        </div>`;
    }

    // =====================================================================
    // AÇÕES DOS AGENDAMENTOS
    // =====================================================================
<<<<<<< HEAD
    async function atualizarAgendamentoOnline(ag) {
        const token = localStorage.getItem('token');
        const headers = window.CSRFManager ? window.CSRFManager.getHeaders() : {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        };

        try {
            const response = await fetch(API_BASE_URL + '/agendamentos/' + ag.id, {
                method: 'PUT',
                headers: headers,
                body: JSON.stringify({
                    id: ag.id,
                    usuarioId: ag.usuarioId,
                    cuidadorId: ag.cuidadorId,
                    data: ag.data,
                    status: ag.status,
                    petNome: ag.petNome,
                    petTipo: ag.petTipo,
                    petPorte: ag.petPorte,
                    servico: ag.servico,
                    checkIn: ag.checkIn,
                    checkOut: ag.checkOut,
                    notas: ag.notas || '',
                    total: ag.total
                })
            });

            if (!response.ok) {
                const err = await response.json().catch(() => ({}));
                throw new Error(err.mensagem || 'Erro ao salvar alteração');
            }
            return true;
        } catch (err) {
            console.error(err);
            mostrarToast('❌ Erro ao atualizar status no banco de dados.', 'red');
            return false;
        }
    }

    async function aceitarAg(idx) {
        const ag = agendamentos[idx];
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');

        const oldStatus = ag.status;
        ag.status = 'confirmado';

        if (!isDemo) {
            const ok = await atualizarAgendamentoOnline(ag);
            if (!ok) {
                ag.status = oldStatus;
                return;
            }
        } else {
            salvarAgendamentos();
        }

=======
    function aceitarAg(idx) {
        agendamentos[idx].status = 'confirmado';
        salvarAgendamentos();
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        renderStats(); renderLista(); renderCal();
        mostrarToast('✅ Agendamento confirmado com sucesso!', 'green');
    }

<<<<<<< HEAD
    async function recusarAg(idx) {
        if (!confirm('Tem certeza que deseja recusar esta solicitação?')) return;
        const ag = agendamentos[idx];
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');

        const oldStatus = ag.status;
        ag.status = 'cancelado';

        if (!isDemo) {
            const ok = await atualizarAgendamentoOnline(ag);
            if (!ok) {
                ag.status = oldStatus;
                return;
            }
        } else {
            salvarAgendamentos();
        }

=======
    function recusarAg(idx) {
        if (!confirm('Tem certeza que deseja recusar esta solicitação?')) return;
        agendamentos[idx].status = 'cancelado';
        salvarAgendamentos();
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        renderStats(); renderLista(); renderCal();
        mostrarToast('❌ Solicitação recusada.', 'red');
    }

<<<<<<< HEAD
    async function concluirAg(idx) {
        const ag = agendamentos[idx];
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');

        const oldStatus = ag.status;
        ag.status = 'concluido';

        if (!isDemo) {
            const ok = await atualizarAgendamentoOnline(ag);
            if (!ok) {
                ag.status = oldStatus;
                return;
            }
        } else {
            salvarAgendamentos();
        }

=======
    function concluirAg(idx) {
        agendamentos[idx].status = 'concluido';
        salvarAgendamentos();
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        renderStats(); renderLista(); renderCal();
        mostrarToast('🎉 Serviço marcado como concluído!', 'green');
    }

    window.aceitarAg  = aceitarAg;
    window.recusarAg  = recusarAg;
    window.concluirAg = concluirAg;

    // =====================================================================
    // FILTROS
    // =====================================================================
    function iniciarFiltros() {
        document.querySelectorAll('.btn-filter').forEach(btn => {
            btn.addEventListener('click', function () {
                filtroAtivo = this.dataset.filter;
                document.querySelectorAll('.btn-filter').forEach(b => b.classList.remove('active'));
                this.classList.add('active');
                renderLista();
            });
        });
    }

    // =====================================================================
    // CALENDÁRIO
    // =====================================================================
    function renderCal() {
        const y = calDate.getFullYear();
        const m = calDate.getMonth();
        const monthStr = calDate.toLocaleDateString('pt-BR', { month: 'long', year: 'numeric' });
        setEl('calTitle', monthStr.charAt(0).toUpperCase() + monthStr.slice(1));

        const firstDay    = new Date(y, m, 1).getDay();
        const daysInMonth = new Date(y, m + 1, 0).getDate();
        const today       = new Date();

<<<<<<< HEAD
        // Dias com agendamentos confirmados ou pendentes neste mês do cuidador
        const daysWithAg = new Set();
        const token = localStorage.getItem('token');
        const isDemo = !token || token.startsWith('demo-');

        agendamentos
            .filter(a => (isDemo ? a.cuidadorId === cuidadorUser.id : true) && (a.status === 'confirmado' || a.status === 'pendente'))
            .forEach(a => {
                if (a.checkIn) {
                    const d = new Date(a.checkIn.split('T')[0] + 'T12:00:00');
=======
        // Dias com agendamentos confirmados ou pendentes neste mês
        const daysWithAg = new Set();
        agendamentos
            .filter(a => a.status === 'confirmado' || a.status === 'pendente')
            .forEach(a => {
                if (a.checkIn) {
                    const d = new Date(a.checkIn + 'T12:00:00');
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                    if (d.getFullYear() === y && d.getMonth() === m) daysWithAg.add(d.getDate());
                }
            });

        const headers = ['Dom','Seg','Ter','Qua','Qui','Sex','Sáb']
            .map(d => `<div class="cal-header">${d}</div>`).join('');

        let cells = '';
        for (let i = 0; i < firstDay; i++) cells += '<div class="cal-day empty"></div>';
        for (let d = 1; d <= daysInMonth; d++) {
            const isToday = today.getFullYear() === y && today.getMonth() === m && today.getDate() === d;
            const hasAg   = daysWithAg.has(d);
            cells += `<div class="cal-day ${isToday ? 'today' : ''} ${hasAg ? 'has-ag' : ''}">${d}</div>`;
        }

        document.getElementById('calGrid').innerHTML = headers + cells;
    }

    function calMes(dir) {
        calDate.setMonth(calDate.getMonth() + dir);
        renderCal();
    }
    window.calMes = calMes;

    // =====================================================================
    // TOAST DE FEEDBACK
    // =====================================================================
    function mostrarToast(msg, tipo) {
        const t = document.createElement('div');
        const cor = tipo === 'green' ? '#10b981' : tipo === 'red' ? '#ef4444' : '#667eea';
        t.style.cssText = `position:fixed;bottom:24px;right:24px;background:${cor};color:#fff;padding:12px 20px;border-radius:12px;font-size:14px;font-weight:600;box-shadow:0 8px 24px rgba(0,0,0,0.3);z-index:9999;opacity:1;transition:opacity 0.4s;`;
        t.textContent = msg;
        document.body.appendChild(t);
        setTimeout(() => { t.style.opacity = '0'; setTimeout(() => t.remove(), 400); }, 3500);
    }

    // =====================================================================
    // LOGOUT
    // =====================================================================
    function fazerLogout() {
        localStorage.removeItem('usuarioLogado');
        localStorage.removeItem('token');
<<<<<<< HEAD
        if (window.CSRFManager) window.CSRFManager.clear();
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
        window.location.href = 'index.html';
    }
    window.fazerLogout = fazerLogout;

    // =====================================================================
    // START
    // =====================================================================
    document.addEventListener('DOMContentLoaded', init);
})();
