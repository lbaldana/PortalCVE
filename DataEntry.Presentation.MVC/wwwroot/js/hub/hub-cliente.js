// Dados Gerais: consulta do cliente pelo documento (preenche Nome do cliente e GUP), máscara e dígitos de CPF e CNPJ.
// Nunca bloqueia a digitação nem o salvar: cliente não localizado ou consulta indisponível só mostram a mensagem.
// Cliente não localizado: botão para o cadastro de clientes já preenchido (nova aba), só para quem tem a permissão do cadastro.
(function () {
    'use strict';

    const URL_CONSULTA = '/FormularioSolicitacaoCliente/Consultar';
    const URL_CADASTRO = '/Client/Create';
    const $ = (s, r) => (r || document).querySelector(s);
    const campo = nome => $(`[data-campo="${nome}"]`);
    const digitos = v => String(v || '').replace(/\D/g, '');
    let ultimaConsulta = '';

    // Tipo pelo começo do texto da opção ("CNPJ (Matriz)", "CPF (Pes.Fis.)", "NIF (IWRF)")
    function tipo() {
        const t = ((campo('tipoDocumento') || {}).value || '').trim().toUpperCase();
        return ['CNPJ', 'CPF', 'NIF'].find(x => t.startsWith(x)) || null;
    }

    function dv(numeros, pesos) {
        const resto = numeros.split('').reduce((s, c, i) => s + Number(c) * pesos[i], 0) % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
    function valido(t, d) {
        if (t === 'CNPJ') return d.length === 14 && !/^(\d)\1+$/.test(d)
            && dv(d.slice(0, 12), [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]) === +d[12] && dv(d.slice(0, 13), [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2]) === +d[13];
        if (t === 'CPF') return d.length === 11 && !/^(\d)\1+$/.test(d)
            && dv(d.slice(0, 9), [10, 9, 8, 7, 6, 5, 4, 3, 2]) === +d[9] && dv(d.slice(0, 10), [11, 10, 9, 8, 7, 6, 5, 4, 3, 2]) === +d[10];
        return true;
    }
    function mascara(t, d) {
        if (t === 'CNPJ' && d.length === 14) return d.replace(/^(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})$/, '$1.$2.$3/$4-$5');
        if (t === 'CPF' && d.length === 11) return d.replace(/^(\d{3})(\d{3})(\d{3})(\d{2})$/, '$1.$2.$3-$4');
        return d;
    }

    // Mensagem discreta abaixo do número do documento (lida pelo leitor de tela)
    function mensagem(texto, erro) {
        const doc = campo('documento');
        if (!doc) return;
        const caixa = doc.closest('.campo') || doc.parentElement;
        let m = $('.aviso-cliente', caixa);
        if (!m) {
            m = document.createElement('div');
            m.className = 'aviso-cliente form-text';
            m.setAttribute('aria-live', 'polite');
            caixa.appendChild(m);
        }
        m.textContent = texto || '';
        m.classList.toggle('text-danger', !!erro);
        doc.classList.toggle('is-invalid', !!erro);
        botaoCadastro(null);
    }

    // Botão "Cadastrar cliente": abre o cadastro de clientes existente com tipo, número e nome; depois do cadastro, consultar de novo
    function botaoCadastro(dados) {
        const doc = campo('documento');
        const caixa = doc && (doc.closest('.campo') || doc.parentElement);
        if (!caixa) return;
        const atual = $('.btn-cadastrar-cliente', caixa);
        if (atual) atual.remove();
        if (!dados) return;
        const q = new URLSearchParams();
        if (dados.tipoDocumentoId) q.set('documentTypeId', dados.tipoDocumentoId);
        q.set('documentNumber', dados.documento);
        const nome = ((campo('cliente') || {}).value || '').trim();
        if (nome) q.set('entityName', nome);
        caixa.insertAdjacentHTML('beforeend', `<a class="btn btn-sm btn-outline-primary mt-1 btn-cadastrar-cliente" target="_blank" rel="noopener" href="${URL_CADASTRO}?${q.toString()}"><i class="bi bi-person-plus"></i> Cadastrar cliente</a>`);
    }

    // Nome do cliente vindo do cadastro: bloqueado para todos (18/11); disabled continua indo no salvar
    function bloquearNome(bloquear) {
        const nome = campo('cliente');
        if (!nome || nome.dataset.bloqueioCadastro === undefined && !bloquear) return;
        if (bloquear) { nome.dataset.bloqueioCadastro = '1'; nome.disabled = true; nome.title = 'Nome do cadastro de clientes.'; }
        else { delete nome.dataset.bloqueioCadastro; nome.disabled = false; nome.title = ''; }
        const caixa = nome.closest('.campo') || nome.parentElement, nota = caixa && $('.nota-nome-cadastro', caixa);
        if (bloquear && caixa && !nota) caixa.insertAdjacentHTML('beforeend', '<div class="nota-nome-cadastro form-text">Nome do cadastro de clientes: para corrigir, peça o ajuste no cadastro.</div>');
        if (!bloquear && nota) nota.remove();
    }
    // Outro documento ou tipo: o nome que veio do cadastro não vale mais (liberado e limpo); nome digitado fica
    function limparCliente() {
        ultimaConsulta = '';
        const nome = campo('cliente');
        if (!nome || nome.dataset.bloqueioCadastro === undefined) return;
        bloquearNome(false);
        definir(nome, '');
    }

    function definir(el, valor) {
        if (!el || el.value === valor) return;
        el.value = valor;
        el.dispatchEvent(new Event('input', { bubbles: true }));
        el.dispatchEvent(new Event('change', { bubbles: true }));
        if (window.hubFormUtil) window.hubFormUtil.marcarAlterado();
    }

    async function consultar() {
        const doc = campo('documento'), t = tipo();
        if (!doc || doc.disabled || !t) return;
        const d = t === 'NIF' ? doc.value.trim() : digitos(doc.value);
        if (!d) { mensagem(''); return; }
        if (t !== 'NIF') {
            if (!valido(t, d)) { mensagem(`Número de ${t} inválido.`, true); return; }
            doc.value = mascara(t, d);
        }
        const chave = `${t}|${d}`;
        if (chave === ultimaConsulta) return;
        ultimaConsulta = chave;
        mensagem('Consultando o cadastro de clientes…');

        let r = null;
        try {
            const resp = await fetch(`${URL_CONSULTA}?tipoDocumento=${encodeURIComponent((campo('tipoDocumento') || {}).value || '')}&documento=${encodeURIComponent(d)}`,
                { headers: { 'Accept': 'application/json' } });
            if (resp.ok && !resp.redirected) r = await resp.json();
        } catch { r = null; }
        if (chave !== ultimaConsulta) return;   // o usuário mudou o documento enquanto a consulta rodava

        if (!r || r.encontrado === null || r.encontrado === undefined) {
            ultimaConsulta = '';
            mensagem((r && r.mensagem) || 'Consulta de clientes indisponível no momento. Preencha os dados e continue.');
            document.dispatchEvent(new CustomEvent('hub:cliente-consultado', { detail: { encontrado: null, tipo: t, documento: d } }));
            return;
        }
        if (r.encontrado && r.clientes && r.clientes.length) {
            const c = r.clientes[0];
            if (c.nome) { bloquearNome(false); definir(campo('cliente'), c.nome); bloquearNome(true); }
            const gup = campo('gup');
            if (gup && !gup.value && c.gup) definir(gup, c.gup);
        }
        mensagem(r.mensagem || '');
        if (r.encontrado === false && r.podeCadastrar) botaoCadastro({ tipoDocumentoId: r.tipoDocumentoId, documento: d });
        document.dispatchEvent(new CustomEvent('hub:cliente-consultado', { detail: { encontrado: !!r.encontrado, tipo: t, documento: d } }));
    }

    function iniciar(e) {
        const doc = campo('documento'), tipoEl = campo('tipoDocumento'), o = e && e.detail;
        if (!doc) return;
        if (o && o.clienteId && o.cliente) bloquearNome(true);
        const t = tipo();
        if (t && t !== 'NIF') doc.value = mascara(t, digitos(doc.value));
        doc.addEventListener('blur', consultar);
        doc.addEventListener('input', () => { limparCliente(); botaoCadastro(null); if (doc.classList.contains('is-invalid')) mensagem(''); });
        if (tipoEl) tipoEl.addEventListener('change', () => { limparCliente(); if (doc.value.trim()) consultar(); });
    }

    // CPF e CNPJ vão para a API só com os dígitos (a busca da listagem e a regra do submit usam os dígitos)
    document.addEventListener('hub:form-coletando', e => {
        const t = tipo(), o = e.detail;
        if (o && t && t !== 'NIF' && typeof o.documento === 'string') o.documento = digitos(o.documento) || null;
    });
    document.addEventListener('hub:form-carregado', iniciar);
})();
