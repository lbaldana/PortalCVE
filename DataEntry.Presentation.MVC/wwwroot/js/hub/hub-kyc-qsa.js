// KYC-BCK: GUP do cadastro do cliente (somente leitura, com lápis da Central para a edição do cliente no portal), Pesquisa QSA (só o HUB inclui
// e remove), consulta do CNPJ/NIF dos clientes adicionais e Analista responsável exibido só pelo nome.
// Usa os eventos do hub-form.js: hub:form-carregado e hub:form-coletando.
(function () {
    'use strict';

    const URL_CONSULTA = '/FormularioSolicitacaoCliente/Consultar';
    const URL_EDITAR_CLIENTE = '/Client/Edit';
    const URL_CADASTRAR_CLIENTE = '/Client/Create';
    const MAX = 50;
    const cfg = window.hubForm || {};
    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.from((r || document).querySelectorAll(s));
    const esc = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');
    const digitos = v => String(v || '').replace(/\D/g, '');
    const ehHub = () => cfg.podeEditarStatusBck === true && cfg.modo !== 'detalhes';
    const alterado = () => { if (window.hubFormUtil && window.hubFormUtil.marcarAlterado) window.hubFormUtil.marcarAlterado(); };

    let clienteId = null;
    let lendoGup = false;

    async function consultar(tipoDocumento, documento) {
        try {
            const r = await fetch(`${URL_CONSULTA}?tipoDocumento=${encodeURIComponent(tipoDocumento || '')}&documento=${encodeURIComponent(documento || '')}`, { headers: { 'Accept': 'application/json' } });
            return r.ok && !r.redirected ? await r.json() : null;
        } catch { return null; }
    }

    // ---------- GUP ----------
    // Lápis só para a Central de Cadastro e o Administrador (24/11): o Executivo informa a "GUP correta (se divergente)"
    function lapisGup() {
        const gup = $('[data-campo="gup"]');
        if (!gup) return;
        let a = $('#gup-lapis');
        if (cfg.podeEditarStatusBck !== true) { if (a) a.remove(); return; }
        if (!a) {
            gup.parentElement.classList.add('gup-caixa');
            gup.insertAdjacentHTML('afterend', '<a id="gup-lapis" class="gup-lapis" target="_blank" rel="noopener"><i class="bi bi-pencil"></i></a>');
            a = $('#gup-lapis');
        }
        const rotulo = 'Atualizar/Incluir GUP';
        a.title = clienteId ? rotulo : `${rotulo}: consulte o cliente pelo documento em Dados Gerais`;
        a.setAttribute('aria-label', rotulo);
        a.classList.toggle('disabled', !clienteId);
        if (clienteId) a.href = `${URL_EDITAR_CLIENTE}?clientId=${encodeURIComponent(clienteId)}`; else a.removeAttribute('href');
    }

    // Relê o GUP do cadastro (a API grava o mesmo valor ao salvar)
    async function atualizarGup() {
        const tipo = ($('[data-campo="tipoDocumento"]') || {}).value, doc = ($('[data-campo="documento"]') || {}).value;
        if (lendoGup || !tipo || !doc) { lapisGup(); return; }
        lendoGup = true;
        try {
            const r = await consultar(tipo, /^nif/i.test(tipo) ? doc.trim() : digitos(doc));
            if (!r || !r.encontrado || !r.clientes || !r.clientes.length) return;
            const c = r.clientes.find(x => x.id === clienteId) || (r.clientes.length === 1 ? r.clientes[0] : null);
            if (!c) return;
            clienteId = c.id;
            const gup = $('[data-campo="gup"]');
            if (gup && gup.value !== (c.gup || '')) gup.value = c.gup || '';
        } finally { lendoGup = false; lapisGup(); }
    }

    // ---------- Validação da GUP correta ----------
    // Habilita para Central de Cadastro e Administrador com o campo preenchido. A marcação é gravada ao salvar a solicitação
    // e, na tela, vem do último registro do histórico. Em teste: dá para desmarcar (sem efeito na API).
    let ultimoGup = null;   // registro mais recente do histórico
    function validacaoGup() {
        const campo = $('[data-campo="gupInformada"]');
        if (!campo) return;
        let chk = $('#gup-validado');
        if (!chk) {
            const linha = document.createElement('div');
            linha.className = 'd-flex flex-wrap align-items-center gap-3';
            campo.before(linha);
            campo.classList.add('flex-grow-1', 'w-auto');
            linha.append(campo);
            linha.insertAdjacentHTML('beforeend', '<div class="form-check flex-shrink-0 mb-0"><input type="checkbox" class="form-check-input" id="gup-validado" disabled><label class="form-check-label" for="gup-validado">Validado</label></div>');
            linha.insertAdjacentHTML('beforeend', '<a href="#" id="gup-historico" class="small flex-shrink-0"><i class="bi bi-journal-text" aria-hidden="true"></i> Histórico de alterações do GUP</a>');
            $('#gup-historico').addEventListener('click', e => { e.preventDefault(); abrirHistoricoGup(); });
            linha.insertAdjacentHTML('afterend', '<div id="gup-ultima" class="small text-muted mt-1" hidden><i class="bi bi-check-circle" aria-hidden="true"></i> <span></span></div>');
            chk = $('#gup-validado');
            // O checkbox não vai no salvar: não marca a tela como alterada
            chk.addEventListener('input', e => e.stopPropagation());
            chk.addEventListener('change', e => {
                e.stopPropagation();
            });
        }
        if (!campo.value.trim()) chk.checked = false; // campo vazio não valida nada
        chk.disabled = !ehHub() || campo.disabled || !campo.value.trim();
    }
    // Marcado só quando o último registro está validado e é o GUP que está no campo
    function marcarPeloHistorico() {
        const chk = $('#gup-validado'), campo = $('[data-campo="gupInformada"]');
        if (!chk || !campo) return;
        const texto = campo.value.trim();
        chk.checked = !!texto && !!ultimoGup && !!ultimoGup.usuarioValidacaoGup && ultimoGup.gupNovo === texto;
        validacaoGup();
    }
    ['input', 'change'].forEach(tipo => document.addEventListener(tipo, e => {
        if (e.target.matches && e.target.matches('[data-campo="gupInformada"]')) marcarPeloHistorico();
    }));

    // ---------- Histórico de alterações do GUP ----------
    // Status do cadastro (ClientStatusEnum) com o rótulo e a cor de cada um
    const STATUS_CADASTRO = {
        1: ['Draft', 'selo-na'], 2: ['PendingCentralCadastro', 'selo-pendente'], 3: ['EmAnalise', 'st-sub'],
        4: ['ValidadoCentralCadastro', 'st-rasc'], 5: ['Cadastrado', 'st-pend'], 6: ['AnaliseDeRisco', 'st-risco'],
        7: ['Finalizado', 'st-fim'], 8: ['Descartado', 'selo-na']
    };
    const COLUNAS_HISTORICO = ['GUP Anterior', 'Novo GUP', 'Usuário Responsável pela Alteração', 'Data/Hora Alteração',
        'Status do Cadastro', 'Usuário Responsável por Validar o GUP'];

    const URL_GUP = '/FormularioSolicitacaoGup';
    const POR_PAGINA = 10;
    const idSolicitacao = () => location.pathname.match(/\/(?:Editar|Detalhes)\/(\d+)/i)?.[1] || cfg.id || null;

    // Devolve o corpo da resposta, ou null quando a chamada falha
    async function chamarGup(metodo, url, corpo) {
        const token = ($('input[name="__RequestVerificationToken"]') || {}).value || '';
        try {
            const r = await fetch(url, {
                method: metodo,
                headers: { 'Accept': 'application/json', 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: corpo === undefined ? undefined : JSON.stringify(corpo)
            });
            return r.ok && !r.redirected ? await r.json() : null;
        } catch { return null; }
    }

    const listarGup = (id, pagina, tamanho) =>
        chamarGup('GET', `${URL_GUP}/Listar?opportunityId=${encodeURIComponent(id)}&pageNumber=${pagina}&pageSize=${tamanho}`);

    // Último registro: alimenta a "Última alteração" e o checkbox
    async function atualizarUltimoGup(id) {
        const r = id ? await listarGup(id, 1, 1) : null;
        if (id && !r) return;
        ultimoGup = (r && r.data && r.data[0]) || null;
        mostrarUltimaAlteracaoGup(ultimoGup);
        marcarPeloHistorico();
    }

    async function avisarGup(texto) {
        if (window.Swal) await Swal.fire({ icon: 'warning', text: texto, confirmButtonText: 'OK' });
        else alert(texto);
    }

    // Chamado pelo hub-form.js depois que a solicitação é salva ou submetida, com a resposta da API
    async function aoSalvarGup(solicitacao) {
        if (cfg.podeEditarStatusBck !== true || !solicitacao) return;
        const id = solicitacao.id || idSolicitacao();
        const gup = String(solicitacao.gupInformada || '').trim();
        if (!id || !gup) return;
        const marcado = !!($('#gup-validado') || {}).checked;
        if (!await chamarGup('POST', `${URL_GUP}/Incluir`, { oportunidadeId: Number(id), gupNovo: gup }))
            return avisarGup('A solicitação foi salva, mas o histórico do GUP não foi gravado. Salve novamente.');
        if (marcado) {
            const r = await listarGup(id, 1, 1);
            const u = r && r.data && r.data[0];
            const falhou = !r || (u && u.gupNovo === gup && !u.usuarioValidacaoGup
                && !await chamarGup('POST', `${URL_GUP}/Validar?id=${u.id}`));
            if (falhou) await avisarGup('A solicitação foi salva, mas a validação do GUP não foi gravada. Marque e salve novamente.');
        }
        await atualizarUltimoGup(id);
    }
    window.hubGup = { aoSalvar: aoSalvarGup };

    // A API grava em UTC; sem fuso no texto, o navegador leria como hora local
    function dataLocal(valor) {
        if (!valor) return '—';
        const d = new Date(/(Z|[+-]\d\d:\d\d)$/.test(valor) ? valor : valor + 'Z');
        return isNaN(d) ? '—' : d.toLocaleString('pt-BR', { dateStyle: 'short', timeStyle: 'short' });
    }

    // "Última alteração" abaixo do campo, pelo registro mais recente; sem registro, a linha fica oculta
    function mostrarUltimaAlteracaoGup(ultimo) {
        const caixa = $('#gup-ultima');
        if (!caixa) return;
        caixa.hidden = !ultimo;
        if (!ultimo) return;
        const validador = ultimo.usuarioValidacaoGup ? `, validado por: ${ultimo.usuarioValidacaoGup}` : '';
        caixa.querySelector('span').textContent =
            `Última alteração: ${dataLocal(ultimo.dataHoraAlteracao).replace(',', '')} por ${ultimo.usuarioAlteracaoGup || '—'}${validador}`;
    }

    function modalHistoricoGup() {
        let modal = $('#modal-historico-gup');
        if (modal) return modal;
        document.body.insertAdjacentHTML('beforeend',
            '<div class="modal fade" id="modal-historico-gup" tabindex="-1" aria-labelledby="titulo-historico-gup" aria-hidden="true">' +
            '<div class="modal-dialog modal-xl modal-dialog-centered modal-dialog-scrollable"><div class="modal-content">' +
            '<div class="modal-header"><h5 class="modal-title" id="titulo-historico-gup"></h5>' +
            '<button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Fechar"></button></div>' +
            '<div class="modal-body"></div>' +
            '<div class="modal-footer"><button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Fechar</button></div>' +
            '</div></div></div>');
        return $('#modal-historico-gup');
    }

    // Os textos entram por textContent: vêm de digitação de usuário
    function desenharHistoricoGup(resposta) {
        const corpo = modalHistoricoGup().querySelector('.modal-body');
        corpo.textContent = '';
        const registros = (resposta && resposta.data) || [];
        if (!registros.length) {
            const vazio = document.createElement('p');
            vazio.className = 'text-muted text-center my-4';
            vazio.textContent = resposta ? 'Nenhuma alteração de GUP registrada para esta solicitação.' : 'Não foi possível carregar o histórico. Tente novamente.';
            corpo.append(vazio);
            return;
        }
        corpo.insertAdjacentHTML('beforeend', '<div class="table-responsive"><table class="table table-sm align-middle"><thead><tr></tr></thead><tbody></tbody></table></div>');
        const celula = (linha, tag, texto) => {
            const el = document.createElement(tag);
            el.textContent = texto || '—';
            linha.append(el);
            return el;
        };
        COLUNAS_HISTORICO.forEach(t => celula(corpo.querySelector('thead tr'), 'th', t));
        registros.forEach(r => {
                const linha = document.createElement('tr');
                celula(linha, 'td', r.gupAnterior);
                celula(linha, 'td', r.gupNovo);
                celula(linha, 'td', r.usuarioAlteracaoGup);
                celula(linha, 'td', dataLocal(r.dataHoraAlteracao));
                const [rotulo, cor] = STATUS_CADASTRO[r.statusCadastroAlteracao] || [];
                const status = celula(linha, 'td', '');
                if (rotulo) {
                    status.textContent = '';
                    const selo = document.createElement('span');
                    selo.className = `badge-st ${cor}`;
                    selo.textContent = rotulo;
                    status.append(selo);
                }
                celula(linha, 'td', r.usuarioValidacaoGup);
                corpo.querySelector('tbody').append(linha);
        });
        const { currentPage, totalPages, totalCount } = resposta;
        corpo.insertAdjacentHTML('beforeend', '<div class="d-flex justify-content-between align-items-center gap-2"><span class="small text-muted"></span>' +
            '<div class="btn-group btn-group-sm"><button type="button" class="btn btn-outline-secondary" data-pagina="-1">Anterior</button>' +
            '<button type="button" class="btn btn-outline-secondary" data-pagina="1">Próxima</button></div></div>');
        corpo.lastElementChild.querySelector('span').textContent =
            `Página ${currentPage} de ${totalPages} · ${totalCount} ${totalCount === 1 ? 'registro' : 'registros'}`;
        $$('[data-pagina]', corpo).forEach(botao => {
            const destino = currentPage + Number(botao.dataset.pagina);
            botao.disabled = destino < 1 || destino > totalPages;
            botao.addEventListener('click', () => { $$('[data-pagina]', corpo).forEach(x => x.disabled = true); carregarPaginaGup(destino); });
        });
    }

    async function carregarPaginaGup(pagina) {
        const id = idSolicitacao();
        desenharHistoricoGup(id ? await listarGup(id, pagina, POR_PAGINA) : { data: [] });
    }

    async function abrirHistoricoGup() {
        const modal = modalHistoricoGup();
        const id = idSolicitacao();
        modal.querySelector('.modal-title').textContent = 'Histórico de Alterações do GUP · Solicitação' + (id ? ` #${id}` : '');
        modal.querySelector('.modal-body').textContent = 'Carregando...';
        bootstrap.Modal.getOrCreateInstance(modal).show();
        await carregarPaginaGup(1);
    }

    // ---------- Pesquisa QSA ----------
    // Preenchida pelo HUB: o asterisco só aparece para quem edita
    const COLUNAS_QSA = [['nomeCompleto', 'Nome completo'], ['funcao', 'Função'], ['cpf', 'CPF']];
    const formatarCpf = v => /^\d{11}$/.test(String(v || '')) ? String(v).replace(/^(\d{3})(\d{3})(\d{3})(\d{2})$/, '$1.$2.$3-$4') : v;
    function linhaQsa(item, editar) {
        const dis = editar ? '' : ' disabled';
        item = Object.assign({}, item, { cpf: formatarCpf(item.cpf) });
        return `<tr><td class="col-num text-muted"></td>${COLUNAS_QSA.map(([c, r]) => `<td><input type="text" class="form-control form-control-sm" maxlength="${c === 'cpf' ? 14 : 255}" aria-label="${esc(r)}" data-qsa="${c}" value="${esc(item[c])}"${dis}></td>`).join('')}`
            + (editar ? '<td class="text-end"><button type="button" class="btn btn-sm btn-link text-danger" data-remover-qsa title="Remover"><i class="bi bi-trash"></i></button></td>' : '') + '</tr>';
    }
    function montarQsa(itens) {
        const sec = $('[data-colecao="pesquisasQsa"]');
        if (!sec) return;
        const editar = ehHub();
        sec.classList.toggle('somente-hub', !editar);
        sec.innerHTML = `<h3 class="bloco-t">${esc(sec.dataset.rotulo || 'Pesquisa QSA')}</h3><div class="table-responsive"><table class="table table-sm align-middle mb-1 tabela-colecao">
            <thead><tr><th class="col-num">#</th>${COLUNAS_QSA.map(([, r]) => `<th>${esc(r)}${editar ? ' <span class="req">*</span>' : ''}</th>`).join('')}${editar ? '<th class="text-end">Ações</th>' : ''}</tr></thead>
            <tbody>${(itens || []).map(i => linhaQsa(i, editar)).join('')}</tbody></table></div>`
            + (editar ? '<button type="button" class="btn btn-sm btn-outline-primary" data-incluir-qsa><i class="bi bi-plus-lg"></i> Adicionar Pesquisado</button>'
                : (itens && itens.length ? '' : '<div class="form-text">Nenhuma pessoa.</div>'))
            + '<div class="msg-colecao form-text"></div>';
        // a nota do HUB (seção gerada logo depois, com o mesmo título) passa para baixo do título da grade
        const prox = sec.nextElementSibling;
        const titulo = prox && $('.bloco-t', prox);
        const aviso = prox && prox.matches('section.bloco') && !prox.dataset.colecao && titulo && titulo.textContent.trim() === (sec.dataset.rotulo || 'Pesquisa QSA') && $('.aviso', prox);
        if (aviso) { $('.bloco-t', sec).after(aviso); prox.remove(); }
        numerarQsa(sec);
    }
    function numerarQsa(sec) { $$('tbody tr', sec).forEach((tr, i) => { const td = $('.col-num', tr); if (td) td.textContent = i + 1; }); }
    const lerQsa = () => $$('[data-colecao="pesquisasQsa"] tbody tr').map(tr => {
        const o = {};
        COLUNAS_QSA.forEach(([c]) => { o[c] = (($(`[data-qsa="${c}"]`, tr) || {}).value || '').trim() || null; });
        return o;
    }).filter(o => Object.values(o).some(v => v));

    // ---------- Clientes adicionais: consulta do CNPJ/NIF no cadastro ----------
    // Ao sair do CNPJ/NIF (24/11): com exatamente um cliente no cadastro, a Razão Social vazia (ou preenchida por uma consulta anterior) recebe o
    // nome do cadastro; sem cadastro ou com mais de um cliente, fica para digitar. Ao abrir a solicitação só mostra a situação (não preenche).
    async function conferirClienteAdicional(input, preencher) {
        const cel = input.closest('td');
        if (!cel) return;
        $$('.cliente-adicional-st', cel).forEach(x => x.remove());
        const razao = input.closest('tr') && $('[data-item="razaoSocial"]', input.closest('tr'));
        const v = input.value.trim(), d = digitos(v);
        const limparAutomatica = () => { if (preencher && razao && razao.dataset.auto && razao.value === razao.dataset.auto) { razao.value = ''; delete razao.dataset.auto; delete razao.dataset.autoDoc; alterado(); } };
        if (!v) { limparAutomatica(); return; }
        const tipo = d.length === 14 && d === v.replace(/[.\-/\s]/g, '') ? 'CNPJ' : d.length === 11 && d === v.replace(/[.\-\s]/g, '') ? 'CPF' : 'NIF';
        const r = await consultar(tipo, tipo === 'NIF' ? v : d);
        if (!r || r.encontrado === null || r.encontrado === undefined) {
            // Consulta indisponível: o nome que veio do cadastro para outro documento não fica com este
            if (input.value.trim() === v && razao && razao.dataset.autoDoc && razao.dataset.autoDoc !== v) limparAutomatica();
            return;
        }
        if (input.value.trim() !== v) return;
        const unico = r.encontrado && r.clientes && r.clientes.length === 1 ? r.clientes[0] : null;
        if (preencher && razao) {
            if (unico && unico.nome && (!razao.value.trim() || (razao.dataset.auto && razao.value === razao.dataset.auto))) {
                if (razao.value !== unico.nome) { razao.value = unico.nome; alterado(); }
                razao.dataset.auto = unico.nome;
                razao.dataset.autoDoc = v;
            } else if (!unico) limparAutomatica();
        }
        // Situação com a origem da Razão Social (UX 25/11): do cadastro, ou o nome que o cadastro tem quando a digitada é outra
        const nomeCadastro = unico && unico.nome ? String(unico.nome) : '';
        const situacao = !unico ? `Cadastrado no portal (${(r.clientes || []).length} clientes com este documento: confira a Razão Social)`
            : !razao || !nomeCadastro ? 'Cadastrado no portal'
            : razao.value.trim() === nomeCadastro.trim() ? 'Cadastrado no portal: Razão Social do cadastro'
            : `Cadastrado no portal como "${esc(nomeCadastro)}"`;
        if (r.encontrado) cel.insertAdjacentHTML('beforeend', `<div class="cliente-adicional-st form-text text-success"><i class="bi bi-check-circle"></i> ${situacao}</div>`);
        else {
            const q = new URLSearchParams({ documentNumber: tipo === 'NIF' ? v : d });
            if (r.tipoDocumentoId) q.set('documentTypeId', r.tipoDocumentoId);
            if (razao && razao.value.trim()) q.set('entityName', razao.value.trim());
            cel.insertAdjacentHTML('beforeend', `<div class="cliente-adicional-st form-text"><a target="_blank" rel="noopener" href="${URL_CADASTRAR_CLIENTE}?${q.toString()}"><i class="bi bi-person-plus"></i> Cadastrar no Portal de Clientes</a></div>`);
        }
    }

    // ---------- Analista responsável do BCK: a opção guarda "Nome <e-mail>"; a tela mostra só o nome ----------
    function nomesDoAnalista() {
        const sel = $('[data-campo="analistaResponsavel"]');
        if (!sel || sel.tagName !== 'SELECT') return;
        $$('option', sel).forEach(o => { const m = /^(.*?)\s*<[^>]+>(.*)$/.exec(o.textContent); if (m) { const v = o.value; o.value = v; o.textContent = m[1] + m[2]; } });
    }

    document.addEventListener('hub:form-carregado', e => {
        const o = e.detail || {};
        clienteId = o.clienteId || null;
        montarQsa(o.pesquisasQsa || []);
        nomesDoAnalista();
        lapisGup();
        validacaoGup();
        atualizarUltimoGup(o.id || idSolicitacao());
        $$('[data-colecao="clientesAdicionais"] [data-item="documento"]').forEach(i => { if (i.value.trim()) conferirClienteAdicional(i); });
    });

    document.addEventListener('hub:form-coletando', e => {
        if (!e.detail) return;
        if (clienteId) e.detail.clienteId = clienteId;
        if (ehHub()) e.detail.pesquisasQsa = lerQsa();
    });

    // Outro documento ou tipo em Dados Gerais: a GUP e o lápis do cliente anterior deixam de valer (a API relê a GUP ao salvar)
    function limparClienteAnterior(e) {
        if (!e.target.matches || !e.target.matches('[data-campo="documento"], [data-campo="tipoDocumento"]')) return;
        clienteId = null;
        const gup = $('[data-campo="gup"]');
        if (gup) gup.value = '';
        lapisGup();
    }
    document.addEventListener('input', limparClienteAnterior);
    document.addEventListener('change', limparClienteAnterior);
    // Consulta do cliente em Dados Gerais (hub-cliente.js) e volta da edição do cliente em outra aba do navegador
    document.addEventListener('hub:cliente-consultado', () => { clienteId = null; atualizarGup(); });
    window.addEventListener('focus', atualizarGup);
    document.addEventListener('visibilitychange', () => { if (document.visibilityState === 'visible') atualizarGup(); });
    document.addEventListener('click', e => {
        if (e.target.closest('[data-aba="1"]')) atualizarGup();
        const sec = e.target.closest('[data-colecao="pesquisasQsa"]');
        if (!sec || !ehHub()) return;
        if (e.target.closest('[data-incluir-qsa]')) {
            if ($$('tbody tr', sec).length >= MAX) { $('.msg-colecao', sec).textContent = `Informe no máximo ${MAX} pessoas.`; return; }
            $('tbody', sec).insertAdjacentHTML('beforeend', linhaQsa({}, true));
            numerarQsa(sec);
            const novo = $('tbody tr:last-child input', sec);
            if (novo) novo.focus();
            alterado();
        }
        const rem = e.target.closest('[data-remover-qsa]');
        if (rem) { rem.closest('tr').remove(); numerarQsa(sec); $('.msg-colecao', sec).textContent = ''; alterado(); }
    });
    document.addEventListener('input', e => {
        const i = e.target;
        if (!i.closest('[data-colecao="pesquisasQsa"]')) return;
        // CPF com a máscara das Pesquisas adicionais (11 dígitos); o valor mascarado que veio da API fica como está até ser trocado
        if (i.dataset.qsa === 'cpf' && !i.value.includes('*')) {
            const d = i.value.replace(/\D/g, '').slice(0, 11);
            i.value = d.replace(/^(\d{3})(\d)/, '$1.$2').replace(/^(\d{3})\.(\d{3})(\d)/, '$1.$2.$3').replace(/\.(\d{3})(\d{1,2})$/, '.$1-$2');
        }
        alterado();
    });
    // ---------- CPF das grades (Pesquisas adicionais e Pesquisa QSA): fórmula dos dígitos, como a API (HUBDocumento.Valido) ----------
    // CPF inválido fica em vermelho com a mensagem do documento dos Dados Gerais ao sair do campo; o CPF mascarado que veio da API não é
    // conferido. Como no documento: o rascunho salva (o vermelho sai, o aviso fica) e o submit recusa (25/11)
    function cpfValido(v) {
        const d = digitos(v);
        if (d.length !== 11 || /^(\d)\1{10}$/.test(d)) return false;
        const dv = n => { const r = d.slice(0, n).split('').reduce((s, c, i) => s + Number(c) * (n + 1 - i), 0) % 11; return r < 2 ? 0 : 11 - r; };
        return dv(9) === Number(d[9]) && dv(10) === Number(d[10]);
    }
    function conferirCpf(input) {
        const td = input.closest('td');
        if (!td) return;
        // a mensagem da API do submit (msg-err) fica até o próximo salvar ou submeter, como no documento dos Dados Gerais
        $$('.aviso-cpf', td).forEach(x => x.remove());
        const v = input.value.trim();
        const invalido = !!v && !v.includes('*') && !cpfValido(v);
        input.classList.toggle('is-invalid', invalido);
        if (invalido) td.insertAdjacentHTML('beforeend', '<div class="aviso-cpf form-text text-danger" aria-live="polite">Número de CPF inválido.</div>');
    }
    // Ao digitar com o campo em vermelho, o aviso sai (como o documento dos Dados Gerais)
    document.addEventListener('input', e => {
        const i = e.target;
        if (!(i.matches && i.matches('[data-colecao="pesquisasAdicionais"] [data-item="cpf"], [data-colecao="pesquisasQsa"] [data-qsa="cpf"]')) || !i.classList.contains('is-invalid')) return;
        i.classList.remove('is-invalid');
        const td = i.closest('td');
        if (td) $$('.aviso-cpf', td).forEach(x => x.remove());
    });
    document.addEventListener('focusout', e => {
        const i = e.target;
        if (i.matches && i.matches('[data-colecao="clientesAdicionais"] [data-item="documento"]')) conferirClienteAdicional(i, true);
        if (i.matches && i.matches('[data-colecao="pesquisasAdicionais"] [data-item="cpf"], [data-colecao="pesquisasQsa"] [data-qsa="cpf"]')) conferirCpf(i);
    });
})();
