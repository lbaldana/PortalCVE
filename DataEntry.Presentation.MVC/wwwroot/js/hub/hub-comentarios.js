// Comentários da solicitação: aba fixa na borda direita e painel lateral, disponíveis em qualquer aba da tela.
(function () {
    'use strict';

    const URL_BASE = '/FormularioSolicitacaoComentarios';
    const MAXIMO = 4000;
    let id = (window.hubForm || {}).id || null;

    const $ = s => document.querySelector(s);
    const token = () => ($('input[name="__RequestVerificationToken"]') || {}).value || '';

    async function chamar(metodo, url, corpo) {
        let r;
        try {
            r = await fetch(url, {
                method: metodo,
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token() },
                body: corpo === undefined ? undefined : JSON.stringify(corpo)
            });
        } catch { return { ok: false, status: 0, dados: null }; }
        let dados = null;
        try { dados = await r.json(); } catch { /* sem corpo */ }
        if (r.redirected) return { ok: false, status: 401, dados: null };
        return { ok: r.ok, status: r.status, dados };
    }

    function montar() {
        document.body.insertAdjacentHTML('beforeend', `
            <button type="button" class="coment-aba" id="coment-aba" aria-controls="coment-painel" aria-expanded="false"><i class="bi bi-chevron-left" aria-hidden="true"></i><span id="coment-rotulo">Comentários (0)</span></button>
            <aside class="coment-painel" id="coment-painel" role="dialog" aria-label="Comentários da solicitação" hidden>
                <div class="coment-topo"><h2>Comentários</h2><button type="button" class="btn-close" id="coment-fechar" aria-label="Fechar"></button></div>
                <div class="coment-lista" id="coment-lista"></div>
                <div class="coment-aviso" id="coment-aviso" hidden>Salve o rascunho para registrar comentários</div>
                <div class="coment-novo" id="coment-novo">
                    <textarea class="form-control" id="coment-texto" rows="3" maxlength="${MAXIMO}" aria-label="Novo comentário" placeholder="Escreva um comentário"></textarea>
                    <div class="coment-acoes"><span class="text-danger small" id="coment-erro" role="alert"></span><button type="button" class="btn btn-primary btn-sm" id="coment-enviar">Enviar</button></div>
                </div>
            </aside>`);
        $('#coment-aba').addEventListener('click', () => abrir($('#coment-painel').hidden));
        $('#coment-fechar').addEventListener('click', () => abrir(false));
        $('#coment-enviar').addEventListener('click', enviar);
    }

    function abrir(sim) {
        $('#coment-painel').hidden = !sim;
        $('#coment-aba').setAttribute('aria-expanded', String(sim));
        document.body.classList.toggle('coment-aberto', sim);
        if (sim) { atualizarEstado(); carregar(); }
    }

    function atualizarEstado() {
        $('#coment-aviso').hidden = !!id;
        $('#coment-novo').hidden = !id;
    }

    const dataHora = v => window.hubDatas.dataHora(v);

    // Só textContent: o comentário é texto puro, sem HTML
    function item(c) {
        const div = document.createElement('div');
        div.className = 'coment-item';
        const nome = document.createElement('strong');
        nome.textContent = c.criadoPorNome || c.criadoPorEmail;
        const email = document.createElement('span');
        email.className = 'coment-meta';
        email.textContent = ` ${c.criadoPorEmail} · ${dataHora(c.dataCriacao)}`;
        const texto = document.createElement('div');
        texto.className = 'coment-texto';
        texto.textContent = c.comentario;
        div.append(nome, email, texto);
        return div;
    }

    function desenhar(itens) {
        const lista = $('#coment-lista');
        lista.replaceChildren(...itens.map(item));
        if (!itens.length && id) { const v = document.createElement('p'); v.className = 'text-muted small'; v.textContent = 'Nenhum comentário registrado.'; lista.append(v); }
        $('#coment-rotulo').textContent = `Comentários (${itens.length})`;
    }

    async function carregar() {
        if (!id) { desenhar([]); return; }
        const r = await chamar('GET', `${URL_BASE}/Listar/${id}`);
        if (!r.ok) { $('#coment-erro').textContent = 'Não foi possível carregar os comentários.'; return; }
        $('#coment-erro').textContent = '';
        desenhar((r.dados && r.dados.data) || []);
    }

    async function enviar() {
        const campo = $('#coment-texto'), botao = $('#coment-enviar');
        const texto = campo.value.trim();
        $('#coment-erro').textContent = '';
        if (!texto) { $('#coment-erro').textContent = 'Escreva o comentário.'; return; }
        botao.disabled = true;
        try {
            const r = await chamar('POST', `${URL_BASE}/Incluir/${id}`, { comentario: texto });
            if (!r.ok) {
                const erro = r.dados && ((r.dados.errors && r.dados.errors[0] && r.dados.errors[0].message) || r.dados.message);
                $('#coment-erro').textContent = erro || 'Não foi possível registrar o comentário.';
                return;
            }
            campo.value = '';
            await carregar();
        } finally { botao.disabled = false; }
    }

    document.addEventListener('DOMContentLoaded', () => { montar(); atualizarEstado(); carregar(); });
    document.addEventListener('hub:solicitacao-criada', e => { id = e.detail.id; atualizarEstado(); carregar(); });
})();
