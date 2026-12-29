// Lista de solicitações HUB: filtros, contadores e ações conforme o status.
(function () {
    'use strict';

    const $ = s => document.querySelector(s);
    const $$ = s => Array.from(document.querySelectorAll(s));
    const token = () => ($('input[name="__RequestVerificationToken"]') || {}).value || '';
    const params = new URLSearchParams(location.search);
    const estado = {
        pagina: +(params.get('pagina') || 1),
        tamanho: +(params.get('tamanho') || 10),
        status: params.get('status') || '',
        atendimento: params.get('atendimento') || '',
        analista: params.get('analista') || '',
        etapa: params.get('etapa') || '',
        tipo: params.get('tipo') || '',
        statusCriacao: params.get('statusCriacao') || '',
        termo: params.get('termo') || ''
    };
    let excluirId = null;

    // Moeda salva como "PHP - Philippine Peso": na lista vai só o código
    const codigoMoeda = cur => (/^[A-Z]{3}\b/.exec(cur || '') || [cur])[0];
    const moeda = (v, cur) => v === null || v === undefined ? '—'
        : `${cur ? codigoMoeda(cur) + ' ' : ''}${Number(v).toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    const data = v => window.hubDatas.dataHora(v) || '—';
    const esc = v => v === null || v === undefined || v === '' ? '—' : String(v).replace(/</g, '&lt;');
    const STATUS = { 1: 'Rascunho', 2: 'Submetida', 3: 'Em validação', 4: 'Criada na integração', 5: 'Concluída', 6: 'Cancelada', 7: 'Rejeitada' };
    // Devolvida ao Engagement Team pela Central: cor própria, na submetida e no rascunho (o rascunho continua identificado)
    const PENDENTE_ET = 'Pendente Engagement Team';
    const seloPendente = `<span class="badge-st st-pend" title="Devolvida ao Engagement Team: o Executivo altera e registra nos Comentários"><i class="bi bi-arrow-return-left" aria-hidden="true"></i> ${PENDENTE_ET}</span>`;
    const seloStatus = (x, sub) => x.statusAtendimento === PENDENTE_ET
        ? (sub ? seloPendente : `<span class="selos-st"><span class="badge-st st-rasc">${esc(STATUS[x.statusSolicitacao] || 'Rascunho')}</span>${seloPendente}</span>`)
        : `<span class="badge-st ${sub ? 'st-sub' : 'st-rasc'}">${esc(sub ? (x.statusAtendimento || 'Submetida') : (STATUS[x.statusSolicitacao] || 'Rascunho'))}</span>`;
    const attr = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');
    // Texto longo em uma linha só: o completo fica no title
    const limitado = (v, classe) => `<span class="lim ${classe}" title="${attr(v)}">${esc(v)}</span>`;

    // Faixa com um selo por etapa (statusEtapas calculado pela API): texto curto, ícone e cor; detalhe no title e no leitor de tela
    const SIGLA = { 0: 'Dados', 1: 'KYC', 2: 'Ind.', 3: 'Risc.', 4: 'Orç.' };
    const SELO = {
        'Concluída': ['etp-concluida', 'bi-check-circle-fill'], 'Em andamento': ['etp-andamento', 'bi-hourglass-split'],
        'Não iniciado': ['etp-nao-iniciada', 'bi-circle'], 'Não aplicável': ['etp-na', 'bi-dash-circle']
    };
    // Status da criação: mesma paleta dos faróis
    const SELO_CRIACAO = { 'Inicial': 'etp-nao-iniciada', 'Hub': 'etp-andamento', 'Gerente': 'etp-andamento', 'Emissão': 'etp-andamento', 'Finalizado': 'etp-concluida', 'Não aplicável': 'etp-na' };
    const seloCriacao = v => v ? `<span class="etp ${SELO_CRIACAO[v] || 'etp-nao-iniciada'}" title="${attr(v)}">${esc(v)}</span>` : '—';
    function faixaEtapas(lista) {
        if (!Array.isArray(lista) || !lista.length) return '';
        return `<div class="faixa-etapas" role="list" aria-label="Status das etapas">` + lista.map(s => {
            const [cls, ico] = SELO[s.situacao] || ['etp-nao-iniciada', 'bi-circle'];
            const texto = `${s.etapa}: ${s.situacao}${s.detalhe ? '. ' + s.detalhe : ''}${s.atual ? ' (etapa atual)' : ''}`;
            return `<span class="etp ${cls}${s.atual ? ' etp-atual' : ''}" role="listitem" tabindex="0" title="${attr(texto)}" aria-label="${attr(texto)}">`
                + `<i class="bi ${ico}" aria-hidden="true"></i><span aria-hidden="true">${SIGLA[s.codigo] ?? attr(s.etapa)}</span></span>`;
        }).join('') + `</div>`;
    }

    // Cada nova busca cancela a anterior: só a última resposta conta
    const emAndamento = {};
    function novoSinal(chave) {
        if (emAndamento[chave]) emAndamento[chave].abort();
        emAndamento[chave] = new AbortController();
        return emAndamento[chave].signal;
    }

    async function getJson(url, signal) {
        let r;
        try { r = await fetch(url, { headers: { 'Accept': 'application/json' }, signal }); }
        catch (e) { return e && e.name === 'AbortError' ? { cancelada: true } : { ok: false, status: 0, d: null }; }
        let d = null;
        try { d = await r.json(); } catch { }
        if (r.redirected) return { ok: false, status: 401, d: null };
        return { ok: r.ok, status: r.status, d };
    }

    function query(extra) {
        const q = new URLSearchParams();
        Object.entries(Object.assign({}, extra)).forEach(([k, v]) => { if (v !== '' && v !== null && v !== undefined) q.set(k, v); });
        return q.toString();
    }

    async function carregar() {
        history.replaceState(null, '', '?' + query({ pagina: estado.pagina, tamanho: estado.tamanho, status: estado.status, atendimento: estado.atendimento, analista: estado.analista, etapa: estado.etapa, tipo: estado.tipo, statusCriacao: estado.statusCriacao, termo: estado.termo }));
        $$('.cont').forEach(c => c.classList.toggle('ativo', c.dataset.filtro === estado.status));
        // Exportar leva o filtro atual inteiro, sem paginação
        $('#btn-exportar').href = '/FormularioSolicitacao/Exportar?' + query({ status: estado.status, atendimento: estado.atendimento, analista: estado.analista, etapa: estado.etapa, tipo: estado.tipo, statusCriacao: estado.statusCriacao, termo: estado.termo });

        const r = await getJson('/FormularioSolicitacao/Listar?' + query({
            pageNumber: estado.pagina, pageSize: estado.tamanho, status: estado.status, atendimento: estado.atendimento, analista: estado.analista, etapa: estado.etapa, tipo: estado.tipo, statusCriacao: estado.statusCriacao, termo: estado.termo
        }), novoSinal('listar'));
        if (r.cancelada) return;
        if (!r.ok) avisar('error', r.status === 401 || r.status === 403 ? 'Sessão expirada ou sem permissão. Entre novamente no portal.'
            : 'Não foi possível carregar a lista. Atualize a página (F5).');
        const env = r.d || {};
        const itens = Array.isArray(env.data) ? env.data : (env.data && env.data.data) || [];
        const total = env.totalCount ?? (env.data && env.data.totalCount) ?? itens.length;
        const paginas = env.totalPages ?? (env.data && env.data.totalPages) ?? 1;

        const tb = $('#tb-lista tbody');
        tb.innerHTML = itens.map(x => {
            const sub = x.statusSolicitacao === 2;
            const podeEditar = x.podeEditar ?? !sub;
            const podeEditarAbas = x.podeEditarAbas === true;
            return `<tr data-id="${x.id}">
                <td data-rotulo="Nº">#${x.id}</td><td data-rotulo="Número da Oportunidade">${limitado(x.jupiterOpportunityId, 'lim-id')}</td><td data-rotulo="Tipo de solicitação">${limitado(x.tipoRequisicao, 'lim-tipo')}</td><td data-rotulo="Status da criação da oportunidade">${seloCriacao(x.statusCriacaoOportunidade)}</td><td data-rotulo="Responsável Hub">${limitado(x.analistaAtendimentoNome || x.analistaAtendimentoEmail, 'lim-lider')}</td><td class="fw-semibold" data-rotulo="Título">${limitado(x.tituloOportunidade, 'lim-titulo')}</td><td data-rotulo="Cliente">${limitado(x.cliente, 'lim-cliente')}</td>
                <td data-rotulo="Opportunity Leader">${limitado(x.opportunityLeaderNome, 'lim-lider')}</td><td class="text-end text-nowrap" data-rotulo="Valor total" title="${attr(x.contractingCurrency)}">${moeda(x.expectedAmountBRL, x.contractingCurrency)}</td>
                <td data-rotulo="Status da solicitação">${seloStatus(x, sub)}</td>
                <td data-rotulo="Etapa atual">${limitado(x.etapaAtual, 'lim-etapa')}${faixaEtapas(x.statusEtapas)}</td>
                <td class="text-nowrap" data-rotulo="Atualizado em">${data(x.modifiedDate || x.createdDate)}</td>
                <td class="text-end acoes text-nowrap">
                    <a class="btn btn-sm btn-link" title="Detalhes" href="/FormularioSolicitacao/Detalhes/${x.id}"><i class="bi bi-eye"></i></a>
                    ${podeEditar || podeEditarAbas ? `<a class="btn btn-sm btn-link" title="Editar" href="/FormularioSolicitacao/Editar/${x.id}"><i class="bi bi-pencil"></i></a>` : ''}
                    ${podeEditar ? `<button type="button" class="btn btn-sm btn-link text-danger" title="Excluir" data-excluir="${x.id}"><i class="bi bi-trash"></i></button>` : ''}
                </td></tr>`;
        }).join('');

        $('#lista-vazia').classList.toggle('d-none', itens.length > 0);
        const ini = itens.length ? (estado.pagina - 1) * estado.tamanho + 1 : 0;
        $('#pag-info').textContent = itens.length ? `Mostrando ${ini}-${ini + itens.length - 1} de ${total}` : 'Nenhum resultado';
        $('#pag').innerHTML =
            `<li class="page-item ${estado.pagina <= 1 ? 'disabled' : ''}"><a class="page-link" href="#" data-pag="${estado.pagina - 1}">‹</a></li>` +
            Array.from({ length: Math.max(1, paginas) }, (_, i) => i + 1).filter(p => Math.abs(p - estado.pagina) <= 2)
                .map(p => `<li class="page-item ${p === estado.pagina ? 'active' : ''}"><a class="page-link" href="#" data-pag="${p}">${p}</a></li>`).join('') +
            `<li class="page-item ${estado.pagina >= paginas ? 'disabled' : ''}"><a class="page-link" href="#" data-pag="${estado.pagina + 1}">›</a></li>`;

        carregarResumo(total);
    }

    async function carregarResumo(totalPagina) {
        const r = await getJson('/FormularioSolicitacao/Resumo?' + query({ termo: estado.termo }), novoSinal('resumo'));
        if (r.cancelada) return;
        const d = r.ok && r.d ? (r.d.data || r.d) : null;
        $('#c-total').textContent = d ? d.total : (estado.status ? '–' : totalPagina);
        $('#c-rasc').textContent = d ? d.rascunhos : '–';
        $('#c-sub').textContent = d ? d.submetidas : '–';
    }

    // Filtro de analista: opções fixas e os analistas das solicitações que o usuário vê
    async function carregarAnalistas() {
        const r = await getJson('/FormularioSolicitacao/Analistas');
        const sel = $('#f-analista');
        ((r.ok && r.d && r.d.data) || []).forEach(a => sel.add(new Option(a.nome || a.email, a.email)));
        sel.value = estado.analista;
    }

    function iniciar() {
        $('#f-busca').value = estado.termo;
        $('#f-status').value = estado.atendimento ? 'a:' + estado.atendimento : estado.status;
        $('#f-etapa').value = estado.etapa;
        $('#f-tipo').value = estado.tipo;
        carregarAnalistas();
        $('#f-status-criacao').value = estado.statusCriacao;
        $('#f-tamanho').value = String(estado.tamanho);

        let espera;
        $('#f-busca').addEventListener('input', e => {
            clearTimeout(espera);
            espera = setTimeout(() => { estado.termo = e.target.value.trim(); estado.pagina = 1; carregar(); }, 400);
        });
        // "a:<status>" filtra pelo atendimento do HUB; 1 e 2 pela situação do registro
        $('#f-status').addEventListener('change', e => {
            const v = e.target.value;
            estado.atendimento = v.startsWith('a:') ? v.slice(2) : '';
            estado.status = v.startsWith('a:') ? '' : v;
            estado.pagina = 1; carregar();
        });
        $('#f-etapa').addEventListener('change', e => { estado.etapa = e.target.value; estado.pagina = 1; carregar(); });
        $('#f-analista').addEventListener('change', e => { estado.analista = e.target.value; estado.pagina = 1; carregar(); });
        $('#f-tipo').addEventListener('change', e => { estado.tipo = e.target.value; estado.pagina = 1; carregar(); });
        $('#f-status-criacao').addEventListener('change', e => { estado.statusCriacao = e.target.value; estado.pagina = 1; carregar(); });
        $('#f-tamanho').addEventListener('change', e => { estado.tamanho = +e.target.value; estado.pagina = 1; carregar(); });
        $('#f-limpar').addEventListener('click', () => {
            Object.assign(estado, { pagina: 1, status: '', atendimento: '', analista: '', etapa: '', tipo: '', statusCriacao: '', termo: '' });
            $('#f-busca').value = ''; $('#f-status').value = ''; $('#f-analista').value = ''; $('#f-etapa').value = ''; $('#f-tipo').value = ''; $('#f-status-criacao').value = '';
            carregar();
        });
        $$('.cont').forEach(c => c.addEventListener('click', () => { estado.status = c.dataset.filtro; estado.atendimento = ''; $('#f-status').value = estado.status; estado.pagina = 1; carregar(); }));
        $('#pag').addEventListener('click', e => {
            const a = e.target.closest('[data-pag]');
            if (!a) return;
            e.preventDefault();
            if (a.parentElement.classList.contains('disabled')) return;
            estado.pagina = +a.dataset.pag;
            carregar();
        });

        $('#tb-lista tbody').addEventListener('click', e => {
            const ex = e.target.closest('[data-excluir]');
            if (ex) {
                excluirId = ex.dataset.excluir;
                $('#excluir-nome').textContent = '#' + excluirId;
                bootstrap.Modal.getOrCreateInstance('#modal-excluir').show();
                return;
            }
            if (e.target.closest('a,button')) return;
            const tr = e.target.closest('tr[data-id]');
            if (tr) location.href = `/FormularioSolicitacao/Detalhes/${tr.dataset.id}`;
        });

        $('#btn-confirma-excluir').addEventListener('click', async () => {
            const r = await fetch(`/FormularioSolicitacao/Excluir/${excluirId}`, { method: 'POST', headers: { 'RequestVerificationToken': token() } });
            bootstrap.Modal.getOrCreateInstance('#modal-excluir').hide();
            if (r.ok && !r.redirected) { avisar('success', 'Solicitação excluída.'); carregar(); return; }
            avisar('error', r.redirected ? 'Sessão expirada ou sem permissão. Entre novamente no portal.' : r.status === 409 ? 'Só rascunhos podem ser excluídos.' : r.status === 404 ? 'Solicitação não encontrada.' : 'Não foi possível excluir.');
        });

        if (params.get('msg') === 'excluida') avisar('success', 'Solicitação excluída.');
        carregar();
    }

    function avisar(tipo, texto) {
        if (window.Swal) Swal.fire({ icon: tipo, text: texto, timer: 2500, showConfirmButton: false });
        else alert(texto);
    }

    document.addEventListener('DOMContentLoaded', iniciar);
})();
