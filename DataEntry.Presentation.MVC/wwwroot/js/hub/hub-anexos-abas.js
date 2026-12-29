// Anexos das abas Independência, Riscos e Orçamento: uma área por tipo. Mesmas rotas e regras dos anexos do KYC-BCK (PDF, JPG, PNG, Word, PowerPoint ou Excel até 15 MB).
(function () {
    'use strict';

    const URL = '/FormularioSolicitacaoAnexos';
    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.from((r || document).querySelectorAll(s));
    const esc = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');
    const token = () => ($('input[name="__RequestVerificationToken"]') || {}).value || '';
    let config = null, carregadoPara = null;

    const idAtual = () => { const m = /\/(?:Editar|Detalhes)\/(\d+)/i.exec(location.pathname); return m ? Number(m[1]) : ((window.hubForm || {}).id || null); };
    const somenteLeitura = () => (window.hubForm || {}).modo === 'detalhes';
    const tamanho = b => b >= 1048576 ? `${(b / 1048576).toFixed(1).replace('.', ',')} MB` : `${Math.max(1, Math.round(b / 1024))} KB`;

    async function json(metodo, url, corpo) {
        try {
            const r = await fetch(url, { method: metodo, headers: metodo === 'POST' ? { 'RequestVerificationToken': token() } : { 'Accept': 'application/json' }, body: corpo });
            if (r.redirected) return { ok: false, status: 401, d: null };
            let d = null; try { d = await r.json(); } catch { /* sem corpo */ }
            return { ok: r.ok, status: r.status, d: d && 'data' in d ? d.data : d, msg: d && (d.message || d.mensagem), erros: d && Array.isArray(d.errors) ? d.errors : [] };
        } catch { return { ok: false, status: 0, d: null, erros: [] }; }
    }
    function erroDe(r) {
        if (r.status === 401 || r.status === 403) return 'Sessão expirada ou sem permissão. Entre novamente no portal.';
        if (r.status === 404) return 'Solicitação ou anexo não encontrado.';
        if (r.status === 0) return 'Sem conexão com o servidor.';
        return r.erros.length ? r.erros.map(e => e.message).join(' ') : (r.msg || 'Não foi possível concluir.');
    }

    // Anexos cobrados quando o HUB finaliza a aba (HUBFinalizacao.cs); o PMR só com risco final acima de Normal
    const EXIGIDOS = ['RSC_PMR', 'ORC_PROPOSTA_FINAL', 'ORC_ACEITE_CLIENTE'];
    // PMR: obrigatório só com risco final "Maior que o normal" ou "Muito maior que o normal" (HUBRiscos.ExigePmr)
    const pmrExigido = () => /^(maior que o normal|muito maior que o normal)$/i.test(((document.querySelector('[data-campo="riscofinal"]') || {}).value || '').trim());
    // Engagement filho (27/11): Proposta Final e Aceite do cliente opcionais (valem os do engagement pai)
    const filho = () => /^engagement filho$/i.test(((document.querySelector('[data-campo="tipoRequisicao"]') || {}).value || '').trim());
    const exigido = tipo => EXIGIDOS.includes(tipo.codigo) && (tipo.codigo !== 'RSC_PMR' || pmrExigido()) && !(tipo.codigo.startsWith('ORC_') && filho());
    // Selo do tipo: Anexado (tem arquivo), Não aplicável (aba não aplicável ou PMR sem risco acima de Normal) ou Pendente
    function selo(tipo, anexos) {
        if (anexos.length) return '<span class="selo-anexo selo-anexado">Anexado</span>';
        const sec = document.querySelector(`[data-anexos-aba="${tipo.aba}"]`);
        const na = (sec && sec.closest('.aba-nao-aplicavel')) || (tipo.codigo === 'RSC_PMR' && !pmrExigido());
        if (na) return '<span class="selo-anexo selo-na">Não aplicável</span>';
        // Pendente só no que é exigido para finalizar; os demais tipos são opcionais (23/11, UX)
        const exigidoAgora = exigido(tipo) || (tipo.codigo === DCCS_RESULTADO && dccsSim());
        return exigidoAgora ? '<span class="selo-anexo selo-pendente">Pendente</span>' : '<span class="selo-anexo selo-na">Opcional</span>';
    }

    // DCCS - Resultado: obrigatório para finalizar com "DCCS existente?" = Sim (17/11; regra em HUBFinalizacao.cs, aviso do hub-form.js)
    const DCCS_RESULTADO = 'IND_DCCS_RESULTADO';
    const dccsSim = () => /^sim$/i.test(((document.querySelector('[data-campo="dccsExistente"]') || {}).value || '').trim());
    let ultimosAnexos = [];
    document.addEventListener('hub:dccs-alterado', () => {
        $$('[data-anexo-dccs]').forEach(m => m.classList.toggle('d-none', !dccsSim()));
        // Selo do DCCS - Resultado acompanha a resposta sem recarregar a lista
        const tipo = ((config && config.tiposDasAbas) || []).find(t => t.codigo === DCCS_RESULTADO);
        const s = tipo && $(`[data-tipo-aba="${tipo.id}"] .selo-anexo`);
        if (s) s.outerHTML = selo(tipo, ultimosAnexos.filter(a => a.categoriaId === tipo.id));
    });

    // Extensões e tamanho da API (Configuracao); sem ela, as mesmas da API: PDF, imagens, Word, PowerPoint e Excel até 15 MB
    // Tipo com formato próprio (PAF draft: só .xlsm, 23/11): extensões e mensagem do tipo, vindas da API
    const aceitas = tipo => ((tipo && tipo.extensoes && tipo.extensoes.length ? tipo.extensoes : null) || (config && config.extensoes) || ['.pdf', '.jpg', '.jpeg', '.png', '.doc', '.docx', '.ppt', '.pptx', '.xls', '.xlsx']).map(x => String(x).toLowerCase());
    const formatoProprio = tipo => aceitas(tipo).join() === '.xlsm';
    const mensagemFormato = tipo => (tipo && tipo.mensagemFormato) || 'Envie um arquivo PDF, JPG, PNG, Word (.doc, .docx), PowerPoint (.ppt, .pptx) ou Excel (.xls, .xlsx).';
    const limite = () => (config && config.tamanhoMaximoBytes) || 15728640;
    const mb = () => Math.round(limite() / 1048576);

    function area(tipo, anexos) {
        const leitura = somenteLeitura();
        const extensoes = aceitas(tipo).join(',');
        const col = { RISCO: 'col-xl-4', ORCAMENTO: 'col-xl-6' }[tipo.aba] || 'col-xl-3';   // 3 por linha em Riscos, 2 no Orçamento (prints)
        return `<div class="col-12 col-md-6 ${col}"><div class="area-anexo-aba" data-tipo-aba="${tipo.id}">
            <div class="fw-semibold mb-1 d-flex align-items-center gap-2 flex-wrap">${esc(tipo.nome)}${exigido(tipo) ? ` <span class="req req-fin${tipo.codigo === 'RSC_PMR' ? ' req-todos' : ''}" title="Obrigatório para finalizar a aba">*</span>` : ''}${tipo.codigo === DCCS_RESULTADO ? ` <span class="req req-fin req-todos${dccsSim() ? '' : ' d-none'}" data-anexo-dccs title="Obrigatório para finalizar a aba">*</span>` : ''} ${selo(tipo, anexos)}</div>
            ${leitura ? '' : `<label class="soltar-aba" tabindex="0"><input type="file" class="d-none" accept="${extensoes}" data-enviar-aba="${tipo.id}">
                <i class="bi bi-paperclip"></i> Clique para anexar ou arraste o arquivo aqui<span class="d-block small text-muted">${formatoProprio(tipo) ? 'Formato aceito: Excel com macros .xlsm' : aceitas(tipo).includes('.xlsm') ? 'Formatos aceitos: PDF, JPG, PNG, Word, PowerPoint e Excel, inclusive com macros (.xlsm)' : 'Formatos aceitos: PDF, JPG, PNG, Word, PowerPoint e Excel'} (máx.&nbsp;${mb()}&nbsp;MB)</span></label>`}
            <div class="msg-anexo-aba form-text" aria-live="polite"></div>
            <ul class="list-unstyled mb-0 mt-1">${anexos.map(a => `<li class="d-flex align-items-center gap-2 py-1">
                <i class="bi bi-paperclip"></i><a href="${URL}/Baixar/${a.id}" target="_blank" rel="noopener">${esc(a.nomeArquivo)}</a>
                <span class="text-muted small">${a.tamanhoBytes ? tamanho(a.tamanhoBytes) : ''}${a.createdDate && window.hubDatas ? ' · ' + esc(window.hubDatas.dataHora(a.createdDate)) : ''}</span>
                ${leitura ? '' : `<button type="button" class="btn btn-sm btn-link text-danger ms-auto" data-remover-anexo-aba="${a.id}" title="Remover" aria-label="Remover ${esc(a.nomeArquivo)}"><i class="bi bi-trash"></i></button>`}</li>`).join('')}
                ${leitura && !anexos.length ? '<li class="form-text">Nenhum arquivo.</li>' : ''}</ul>
        </div></div>`;
    }

    async function carregar() {
        const secoes = $$('[data-anexos-aba]');
        if (!secoes.length) return;
        const titulo = s => `<h3 class="bloco-t">${esc(s.dataset.rotulo || 'Anexos')}</h3>`;
        const id = idAtual();
        if (!id) {
            secoes.forEach(s => { s.innerHTML = `${titulo(s)}<div class="aviso"><i class="bi bi-info-circle"></i> Salve o rascunho para anexar arquivos.</div>`; });
            return;
        }
        if (!config) {
            const c = await json('GET', `${URL}/Configuracao`);
            if (!c.ok) { secoes.forEach(s => { s.innerHTML = `${titulo(s)}<div class="text-danger">${esc(erroDe(c))}</div>`; }); return; }
            config = c.d || {};
        }
        const l = await json('GET', `${URL}/Listar/${id}`);
        const anexos = l.ok && Array.isArray(l.d) ? l.d : [];
        ultimosAnexos = anexos;
        secoes.forEach(s => {
            const tipos = (config.tiposDasAbas || []).filter(t => t.aba === s.dataset.anexosAba);
            s.innerHTML = titulo(s) + (l.ok ? '' : `<div class="text-danger">${esc(erroDe(l))}</div>`)
                + (tipos.length ? `<div class="row g-3">${tipos.map(t => area(t, anexos.filter(a => a.categoriaId === t.id))).join('')}</div>`
                    : '<div class="form-text">Nenhum tipo de anexo ativo.</div>');
        });
        carregadoPara = id;
    }

    async function enviar(tipoId, arquivo, caixa) {
        const msg = $('.msg-anexo-aba', caixa);
        const ext = (arquivo.name.match(/\.[^.]+$/) || [''])[0].toLowerCase();
        const tipo = ((config && config.tiposDasAbas) || []).find(t => String(t.id) === String(tipoId));
        if (!aceitas(tipo).includes(ext)) { msg.textContent = mensagemFormato(tipo); msg.classList.add('text-danger'); return; }
        if (arquivo.size > limite()) { msg.textContent = `O arquivo passa de ${mb()} MB.`; msg.classList.add('text-danger'); return; }
        msg.classList.remove('text-danger'); msg.textContent = 'Enviando…';
        const corpo = new FormData();
        corpo.append('arquivo', arquivo, arquivo.name);
        const r = await json('POST', `${URL}/Enviar/${idAtual()}?categoriaId=${tipoId}`, corpo);
        if (!r.ok) { msg.textContent = erroDe(r); msg.classList.add('text-danger'); return; }
        await carregar();
    }

    document.addEventListener('change', e => {
        const inp = e.target.closest('[data-enviar-aba]');
        if (inp && inp.files && inp.files[0]) enviar(inp.dataset.enviarAba, inp.files[0], inp.closest('.area-anexo-aba'));
    });
    document.addEventListener('dragover', e => { const z = e.target.closest('.soltar-aba'); if (z) { e.preventDefault(); z.classList.add('sobre'); } });
    document.addEventListener('dragleave', e => { const z = e.target.closest('.soltar-aba'); if (z) z.classList.remove('sobre'); });
    document.addEventListener('drop', e => {
        const z = e.target.closest('.soltar-aba');
        if (!z) return;
        e.preventDefault(); z.classList.remove('sobre');
        const f = e.dataTransfer && e.dataTransfer.files && e.dataTransfer.files[0];
        const caixa = z.closest('.area-anexo-aba');
        if (f) enviar(caixa.dataset.tipoAba, f, caixa);
    });
    document.addEventListener('keydown', e => {
        const z = e.target.closest('.soltar-aba');
        if (z && (e.key === 'Enter' || e.key === ' ')) { e.preventDefault(); $('input[type=file]', z).click(); }
    });
    document.addEventListener('click', async e => {
        const b = e.target.closest('[data-remover-anexo-aba]');
        if (b) {
            const util = window.hubFormUtil || {};
            if (util.confirmar && !(await util.confirmar('Remover este anexo?', 'Remover'))) return;
            const r = await json('POST', `${URL}/Remover/${b.dataset.removerAnexoAba}`);
            if (!r.ok) { const m = $('.msg-anexo-aba', b.closest('.area-anexo-aba')); m.textContent = erroDe(r); m.classList.add('text-danger'); return; }
            await carregar();
            return;
        }
        // depois do primeiro salvar, abrir uma das abas carrega os anexos
        if (e.target.closest('[data-aba]') && idAtual() && carregadoPara !== idAtual()) carregar();
    });
    document.addEventListener('hub:form-carregado', carregar);
    // Selo do PMR acompanha o Risco Final calculado na tela; os selos acompanham também o DRMS existente e a Validação do HUB
    document.addEventListener('change', e => { if (e.target.closest && e.target.closest('[data-campo="riscoCliente"], [data-campo="riscoTrabalho"], [data-campo="utilizarDrmsExistente"], [data-campo="validacaoDrmsHub"]')) setTimeout(carregar, 0); });
    document.addEventListener('hub:solicitacao-criada', carregar);
})();
