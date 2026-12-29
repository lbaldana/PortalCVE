// KYC-BCK: listas Clientes adicionais (CNPJ/NIF e Razão Social) e Pesquisas adicionais (Nome completo, Função e CPF), até 50 itens cada.
// Usa os eventos do hub-form.js: hub:form-carregado (monta com o que veio da API) e hub:form-coletando (põe as listas no corpo).
// Linha toda vazia é descartada; nada é obrigatório.
(function () {
    'use strict';

    const MAX = 50;
    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.from((r || document).querySelectorAll(s));
    const esc = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');
    const LISTAS = {
        clientesAdicionais: [['documento', 'CNPJ/NIF'], ['razaoSocial', 'Razão Social']],
        pesquisasAdicionais: [['nomeCompleto', 'Nome completo'], ['funcao', 'Função'], ['cpf', 'CPF']]
    };
    const BOTAO = { clientesAdicionais: 'Adicionar Cliente', pesquisasAdicionais: 'Adicionar Pesquisado' };
    let somenteLeitura = false;

    const alterado = () => { if (window.hubFormUtil && window.hubFormUtil.marcarAlterado) window.hubFormUtil.marcarAlterado(); };

    function linha(nome, item) {
        const dis = somenteLeitura ? ' disabled' : '';
        return `<tr><td class="col-num text-muted"></td>${LISTAS[nome].map(([c, r]) => `<td><input type="text" class="form-control form-control-sm" maxlength="255" aria-label="${esc(r)}" data-item="${c}" value="${esc(item[c])}"${dis}></td>`).join('')}`
            + (somenteLeitura ? '' : `<td class="text-end"><button type="button" class="btn btn-sm btn-link text-danger" data-remover-item title="Remover"><i class="bi bi-trash"></i></button></td>`) + '</tr>';
    }

    function montar(sec, nome, itens) {
        sec.innerHTML = `<h3 class="bloco-t">${esc(sec.dataset.rotulo || nome)}</h3><div class="table-responsive"><table class="table table-sm align-middle mb-1 tabela-colecao">
            <thead><tr><th class="col-num">#</th>${LISTAS[nome].map(([, r]) => `<th>${esc(r)}</th>`).join('')}${somenteLeitura ? '' : '<th class="text-end">Ações</th>'}</tr></thead>
            <tbody>${(itens || []).map(i => linha(nome, i)).join('')}</tbody></table></div>`
            + (somenteLeitura ? (itens && itens.length ? '' : '<div class="form-text">Nenhum item.</div>')
                : `<button type="button" class="btn btn-sm btn-outline-primary" data-incluir-item><i class="bi bi-plus-lg"></i> ${BOTAO[nome]}</button>`)
            + `<div class="msg-colecao form-text"></div>`;
        numerar(sec);
    }

    // Coluna "#": posição da linha na grade
    function numerar(sec) { $$('tbody tr', sec).forEach((tr, i) => { const td = $('.col-num', tr); if (td) td.textContent = i + 1; }); }

    function ler(sec, nome) {
        return $$('tbody tr', sec).map(tr => {
            const o = {};
            LISTAS[nome].forEach(([c]) => { const v = ($(`[data-item="${c}"]`, tr) || {}).value || ''; o[c] = v.trim() || null; });
            return o;
        }).filter(o => Object.values(o).some(v => v));
    }

    document.addEventListener('hub:form-carregado', e => {
        const o = e.detail || {};
        somenteLeitura = (window.hubForm || {}).modo === 'detalhes';
        Object.keys(LISTAS).forEach(nome => { const sec = $(`[data-colecao="${nome}"]`); if (sec) montar(sec, nome, o[nome] || []); });
    });

    document.addEventListener('hub:form-coletando', e => {
        if (!e.detail) return;
        Object.keys(LISTAS).forEach(nome => { const sec = $(`[data-colecao="${nome}"]`); if (sec) e.detail[nome] = ler(sec, nome); });
    });

    document.addEventListener('click', e => {
        const sec = e.target.closest('[data-colecao="clientesAdicionais"], [data-colecao="pesquisasAdicionais"]');
        if (!sec) return;
        const nome = sec.dataset.colecao;
        if (e.target.closest('[data-incluir-item]')) {
            if ($$('tbody tr', sec).length >= MAX) { $('.msg-colecao', sec).textContent = `Informe no máximo ${MAX} itens.`; return; }
            $('tbody', sec).insertAdjacentHTML('beforeend', linha(nome, {}));
            numerar(sec);
            const novo = $('tbody tr:last-child input', sec);
            if (novo) novo.focus();
            alterado();
        }
        const rem = e.target.closest('[data-remover-item]');
        if (rem) { rem.closest('tr').remove(); numerar(sec); $('.msg-colecao', sec).textContent = ''; alterado(); }
    });
    document.addEventListener('input', e => {
        if (!e.target.closest('[data-colecao="clientesAdicionais"], [data-colecao="pesquisasAdicionais"]')) return;
        // CPF com máscara (o valor que veio mascarado da API fica como está até ser trocado)
        if (e.target.dataset.item === 'cpf' && !e.target.value.includes('*')) {
            const d = e.target.value.replace(/\D/g, '').slice(0, 11);
            e.target.value = d.replace(/^(\d{3})(\d)/, '$1.$2').replace(/^(\d{3})\.(\d{3})(\d)/, '$1.$2.$3').replace(/\.(\d{3})(\d{1,2})$/, '.$1-$2');
        }
        alterado();
    });
})();
