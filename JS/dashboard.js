// PetConexão — painel administrativo

const API_BASE_URL = 'http://localhost:5000/api/v1';

// Dados de demonstracao - substitua por fetch a API quando disponivel
const DEMO = {
    agendamentos: [
        { id: 1, cliente: 'Mariana Costa', cuidador: 'Bruno Meneguella', servico: 'Hospedagem', data: '2026-05-10', valor: 'R$ 150,00', status: 'Concluído' },
        { id: 2, cliente: 'Rafael Mendes', cuidador: 'Gustavo Felicio', servico: 'Creche', data: '2026-05-12', valor: 'R$ 60,00', status: 'Confirmado' },
        { id: 3, cliente: 'Juliana Lima', cuidador: 'Igor Castro', servico: 'Passeio', data: '2026-05-14', valor: 'R$ 45,00', status: 'Pendente' },
        { id: 4, cliente: 'Pedro Alves', cuidador: 'Matheus Gallego', servico: 'Hospedagem', data: '2026-05-15', valor: 'R$ 110,00', status: 'Cancelado' },
        { id: 5, cliente: 'Ana Souza', cuidador: 'Pietro Selucio', servico: 'Creche', data: '2026-05-16', valor: 'R$ 48,00', status: 'Confirmado' },
        { id: 6, cliente: 'Carlos Lima', cuidador: 'Yuri Galotto', servico: 'Passeio', data: '2026-05-17', valor: 'R$ 52,00', status: 'Pendente' },
        { id: 7, cliente: 'Fernanda Reis', cuidador: 'Bruno Meneguella', servico: 'Hospedagem', data: '2026-05-18', valor: 'R$ 200,00', status: 'Confirmado' },
        { id: 8, cliente: 'Lucas Barros', cuidador: 'Gustavo Felicio', servico: 'Creche', data: '2026-05-19', valor: 'R$ 60,00', status: 'Pendente' },
    ],
    cuidadores: [
        { id: 1, nome: 'Bruno Meneguella', cidade: 'Sao Paulo', estado: 'SP', avaliacoes: 48, estrelas: 4.5, preco: 50, agendamentos: 23, status: 'Ativo' },
        { id: 2, nome: 'Gustavo Felicio', cidade: 'Rio de Janeiro', estado: 'RJ', avaliacoes: 73, estrelas: 5.0, preco: 60, agendamentos: 41, status: 'Ativo' },
        { id: 3, nome: 'Igor Castro', cidade: 'Belo Horizonte', estado: 'MG', avaliacoes: 27, estrelas: 4.0, preco: 45, agendamentos: 15, status: 'Ativo' },
        { id: 4, nome: 'Matheus Gallego', cidade: 'Porto Alegre', estado: 'RS', avaliacoes: 62, estrelas: 4.8, preco: 55, agendamentos: 33, status: 'Ativo' },
        { id: 5, nome: 'Pietro Selucio', cidade: 'Salvador', estado: 'BA', avaliacoes: 41, estrelas: 4.2, preco: 48, agendamentos: 19, status: 'Inativo' },
        { id: 6, nome: 'Yuri Galotto', cidade: 'Curitiba', estado: 'PR', avaliacoes: 35, estrelas: 4.3, preco: 52, agendamentos: 17, status: 'Pendente' },
    ],
    usuarios: [
        { id: 1, nome: 'Mariana Costa', email: 'mariana@email.com', tipo: 'Dono', cadastro: '2026-01-10', status: 'Ativo' },
        { id: 2, nome: 'Rafael Mendes', email: 'rafael@email.com', tipo: 'Cuidador', cadastro: '2026-01-15', status: 'Ativo' },
        { id: 3, nome: 'Admin PetConexao', email: 'petconexaooficial@gmail.com', tipo: 'Admin', cadastro: '2026-01-01', status: 'Ativo' },
        { id: 4, nome: 'Juliana Lima', email: 'juliana@email.com', tipo: 'Dono', cadastro: '2026-02-05', status: 'Ativo' },
        { id: 5, nome: 'Pedro Alves', email: 'pedro@email.com', tipo: 'Dono', cadastro: '2026-02-20', status: 'Bloqueado' },
        { id: 6, nome: 'Ana Souza', email: 'ana@email.com', tipo: 'Dono', cadastro: '2026-03-01', status: 'Ativo' },
        { id: 7, nome: 'Carlos Lima', email: 'carlos@email.com', tipo: 'Cuidador', cadastro: '2026-03-10', status: 'Inativo' },
    ]
};

// Troca a secao visivel da SPA e atualiza o titulo
function navegarPara(section) {
    document.querySelectorAll('.dash-section').forEach(s => s.classList.remove('active'));
    document.querySelectorAll('.nav-link').forEach(l => l.classList.remove('active'));
    const el = document.getElementById('section-' + section);
    if (el) el.classList.add('active');
    const link = document.querySelector('[data-section="' + section + '"]');
    if (link) link.classList.add('active');
    const titulos = {
        dashboard: '<i class="fas fa-chart-line"></i> Dashboard',
        agendamentos: '<i class="fas fa-calendar-check"></i> Agendamentos',
        cuidadores: '<i class="fas fa-users"></i> Cuidadores',
        usuarios: '<i class="fas fa-user-friends"></i> Usuarios',
        relatorios: '<i class="fas fa-file-pdf"></i> Relatorios',
        configuracoes: '<i class="fas fa-cog"></i> Configuracoes'
    };
    const pageTitle = document.getElementById('pageTitle');
    if (pageTitle) pageTitle.innerHTML = titulos[section] || section;
    window._secaoAtual = section;
    if (section === 'agendamentos') renderAgendamentos();
    if (section === 'cuidadores') renderCuidadores();
    if (section === 'usuarios') renderUsuarios();
    if (section === 'relatorios') initRelatorios();
}

// Preenche os cards de metricas
function carregarKPIs() {
    document.getElementById('totalUsuarios').textContent = DEMO.usuarios.length;
    document.getElementById('totalCuidadores').textContent = DEMO.cuidadores.length;
    const ativos = DEMO.agendamentos.filter(a => a.status === 'Confirmado' || a.status === 'Pendente').length;
    document.getElementById('agendamentosAtivos').textContent = ativos;
    document.getElementById('satisfacaoMedia').textContent = '4.6 ★';
}

// Carrega o feed de atividade recente
function renderAtividade() {
    const cont = document.getElementById('atividadeRecente');
    if (!cont) return;
    const items = [
        { icon: 'fas fa-user-plus', cls: 'blue', texto: 'Novo usuario cadastrado: <strong>Ana Souza</strong>', tempo: '2 min atras' },
        { icon: 'fas fa-calendar-check', cls: 'green', texto: 'Agendamento confirmado por <strong>Bruno Meneguella</strong>', tempo: '15 min atras' },
        { icon: 'fas fa-star', cls: 'yellow', texto: '<strong>Mariana Costa</strong> avaliou com 5 estrelas', tempo: '1h atras' },
        { icon: 'fas fa-times-circle', cls: 'red', texto: 'Agendamento cancelado por <strong>Pedro Alves</strong>', tempo: '3h atras' },
        { icon: 'fas fa-user-tie', cls: 'blue', texto: 'Novo cuidador pendente de aprovacao: <strong>Yuri Galotto</strong>', tempo: '5h atras' },
    ];
    cont.innerHTML = items.map(i =>
        '<div class="activity-item"><div class="activity-icon ' + i.cls + '"><i class="' + i.icon + '"></i></div><div class="activity-text">' + i.texto + '</div><div class="activity-time">' + i.tempo + '</div></div>'
    ).join('');
}
// Agendamentos
let agendFiltrados = [...DEMO.agendamentos];
let agendPagina = 1;
const AGEND_POR_PAG = 5;

function renderAgendamentos() {
    filtrarAgendamentos();
}

function filtrarAgendamentos() {
    const status = document.getElementById('filtroStatusAgend')?.value || '';
    const data = document.getElementById('filtroDataAgend')?.value || '';
    const busca = (document.getElementById('buscaAgend')?.value || '').toLowerCase();
    agendFiltrados = DEMO.agendamentos.filter(a => {
        const okStatus = !status || a.status === status;
        const okData = !data || a.data === data;
        const okBusca = !busca || a.cliente.toLowerCase().includes(busca) || a.cuidador.toLowerCase().includes(busca) || a.servico.toLowerCase().includes(busca);
        return okStatus && okData && okBusca;
    });
    agendPagina = 1;
    renderTabelaAgend();
}

function renderTabelaAgend() {
    const tbody = document.getElementById('agendamentosBody');
    if (!tbody) return;
    const inicio = (agendPagina - 1) * AGEND_POR_PAG;
    const pagina = agendFiltrados.slice(inicio, inicio + AGEND_POR_PAG);
    if (pagina.length === 0) { tbody.innerHTML = '<tr><td colspan="8" style="text-align:center;padding:2rem;color:rgba(255,255,255,0.4)">Nenhum agendamento encontrado</td></tr>'; renderPaginacao('paginacaoAgend', agendFiltrados.length, AGEND_POR_PAG, agendPagina, p => { agendPagina = p; renderTabelaAgend(); }); return; }
    tbody.innerHTML = pagina.map(a => {
        const badgeCls = { 'Pendente': 'status-pendente', 'Confirmado': 'status-confirmado', 'Concluido': 'status-concluido', 'Cancelado': 'status-cancelado' }[a.status] || 'status-pendente';
        return '<tr><td>#' + a.id + '</td><td>' + a.cliente + '</td><td>' + a.cuidador + '</td><td>' + a.servico + '</td><td>' + new Date(a.data).toLocaleDateString("pt-BR") + '</td><td>' + a.valor + '</td><td><span class="status-badge ' + badgeCls + '">' + a.status + '</span></td><td><button class="btn-tbl" onclick="verAgendamento(' + a.id + ')"><i class="fas fa-eye"></i></button> <button class="btn-tbl btn-tbl-success" onclick="confirmarAgendamento(' + a.id + ')"><i class="fas fa-check"></i></button> <button class="btn-tbl btn-tbl-danger" onclick="cancelarAgendamento(' + a.id + ')"><i class="fas fa-times"></i></button></td></tr>';
    }).join('');
    renderPaginacao('paginacaoAgend', agendFiltrados.length, AGEND_POR_PAG, agendPagina, p => { agendPagina = p; renderTabelaAgend(); });
}

function verAgendamento(id) {
    const a = DEMO.agendamentos.find(x => x.id === id);
    if (!a) return;
    const badgeCls = { 'Pendente': 'status-pendente', 'Confirmado': 'status-confirmado', 'Concluido': 'status-concluido', 'Cancelado': 'status-cancelado' }[a.status] || 'status-pendente';
    document.getElementById('modalAgendamentoBody').innerHTML =
        '<div class="modal-detail-row"><span class="modal-detail-label">ID</span><span class="modal-detail-val">#' + a.id + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Cliente</span><span class="modal-detail-val">' + a.cliente + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Cuidador</span><span class="modal-detail-val">' + a.cuidador + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Servico</span><span class="modal-detail-val">' + a.servico + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Data</span><span class="modal-detail-val">' + new Date(a.data).toLocaleDateString("pt-BR") + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Valor</span><span class="modal-detail-val">' + a.valor + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Status</span><span class="modal-detail-val"><span class="status-badge ' + badgeCls + '">' + a.status + '</span></span></div>';
    new bootstrap.Modal(document.getElementById('modalAgendamento')).show();
}

function confirmarAgendamento(id) {
    const a = DEMO.agendamentos.find(x => x.id === id);
    if (!a || a.status === 'Cancelado') return;
    a.status = 'Confirmado';
    renderTabelaAgend();
    mostrarToast('Agendamento #' + id + ' confirmado!', 'success');
}

function cancelarAgendamento(id) {
    if (!confirm('Cancelar agendamento #' + id + '?')) return;
    const a = DEMO.agendamentos.find(x => x.id === id);
    if (a) a.status = 'Cancelado';
    renderTabelaAgend();
    mostrarToast('Agendamento #' + id + ' cancelado.', 'error');
}

function novoAgendamento() {
    mostrarToast('Funcionalidade integrada com a API em producao.', 'info');
}

// Cuidadores
let cuidFiltrados = [...DEMO.cuidadores];

function renderCuidadores() {
    filtrarCuidadores();
}

function filtrarCuidadores() {
    const status = document.getElementById('filtroStatusCuid')?.value || '';
    const estado = document.getElementById('filtroEstadoCuid')?.value || '';
    const busca = (document.getElementById('buscaCuid')?.value || '').toLowerCase();
    cuidFiltrados = DEMO.cuidadores.filter(c => {
        const okStatus = !status || c.status === status;
        const okEstado = !estado || c.estado === estado;
        const okBusca = !busca || c.nome.toLowerCase().includes(busca) || c.cidade.toLowerCase().includes(busca);
        return okStatus && okEstado && okBusca;
    });
    renderGridCuidadores();
}

function renderGridCuidadores() {
    const grid = document.getElementById('cuidadoresGrid');
    if (!grid) return;
    if (cuidFiltrados.length === 0) { grid.innerHTML = '<div style="color:rgba(255,255,255,0.4);text-align:center;padding:3rem;grid-column:1/-1">Nenhum cuidador encontrado</div>'; return; }
    grid.innerHTML = cuidFiltrados.map(c => {
        const badgeCls = { 'Ativo': 'status-ativo', 'Inativo': 'status-inativo', 'Pendente': 'status-pendente' }[c.status] || 'status-inativo';
        const iniciais = c.nome.split(' ').map(p => p[0]).slice(0, 2).join('');
        return '<div class="cuid-card">' +
            '<div class="cuid-card-header"><div class="cuid-avatar">' + iniciais + '</div><div><div class="cuid-name">' + c.nome + '</div><div class="cuid-city"><i class="fas fa-map-marker-alt"></i> ' + c.cidade + ', ' + c.estado + '</div></div><span class="status-badge ' + badgeCls + '" style="margin-left:auto">' + c.status + '</span></div>' +
            '<div class="cuid-stats"><div class="cuid-stat"><div class="cuid-stat-val">' + c.estrelas + '</div><div class="cuid-stat-lbl">Nota</div></div><div class="cuid-stat"><div class="cuid-stat-val">' + c.avaliacoes + '</div><div class="cuid-stat-lbl">Avaliacoes</div></div><div class="cuid-stat"><div class="cuid-stat-val">' + c.agendamentos + '</div><div class="cuid-stat-lbl">Agend.</div></div><div class="cuid-stat"><div class="cuid-stat-val">R$' + c.preco + '</div><div class="cuid-stat-lbl">Preco</div></div></div>' +
            '<div class="cuid-actions"><button class="btn-tbl" onclick="verCuidador(' + c.id + ')" style="flex:1;text-align:center"><i class="fas fa-eye"></i> Ver</button>' +
            (c.status === 'Pendente' ? '<button class="btn-tbl btn-tbl-success" onclick="aprovarCuidador(' + c.id + ')" style="flex:1;text-align:center"><i class="fas fa-check"></i> Aprovar</button>' : '') +
            '<button class="btn-tbl btn-tbl-danger" onclick="desativarCuidador(' + c.id + ')" style="flex:1;text-align:center"><i class="fas fa-ban"></i></button></div>' +
            '</div>';
    }).join('');
}

function verCuidador(id) {
    const c = DEMO.cuidadores.find(x => x.id === id);
    if (!c) return;
    document.getElementById('modalCuidadorBody').innerHTML =
        '<div class="modal-detail-row"><span class="modal-detail-label">Nome</span><span class="modal-detail-val">' + c.nome + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Cidade</span><span class="modal-detail-val">' + c.cidade + ', ' + c.estado + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Avaliacao</span><span class="modal-detail-val">' + c.estrelas + ' ★ (' + c.avaliacoes + ' avaliacoes)</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Agendamentos</span><span class="modal-detail-val">' + c.agendamentos + ' realizados</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Preco</span><span class="modal-detail-val">R$ ' + c.preco + '/noite</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Status</span><span class="modal-detail-val">' + c.status + '</span></div>';
    new bootstrap.Modal(document.getElementById('modalCuidador')).show();
}

function aprovarCuidador(id) {
    const c = DEMO.cuidadores.find(x => x.id === id);
    if (c) { c.status = 'Ativo'; renderGridCuidadores(); mostrarToast(c.nome + ' aprovado como cuidador!', 'success'); }
}

function desativarCuidador(id) {
    const c = DEMO.cuidadores.find(x => x.id === id);
    if (!c || !confirm('Desativar ' + c.nome + '?')) return;
    c.status = 'Inativo';
    renderGridCuidadores();
    mostrarToast(c.nome + ' foi desativado.', 'error');
}

// Usuarios
let userFiltrados = [...DEMO.usuarios];
let userPagina = 1;
const USER_POR_PAG = 6;

function renderUsuarios() {
    filtrarUsuarios();
}

function filtrarUsuarios() {
    const tipo = document.getElementById('filtroTipoUser')?.value || '';
    const status = document.getElementById('filtroStatusUser')?.value || '';
    const busca = (document.getElementById('buscaUser')?.value || '').toLowerCase();
    userFiltrados = DEMO.usuarios.filter(u => {
        const okTipo = !tipo || u.tipo === tipo;
        const okStatus = !status || u.status === status;
        const okBusca = !busca || u.nome.toLowerCase().includes(busca) || u.email.toLowerCase().includes(busca);
        return okTipo && okStatus && okBusca;
    });
    userPagina = 1;
    renderTabelaUsuarios();
}

function renderTabelaUsuarios() {
    const tbody = document.getElementById('usuariosBody');
    if (!tbody) return;
    const inicio = (userPagina - 1) * USER_POR_PAG;
    const pagina = userFiltrados.slice(inicio, inicio + USER_POR_PAG);
    if (pagina.length === 0) { tbody.innerHTML = '<tr><td colspan="7" style="text-align:center;padding:2rem;color:rgba(255,255,255,0.4)">Nenhum usuario encontrado</td></tr>'; renderPaginacao('paginacaoUser', userFiltrados.length, USER_POR_PAG, userPagina, p => { userPagina = p; renderTabelaUsuarios(); }); return; }
    tbody.innerHTML = pagina.map(u => {
        const badgeCls = { 'Ativo': 'status-ativo', 'Inativo': 'status-inativo', 'Bloqueado': 'status-bloqueado' }[u.status] || 'status-inativo';
        const tipoBadge = { 'Admin': 'status-confirmado', 'Cuidador': 'status-pendente', 'Dono': 'status-concluido' }[u.tipo] || '';
        return '<tr><td>#' + u.id + '</td><td>' + u.nome + '</td><td style="font-size:12px;color:rgba(255,255,255,0.6)">' + u.email + '</td><td><span class="status-badge ' + tipoBadge + '">' + u.tipo + '</span></td><td>' + new Date(u.cadastro).toLocaleDateString("pt-BR") + '</td><td><span class="status-badge ' + badgeCls + '">' + u.status + '</span></td><td><button class="btn-tbl" onclick="verUsuario(' + u.id + ')"><i class="fas fa-eye"></i></button> <button class="btn-tbl btn-tbl-danger" onclick="bloquearUsuario(' + u.id + ')"><i class="fas fa-ban"></i></button></td></tr>';
    }).join('');
    renderPaginacao('paginacaoUser', userFiltrados.length, USER_POR_PAG, userPagina, p => { userPagina = p; renderTabelaUsuarios(); });
}

function verUsuario(id) {
    const u = DEMO.usuarios.find(x => x.id === id);
    if (!u) return;
    document.getElementById('modalUsuarioBody').innerHTML =
        '<div class="modal-detail-row"><span class="modal-detail-label">Nome</span><span class="modal-detail-val">' + u.nome + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">E-mail</span><span class="modal-detail-val">' + u.email + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Tipo</span><span class="modal-detail-val">' + u.tipo + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Cadastro</span><span class="modal-detail-val">' + new Date(u.cadastro).toLocaleDateString("pt-BR") + '</span></div>' +
        '<div class="modal-detail-row"><span class="modal-detail-label">Status</span><span class="modal-detail-val">' + u.status + '</span></div>';
    new bootstrap.Modal(document.getElementById('modalUsuario')).show();
}

function bloquearUsuario(id) {
    const u = DEMO.usuarios.find(x => x.id === id);
    if (!u || !confirm('Bloquear/desbloquear ' + u.nome + '?')) return;
    u.status = u.status === 'Bloqueado' ? 'Ativo' : 'Bloqueado';
    renderTabelaUsuarios();
    mostrarToast(u.nome + ' foi ' + (u.status === 'Bloqueado' ? 'bloqueado' : 'desbloqueado') + '.', u.status === 'Bloqueado' ? 'error' : 'success');
}

// Renderiza botoes de paginacao para qualquer tabela
function renderPaginacao(containerId, total, porPag, atual, cb) {
    const cont = document.getElementById(containerId);
    if (!cont) return;
    const totalPags = Math.ceil(total / porPag);
    if (totalPags <= 1) { cont.innerHTML = ''; return; }
    let html = '';
    if (atual > 1) html += '<button class="btn-page" onclick="(' + cb.toString() + ')(' + (atual-1) + ')"><i class="fas fa-chevron-left"></i></button>';
    for (let i = 1; i <= totalPags; i++) {
        html += '<button class="btn-page' + (i === atual ? ' active' : '') + '" onclick="(' + cb.toString() + ')(' + i + ')">' + i + '</button>';
    }
    if (atual < totalPags) html += '<button class="btn-page" onclick="(' + cb.toString() + ')(' + (atual+1) + ')"><i class="fas fa-chevron-right"></i></button>';
    cont.innerHTML = html;
}

// Define datas padrao no formulario de relatorios
function initRelatorios() {
    const hoje = new Date().toISOString().split('T')[0];
    const mesPassado = new Date(Date.now() - 30*24*60*60*1000).toISOString().split('T')[0];
    const ini = document.getElementById('relDataInicio');
    const fim = document.getElementById('relDataFim');
    if (ini && !ini.value) ini.value = mesPassado;
    if (fim && !fim.value) fim.value = hoje;
}

// Gera e baixa o relatorio no formato selecionado
function gerarRelatorio(tipo) {
    const inicio = document.getElementById('relDataInicio')?.value || '2026-01-01';
    const fim = document.getElementById('relDataFim')?.value || new Date().toISOString().split('T')[0];
    const formato = document.getElementById('relFormato')?.value || 'csv';
    const nomes = { agendamentos: 'Agendamentos', financeiro: 'Financeiro', cuidadores: 'Cuidadores', satisfacao: 'Satisfacao', usuarios: 'Usuarios', completo: 'Completo', personalizado: 'Personalizado' };
    let conteudo = 'RELATORIO DE ' + (nomes[tipo] || tipo).toUpperCase() + '\n';
    conteudo += 'Periodo: ' + new Date(inicio).toLocaleDateString('pt-BR') + ' a ' + new Date(fim).toLocaleDateString('pt-BR') + '\n';
    conteudo += 'Gerado em: ' + new Date().toLocaleString('pt-BR') + '\n';
    conteudo += '========================================\n\n';
    if (tipo === 'agendamentos' || tipo === 'completo' || tipo === 'personalizado') {
        conteudo += 'AGENDAMENTOS\n';
        conteudo += 'ID,Cliente,Cuidador,Servico,Data,Valor,Status\n';
        DEMO.agendamentos.forEach(a => { conteudo += a.id + ',' + a.cliente + ',' + a.cuidador + ',' + a.servico + ',' + a.data + ',' + a.valor + ',' + a.status + '\n'; });
        conteudo += '\n';
    }
    if (tipo === 'usuarios' || tipo === 'completo') {
        conteudo += 'USUARIOS\n';
        conteudo += 'ID,Nome,Email,Tipo,Cadastro,Status\n';
        DEMO.usuarios.forEach(u => { conteudo += u.id + ',' + u.nome + ',' + u.email + ',' + u.tipo + ',' + u.cadastro + ',' + u.status + '\n'; });
        conteudo += '\n';
    }
    if (tipo === 'cuidadores' || tipo === 'completo') {
        conteudo += 'CUIDADORES\n';
        conteudo += 'ID,Nome,Cidade,Estado,Nota,Avaliacoes,Agendamentos,Preco,Status\n';
        DEMO.cuidadores.forEach(c => { conteudo += c.id + ',' + c.nome + ',' + c.cidade + ',' + c.estado + ',' + c.estrelas + ',' + c.avaliacoes + ',' + c.agendamentos + ',R$' + c.preco + ',' + c.status + '\n'; });
    }
    if (tipo === 'financeiro' || tipo === 'satisfacao') {
        conteudo += tipo === 'financeiro' ? 'FINANCEIRO\nTotal agendamentos: ' + DEMO.agendamentos.length + '\nConcluidos: ' + DEMO.agendamentos.filter(a => a.status === 'Concluido').length + '\n' : 'SATISFACAO\nMedia geral: 4.6 estrelas\nTotal avaliacoes: ' + DEMO.cuidadores.reduce((s,c) => s + c.avaliacoes, 0) + '\n';
    }
    const blob = new Blob([conteudo], { type: 'text/' + formato + ';charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'relatorio-' + tipo + '-' + new Date().toISOString().split('T')[0] + '.' + formato;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
    mostrarToast('Relatorio "' + (nomes[tipo] || tipo) + '" gerado com sucesso!', 'success');
}

// Configuracoes do sistema
function salvarConfiguracoes() { mostrarToast('Configuracoes salvas com sucesso!', 'success'); }
function salvarNotificacoes() { mostrarToast('Preferencias de notificacao salvas!', 'success'); }
function salvarSeguranca() { mostrarToast('Configuracoes de seguranca atualizadas!', 'success'); }
function limparCache() { mostrarToast('Cache do sistema limpo!', 'success'); }
function backupDados() {
    const conteudo = 'BACKUP PETCONEXAO - ' + new Date().toLocaleString('pt-BR') + '\n\n' + 'Usuarios: ' + JSON.stringify(DEMO.usuarios, null, 2) + '\n\nCuidadores: ' + JSON.stringify(DEMO.cuidadores, null, 2) + '\n\nAgendamentos: ' + JSON.stringify(DEMO.agendamentos, null, 2);
    const blob = new Blob([conteudo], { type: 'text/plain;charset=utf-8' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = 'backup-petconexao-' + new Date().toISOString().split('T')[0] + '.txt';
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
    mostrarToast('Backup gerado com sucesso!', 'success');
}
function resetarEstatisticas() { if (!confirm('Resetar estatisticas demo?')) return; mostrarToast('Estatisticas resetadas!', 'info'); }

// Atalho: vai para relatorios e baixa o relatorio completo
function exportarRelatorio() {
    navegarPara('relatorios');
    setTimeout(() => gerarRelatorio('completo'), 300);
}

// Limpa sessao e volta para o login
function logout() {
    if (confirm('Deseja realmente sair?')) {
        localStorage.removeItem('token');
        localStorage.removeItem('usuarioLogado');
        sessionStorage.removeItem('petconexao_token');
        window.location.href = 'index.html';
    }
}

function resetarBloqueioAdmin() {
    localStorage.removeItem('tentativasLogin');
    mostrarToast('Bloqueio removido! A conta admin foi desbloqueada.', 'success');
}

// Notificacao temporaria no canto inferior direito
function mostrarToast(msg, tipo) {
    let toast = document.getElementById('dashToast');
    if (!toast) {
        toast = document.createElement('div');
        toast.id = 'dashToast';
        toast.style.cssText = 'position:fixed;bottom:30px;right:30px;padding:14px 22px;border-radius:12px;color:white;font-size:14px;font-weight:600;z-index:9999;opacity:0;transition:all 0.3s;max-width:320px;box-shadow:0 8px 24px rgba(0,0,0,0.3);';
        document.body.appendChild(toast);
    }
    const cores = { success: 'linear-gradient(135deg,#10b981,#059669)', error: 'linear-gradient(135deg,#ef4444,#dc2626)', info: 'linear-gradient(135deg,#4158D0,#C850C0)', warning: 'linear-gradient(135deg,#f59e0b,#d97706)' };
    const icons = { success: 'fas fa-check-circle', error: 'fas fa-times-circle', info: 'fas fa-info-circle', warning: 'fas fa-exclamation-circle' };
    toast.style.background = cores[tipo] || cores.info;
    toast.innerHTML = '<i class="' + (icons[tipo] || icons.info) + '" style="margin-right:8px"></i>' + msg;
    toast.style.opacity = '1';
    toast.style.transform = 'translateY(0)';
    clearTimeout(toast._timer);
    toast._timer = setTimeout(() => { toast.style.opacity = '0'; toast.style.transform = 'translateY(10px)'; }, 3000);
}

// Cria os 4 graficos Chart.js do dashboard
function iniciarGraficos() {
    const meses = ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun'];
    const cfg = { responsive: true, plugins: { legend: { labels: { color: 'rgba(255,255,255,0.8)', font: { size: 12 } } } }, scales: { x: { ticks: { color: 'rgba(255,255,255,0.6)' }, grid: { color: 'rgba(255,255,255,0.05)' } }, y: { ticks: { color: 'rgba(255,255,255,0.6)' }, grid: { color: 'rgba(255,255,255,0.05)' } } } };

    const c1 = document.getElementById('agendamentosChart');
    if (c1) new Chart(c1, { type: 'bar', data: { labels: meses, datasets: [{ label: 'Agendamentos', data: [12, 19, 24, 31, 28, 35], backgroundColor: 'rgba(65,88,208,0.7)', borderColor: '#4158D0', borderWidth: 2, borderRadius: 6 }] }, options: cfg });

    const c2 = document.getElementById('cuidadoresChart');
    if (c2) new Chart(c2, { type: 'bar', data: { labels: DEMO.cuidadores.map(c => c.nome.split(' ')[0]), datasets: [{ label: 'Agendamentos', data: DEMO.cuidadores.map(c => c.agendamentos), backgroundColor: 'rgba(200,80,192,0.7)', borderColor: '#C850C0', borderWidth: 2, borderRadius: 6 }] }, options: { ...cfg, indexAxis: 'y' } });

    const c3 = document.getElementById('satisfacaoChart');
    if (c3) new Chart(c3, { type: 'doughnut', data: { labels: ['5 estrelas', '4 estrelas', '3 estrelas', '2 estrelas'], datasets: [{ data: [45, 30, 15, 10], backgroundColor: ['#10b981','#4158D0','#f59e0b','#ef4444'], borderWidth: 0 }] }, options: { responsive: true, plugins: { legend: { labels: { color: 'rgba(255,255,255,0.8)' } } } } });

    const c4 = document.getElementById('tendenciaChart');
    if (c4) new Chart(c4, { type: 'line', data: { labels: meses, datasets: [{ label: 'Usuarios', data: [20, 35, 48, 62, 78, 95], borderColor: '#4158D0', backgroundColor: 'rgba(65,88,208,0.15)', fill: true, tension: 0.4 }, { label: 'Cuidadores', data: [5, 8, 12, 15, 20, 26], borderColor: '#C850C0', backgroundColor: 'rgba(200,80,192,0.1)', fill: true, tension: 0.4 }] }, options: cfg });
}

document.addEventListener('DOMContentLoaded', () => {
    // Navegacao por clique
    document.querySelectorAll('.nav-link[data-section]').forEach(link => {
        link.addEventListener('click', e => {
            e.preventDefault();
            navegarPara(link.dataset.section);
        });
    });

    // Sidebar toggle mobile
    const toggle = document.getElementById('sidebarToggle');
    if (toggle) {
        toggle.addEventListener('click', () => {
            document.getElementById('sidebar')?.classList.toggle('sidebar-open');
        });
    }

    // Carrega dados iniciais
    carregarKPIs();
    renderAtividade();
    iniciarGraficos();

    // Timers de refresh
    let t = 0;
    setInterval(() => {
        t++;
        ['timer1','timer2','timer3','timer4'].forEach(id => {
            const el = document.getElementById(id);
            if (el) el.textContent = t;
        });
    }, 1000);

    // Exibe nome do usuario logado
    try {
        const u = JSON.parse(localStorage.getItem('usuarioLogado'));
        if (u && u.nome) { const el = document.getElementById('userNameDisplay'); if (el) el.textContent = u.nome; }
    } catch(e) {}
});
