// KYC-BCK: anexos por tipo (só os tipos ativos: BCK e QSA). Uma área por tipo para escolher ou arrastar o arquivo; lista com baixar e remover.
// PDF, JPG, PNG, Word, PowerPoint ou Excel até 15 MB, como nas abas (a API confere de novo, inclusive o conteúdo). Solicitação nova: anexos
// depois do primeiro salvar.
// Só o HUB envia, remove e marca o tipo como não aplicável (vai no salvar); os demais veem e baixam. Selo por tipo: Anexado, Pendente ou Não aplicável.
(function () {
    'use strict';

    const URL = '/FormularioSolicitacaoAnexos';
    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.from((r || document).querySelectorAll(s));
    const esc = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');
    const token = () => ($('input[name="__RequestVerificationToken"]') || {}).value || '';
    let config = null, carregadoPara = null, ultimaLista = [];
    let naoAplicaveis = new Set();
    const ehHub = () => (window.hubForm || {}).podeEditarStatusBck === true && (window.hubForm || {}).modo !== 'detalhes';
    const abaNaoAplicavel = () => !!($('[data-aba="1"]') || { classList: { contains: () => false } }).classList.contains('nao-aplicavel');
    function selo(tipo, anexos) {
        if (anexos.length) return '<span class="selo-anexo selo-anexado">Anexado</span>';
        if (naoAplicaveis.has(tipo.id) || abaNaoAplicavel()) return '<span class="selo-anexo selo-na">Não aplicável</span>';
        return '<span class="selo-anexo selo-pendente">Pendente</span>';
    }

    function idAtual() {
        const m = /\/(?:Editar|Detalhes)\/(\d+)/i.exec(location.pathname);
        return m ? Number(m[1]) : ((window.hubForm || {}).id || null);
    }

    async function json(metodo, url, corpo) {
        try {
            const r = await fetch(url, { method: metodo, headers: metodo === 'POST' ? { 'RequestVerificationToken': token() } : { 'Accept': 'application/json' }, body: corpo });
            if (r.redirected) return { ok: false, status: 401, d: null };
            let d = null; try { d = await r.json(); } catch { }
            return { ok: r.ok, status: r.status, d: d && 'data' in d ? d.data : d, msg: d && (d.message || d.mensagem) };
        } catch { return { ok: false, status: 0, d: null }; }
    }

    const tamanho = b => b >= 1048576 ? `${(b / 1048576).toFixed(1).replace('.', ',')} MB` : `${Math.max(1, Math.round(b / 1024))} KB`;

    function erroDe(r) {
        if (r.status === 401 || r.status === 403) return 'Sessão expirada ou sem permissão. Entre novamente no portal.';
        if (r.status === 404) return 'Solicitação ou anexo não encontrado.';
        if (r.status === 0) return 'Sem conexão com o servidor.';
        return r.msg || 'Não foi possível concluir.';
    }

    // Extensões e tamanho da API (Configuracao); sem ela, as mesmas da API
    const aceitas = () => ((config && config.extensoes) || ['.pdf', '.jpg', '.jpeg', '.png', '.doc', '.docx', '.ppt', '.pptx', '.xls', '.xlsx']).map(x => String(x).toLowerCase());
    const limite = () => (config && config.tamanhoMaximoBytes) || 15728640;
    const mb = () => Math.round(limite() / 1048576);

    function area(tipo, anexos) {
        const extensoes = aceitas().join(',');
        const hub = ehHub(), na = naoAplicaveis.has(tipo.id);
        return `<div class="col-12 col-xl-6"><div class="area-anexo" data-tipo="${tipo.id}">
            <div class="fw-semibold mb-1 d-flex align-items-center gap-2">${esc(tipo.nome)} <span class="req req-fin" title="Obrigatório para finalizar a aba (anexe ou marque como não aplicável)">*</span> ${selo(tipo, anexos)}
                ${hub && !anexos.length ? `<button type="button" class="btn btn-sm btn-link ms-auto" data-anexo-na="${tipo.id}">${na ? 'Desfazer não aplicável' : 'Marcar como não aplicável'}</button>` : ''}</div>
            ${hub && !na ? `<label class="soltar" tabindex="0"><input type="file" class="d-none" accept="${extensoes}" data-enviar="${tipo.id}">
                <i class="bi bi-cloud-arrow-up"></i> Clique para anexar ou arraste o arquivo aqui<span class="d-block small text-muted">Formatos aceitos: PDF, JPG, PNG, Word, PowerPoint e Excel (máx. ${mb()} MB)</span></label>` : ''}
            <div class="msg-anexo form-text" aria-live="polite"></div>
            <ul class="list-unstyled mb-0 mt-1">${anexos.map(a => `<li class="d-flex align-items-center gap-2 py-1">
                <i class="bi bi-paperclip"></i><a href="${URL}/Baixar/${a.id}" target="_blank" rel="noopener">${esc(a.nomeArquivo)}</a>
                <span class="text-muted small">${a.tamanhoBytes ? tamanho(a.tamanhoBytes) : ''}</span>
                ${hub ? `<button type="button" class="btn btn-sm btn-link text-danger ms-auto" data-remover-anexo="${a.id}" title="Remover"><i class="bi bi-trash"></i></button>` : ''}</li>`).join('')}</ul>
        </div></div>`;
    }

    async function carregar() {
        const sec = $('[data-anexos]');
        if (!sec) return;
        const id = idAtual();
        if (!id) {
            sec.innerHTML = `<h3 class="bloco-t">${esc(sec.dataset.rotulo || 'Anexos')}</h3><div class="aviso"><i class="bi bi-info-circle"></i> Salve o rascunho para anexar arquivos.</div>`;
            return;
        }
        if (!config) {
            const c = await json('GET', `${URL}/Configuracao`);
            if (!c.ok) { sec.innerHTML = `<h3 class="bloco-t">${esc(sec.dataset.rotulo || 'Anexos')}</h3><div class="msg-anexo text-danger">${esc(erroDe(c))}</div>`; return; }
            config = c.d || {};
        }
        const l = await json('GET', `${URL}/Listar/${id}`);
        const anexos = l.ok && Array.isArray(l.d) ? l.d : [];
        ultimaLista = anexos;
        const tipos = config.tipos || [];
        sec.innerHTML = `<h3 class="bloco-t">${esc(sec.dataset.rotulo || 'Anexos')}</h3>`
            + (ehHub() ? '' : '<div class="aviso"><i class="bi bi-info-circle"></i> Anexos do BCK e do QSA: preenchimento realizado somente pelo time do Hub.</div>')
            + (l.ok ? '' : `<div class="msg-anexo text-danger">${esc(erroDe(l))}</div>`)
            + (tipos.length ? `<div class="row g-3">${tipos.map(t => area(t, anexos.filter(a => a.categoriaId === t.id))).join('')}</div>`
                : '<div class="form-text">Nenhum tipo de anexo ativo.</div>');
        carregadoPara = id;
    }

    async function enviar(tipoId, arquivo, caixa) {
        const msg = $('.msg-anexo', caixa);
        const ext = (arquivo.name.match(/\.[^.]+$/) || [''])[0].toLowerCase();
        if (!aceitas().includes(ext)) { msg.textContent = 'Envie um arquivo PDF, JPG, PNG, Word (.doc, .docx), PowerPoint (.ppt, .pptx) ou Excel (.xls, .xlsx).'; msg.classList.add('text-danger'); return; }
        if (arquivo.size > limite()) { msg.textContent = `O arquivo passa de ${mb()} MB.`; msg.classList.add('text-danger'); return; }
        msg.classList.remove('text-danger'); msg.textContent = 'Enviando…';
        const corpo = new FormData();
        corpo.append('arquivo', arquivo, arquivo.name);
        const r = await json('POST', `${URL}/Enviar/${idAtual()}?categoriaId=${tipoId}`, corpo);
        if (!r.ok) {
            const erros = r.d && Array.isArray(r.d.errors) ? r.d.errors : [];
            msg.textContent = erros.length ? erros.map(e => e.message).join(' ') : erroDe(r);
            msg.classList.add('text-danger');
            return;
        }
        await carregar();
    }

    document.addEventListener('change', e => {
        const inp = e.target.closest('[data-enviar]');
        if (inp && inp.files && inp.files[0]) enviar(inp.dataset.enviar, inp.files[0], inp.closest('.area-anexo'));
    });
    document.addEventListener('dragover', e => { const z = e.target.closest('.area-anexo .soltar'); if (z) { e.preventDefault(); z.classList.add('sobre'); } });
    document.addEventListener('dragleave', e => { const z = e.target.closest('.area-anexo .soltar'); if (z) z.classList.remove('sobre'); });
    document.addEventListener('drop', e => {
        const z = e.target.closest('.area-anexo .soltar');
        if (!z) return;
        e.preventDefault(); z.classList.remove('sobre');
        const f = e.dataTransfer && e.dataTransfer.files && e.dataTransfer.files[0];
        const caixa = z.closest('.area-anexo');
        if (f) enviar(caixa.dataset.tipo, f, caixa);
    });
    document.addEventListener('keydown', e => {
        const z = e.target.closest('.area-anexo .soltar');
        if (z && (e.key === 'Enter' || e.key === ' ')) { e.preventDefault(); $('input[type=file]', z).click(); }
    });
    function renderizar() {
        const sec = $('[data-anexos]'), tipos = (config && config.tipos) || [];
        const linha = sec && $('.row.g-3', sec);
        if (linha) linha.innerHTML = tipos.map(t => area(t, ultimaLista.filter(a => a.categoriaId === t.id))).join('');
    }
    document.addEventListener('click', async e => {
        const na = e.target.closest('[data-anexo-na]');
        if (na) {
            const id = Number(na.dataset.anexoNa);
            if (naoAplicaveis.has(id)) naoAplicaveis.delete(id); else naoAplicaveis.add(id);
            if (window.hubFormUtil && window.hubFormUtil.marcarAlterado) window.hubFormUtil.marcarAlterado();
            renderizar();
            return;
        }
        const b = e.target.closest('[data-remover-anexo]');
        if (b) {
            const util = window.hubFormUtil || {};
            if (util.confirmar && !(await util.confirmar('Remover este anexo?', 'Remover'))) return;
            const r = await json('POST', `${URL}/Remover/${b.dataset.removerAnexo}`);
            if (!r.ok) { const m = $('.msg-anexo', b.closest('.area-anexo')); m.textContent = erroDe(r); m.classList.add('text-danger'); return; }
            await carregar();
            return;
        }
        // depois do primeiro salvar, abrir a aba KYC-BCK carrega os anexos
        if (e.target.closest('[data-aba="1"]') && idAtual() && carregadoPara !== idAtual()) carregar();
    });
    document.addEventListener('hub:form-carregado', e => { naoAplicaveis = new Set(((e.detail || {}).anexosNaoAplicaveis) || []); carregar(); });
    document.addEventListener('hub:form-coletando', e => { if (e.detail && ehHub()) e.detail.anexosNaoAplicaveis = Array.from(naoAplicaveis); });
})();
