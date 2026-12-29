// Team Member (Related Details): grade de membros da solicitação. Membro ativo vê a solicitação; Read-Only só visualiza.
(function () {
    'use strict';

    const LISTA_PAPEL = 'TeamMemberPapelOportunidade', LISTA_SALES = 'TeamMemberPapelSalesCredit';
    const ACESSOS = ['Read-Only', 'Read/Write'];
    let papeis = [], papeisSales = [], somenteLeitura = false, secao = null;

    const util = () => window.hubFormUtil || {};
    const attr = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');

    async function opcoes(lista) {
        try {
            const r = await fetch(`/FormularioSolicitacao/Opcoes?nomeInterno=${encodeURIComponent(lista)}`, { headers: { Accept: 'application/json' } });
            const d = await r.json();
            return ((d && d.data) || []).map(o => o.opcao).filter(Boolean);
        } catch { return []; }
    }

    const lista = (itens, valor, vazio) => {
        const todas = valor && !itens.includes(valor) ? itens.concat(valor) : itens;
        return (vazio ? '<option value=""></option>' : '') + todas.map(o => `<option value="${attr(o)}"${o === valor ? ' selected' : ''}>${attr(o)}</option>`).join('');
    };

    function linha(m) {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td class="tm-pessoa"><select class="form-select" aria-label="Usuário"><option value=""></option></select></td>
            <td><select class="form-select tm-papel" aria-label="Papel na oportunidade">${lista(papeis, m.papelOportunidade || 'None')}</select></td>
            <td><input type="number" min="0" max="100" step="0.01" class="form-control text-end tm-part" aria-label="% de participação" value="${attr(m.participacaoPercentual)}"></td>
            <td><select class="form-select tm-sales" aria-label="Papel de sales credit">${lista(papeisSales, m.papelSalesCredit || 'None')}</select></td>
            <td><input type="number" min="0" max="100" step="0.01" class="form-control text-end tm-sc" aria-label="% de sales credit" value="${attr(m.salesCreditPercentual)}"></td>
            <td><select class="form-select tm-acesso" aria-label="Acesso à oportunidade">${lista(ACESSOS, m.acessoOportunidade || 'Read-Only')}</select></td>
            <td class="text-center"><input type="checkbox" class="form-check-input tm-admin" aria-label="Team Admin"${m.teamAdmin ? ' checked' : ''}></td>
            <td class="text-end"><button type="button" class="btn btn-sm btn-link text-danger tm-remover" aria-label="Remover membro"><i class="bi bi-trash"></i></button></td>`;
        tr.dataset.ativo = m.ativo === false ? '0' : '1';
        const sel = tr.querySelector('.tm-pessoa select');
        if (m.usuarioEmail) {
            const o = new Option(m.usuarioNome ? `${m.usuarioNome} (${m.usuarioEmail})` : m.usuarioEmail, m.usuarioEmail, true, true);
            o.dataset.nome = m.usuarioNome || '';
            sel.add(o);
        }
        // Mesma busca de pessoa dos demais campos (hub-pessoa.js)
        if (window.hubPessoa && window.jQuery) window.hubPessoa.montar(sel, { dropdownParent: jQuery(tr.querySelector('.tm-pessoa')), aoEscolher: () => conferirRepetido(sel) });
        if (somenteLeitura) tr.querySelectorAll('select, input, button').forEach(x => x.disabled = true);
        return tr;
    }

    const corpo = () => secao.querySelector('tbody');
    const linhas = () => Array.from(corpo().querySelectorAll('tr'));
    const marcar = () => { if (util().marcarAlterado) util().marcarAlterado(); };

    function conferirRepetido(sel) {
        const email = (sel.value || '').toLowerCase();
        if (!email) return;
        const repetido = linhas().some(tr => { const s = tr.querySelector('.tm-pessoa select'); return s !== sel && (s.value || '').toLowerCase() === email; });
        if (!repetido) return;
        sel.value = '';
        if (window.jQuery) jQuery(sel).trigger('change');
        if (window.Swal) Swal.fire({ icon: 'warning', text: 'Este usuário já está em Team Member: cada usuário tem um papel só.', confirmButtonText: 'OK' });
    }

    function montar() {
        secao.innerHTML = `<h3 class="bloco-t">Team Member</h3>
            <div class="table-responsive"><table class="table align-middle tabela-colecao mb-2"><thead><tr>
                <th>Usuário</th><th>Papel na oportunidade</th><th class="text-end">% participação</th><th>Papel de sales credit</th><th class="text-end">% sales credit</th><th>Acesso</th><th>Team Admin</th><th></th>
            </tr></thead><tbody></tbody></table></div>
            ${somenteLeitura ? '' : '<button type="button" class="btn btn-outline-primary btn-sm tm-add"><i class="bi bi-plus-lg"></i> Adicionar membro</button>'}`;
        secao.addEventListener('click', e => {
            if (e.target.closest('.tm-add')) { corpo().append(linha({})); marcar(); return; }
            const rm = e.target.closest('.tm-remover');
            if (rm) { rm.closest('tr').remove(); marcar(); }
        });
        secao.addEventListener('change', () => marcar());
    }

    async function carregar(o) {
        secao = document.querySelector('[data-team-member]');
        if (!secao) return;
        // depois do submit só o HUB altera a lista; com o status Pendente Engagement Team (aba1-et, 26/11), também o executivo
        somenteLeitura = document.body.classList.contains('modo-det')
            || (document.body.classList.contains('pos-submit') && !document.body.classList.contains('aba1-et') && !(window.hubForm || {}).podeEditarStatusBck);
        [papeis, papeisSales] = await Promise.all([opcoes(LISTA_PAPEL), opcoes(LISTA_SALES)]);
        montar();
        ((o && o.teamMembers) || []).forEach(m => corpo().append(linha(m)));
    }

    const numero = el => el.value === '' ? null : Number(el.value);

    document.addEventListener('hub:form-carregado', e => carregar(e.detail));
    document.addEventListener('hub:form-coletando', e => {
        if (!secao || somenteLeitura) return;
        e.detail.teamMembers = linhas().map(tr => {
            const sel = tr.querySelector('.tm-pessoa select'), op = sel.selectedOptions[0];
            return {
                usuarioEmail: sel.value || null, usuarioNome: op && op.value ? (op.dataset.nome || null) : null,
                papelOportunidade: tr.querySelector('.tm-papel').value || null, participacaoPercentual: numero(tr.querySelector('.tm-part')),
                papelSalesCredit: tr.querySelector('.tm-sales').value || null, salesCreditPercentual: numero(tr.querySelector('.tm-sc')),
                acessoOportunidade: tr.querySelector('.tm-acesso').value || null, teamAdmin: tr.querySelector('.tm-admin').checked, ativo: tr.dataset.ativo !== '0'
            };
        }).filter(m => m.usuarioEmail);
    });
})();
