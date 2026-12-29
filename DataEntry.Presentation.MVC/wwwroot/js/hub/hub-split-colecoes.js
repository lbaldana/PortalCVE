// Painel da split: coleções Cross Business Offering, External Subcontractor, Growth Platforms e Asset (lista de itens por split).
// Usa os eventos do hub-form.js: hub:split-aberta (monta as tabelas) e hub:split-salvando (põe as listas na split).
// Growth Platforms só com Includes Growth Platforms = Yes; Asset só com Are Assets Involved = Yes (a API exige pelo menos um item no submit).
// Rótulos e obrigatórios como no Júpiter (resposta da área de 17/11): Asset Name e Indirect Asset Services Amount; Growth Platforms Product,
// Percentage e Is this a Resell Deal? (Resell ou Not Resell; novo item já vem com Not Resell). Com Resell: Commission/Referral Deal (obrigatório, 24/11) e
// Total Resell Contract Duration (1 a 10 ou One-time, obrigatório); com Yes, o Fee; com No, o Total Resell Purchase Price. A API confere no submit.
(function () {
    'use strict';

    const MAX = 50;
    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.from((r || document).querySelectorAll(s));
    const util = () => window.hubFormUtil || {};
    const esc = v => String(v ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;');

    // Campos de cada item (contrato da MUD-55): nome JSON, rótulo, tipo (texto, numero, data, yesno), tamanho máximo e obrigatório no submit
    const COLECOES = {
        crossBusinessOffering: [['crossBusinessOfferingLevel1', 'CBO Level 1', 'texto', 255], ['crossBusinessOfferingLevel2', 'CBO Level 2', 'texto', 255],
            ['cboLevel2Percentage', 'CBO Level 2 %', 'percentual']],
        externalSubcontractor: [['externalSubcontractor', 'External Subcontractor', 'texto', 255], ['feesPaidToExternalSubcontractor', 'Fees Paid', 'numero']],
        growthPlatforms: [['growthPlatformsProduct', 'Growth Platforms Product', 'texto', 255, true], ['percentage', 'Percentage', 'percentual', 0, true],
            ['resellDeal', 'Is this a Resell Deal?', 'resell', 0, true], ['referralDeal', 'Is this a Commission/Referral Deal?', 'yesno'],
            ['referralFee', 'Commission/Referral Fee/Margin', 'numero'], ['totalResellContractDuration', 'Total Resell Contract Duration (Years)', 'duracao'],
            ['totalResellPurchasePrice', 'Total Resell Purchase Price', 'numero']],
        asset: [['assetName', 'Asset Name', 'texto', 255, true], ['indirectAssetServicesAmount', 'Indirect Asset Services Amount', 'numero', 0, true],
            ['directAssetServicesAmount', 'Direct Asset Services Amount', 'numero'], ['directAssetOperateAmount', 'Direct Asset Operate Amount', 'numero'],
            ['directAssetLicenseAmount', 'Direct Asset License Amount', 'numero'], ['assetLicenseStartDate', 'Asset License Start Date', 'data'],
            ['assetLicenseEndDate', 'Asset License End Date', 'data']]
    };
    // Valor inicial de um item novo (linha só com ele conta como vazia e é descartada)
    const NOVO = { growthPlatforms: { resellDeal: 'Not Resell' } };
    const RESELL = ['Not Resell', 'Resell'], DURACOES = ['1', '2', '3', '4', '5', '6', '7', '8', '9', '10', 'One-time'];
    // Lista com o valor gravado fora dela mantido como "(valor anterior)"
    const opcoes = (lista, valor) => '<option value=""></option>' + lista.map(o => `<option${valor === o ? ' selected' : ''}>${o}</option>`).join('')
        + (valor && !lista.includes(valor) ? `<option value="${esc(valor)}" selected>${esc(valor)} (valor anterior)</option>` : '');
    const DEPENDE = { growthPlatforms: 'split.includesGrowthPlatforms', asset: 'split.areAssetsInvolved' };
    let somenteLeitura = false;

    function entrada(campo, tipo, max, valor) {
        const dis = somenteLeitura ? ' disabled' : '';
        const base = `class="form-control form-control-sm" data-item="${campo}"${dis}`;
        if (tipo === 'yesno') return `<select class="form-select form-select-sm" data-item="${campo}"${dis}><option value=""></option>`
            + ['Yes', 'No'].map(o => `<option${valor === o ? ' selected' : ''}>${o}</option>`).join('') + '</select>';
        if (tipo === 'resell') return `<select class="form-select form-select-sm" data-item="${campo}"${dis}>`
            + opcoes(RESELL, /^yes$/i.test(valor || '') ? 'Resell' : /^no$/i.test(valor || '') ? 'Not Resell' : valor) + '</select>';
        if (tipo === 'duracao') return `<select class="form-select form-select-sm" data-item="${campo}"${dis}>${opcoes(DURACOES, valor)}</select>`;
        if (tipo === 'data') return `<input type="date" ${base} value="${esc(valor ? String(valor).substring(0, 10) : '')}">`;
        if (tipo === 'percentual') return `<input type="number" step="0.01" min="0" max="100" ${base} value="${valor ?? ''}">`;
        if (tipo === 'numero') return `<input type="text" inputmode="decimal" ${base} value="${esc(valor === null || valor === undefined ? '' : (util().formatarMoeda ? util().formatarMoeda(valor) : valor))}">`;
        return `<input type="text" maxlength="${max || 255}" ${base} value="${esc(valor)}">`;
    }

    function linha(nome, item) {
        return `<tr>${COLECOES[nome].map(([c, , t, m]) => `<td>${entrada(c, t, m, item[c])}</td>`).join('')}`
            + (somenteLeitura ? '' : `<td class="text-end col-acao"><button type="button" class="btn btn-sm btn-link text-danger" data-remover-item title="Remover"><i class="bi bi-trash"></i></button></td>`) + '</tr>';
    }

    function montar(sec, nome, itens) {
        const rot = sec.dataset.rotulo || nome;
        sec.innerHTML = `<h3 class="bloco-t">${esc(rot)}</h3>`
            + (nome === 'growthPlatforms' ? '<div class="form-text mb-1">Com Resell, informe Is this a Commission/Referral Deal? e o Total Resell Contract Duration (Years). Se Is this a Commission/Referral Deal? = Yes, informe o Commission/Referral Fee/Margin; se No, o Total Resell Purchase Price.</div>' : '')
            + `<div class="table-responsive"><table class="table table-sm align-middle mb-1 tabela-colecao">
            <thead><tr>${COLECOES[nome].map(([c, r, , , obrig]) => `<th>${esc(r)}${obrig ? ' <span class="req">*</span>' : OBRIGATORIO_COM_RESELL.includes(c) ? ' <span class="req" title="Obrigatório com Resell">*</span>' : ''}</th>`).join('')}${somenteLeitura ? '' : '<th class="col-acao"></th>'}</tr></thead>
            <tbody>${(itens || []).map(i => linha(nome, i)).join('')}</tbody></table></div>`
            + (somenteLeitura ? '' : `<button type="button" class="btn btn-sm btn-outline-primary" data-incluir-item><i class="bi bi-plus-lg"></i> Incluir</button>`)
            + `<div class="msg-colecao form-text"></div>`;
        if (nome === 'growthPlatforms') $$('tbody tr', sec).forEach(aplicarResell);
    }

    // Growth Platforms: obrigatórios no submit só com Resell (asterisco no cabeçalho)
    const OBRIGATORIO_COM_RESELL = ['referralDeal', 'totalResellContractDuration'];
    // Growth Platforms: o que não se aplica à resposta fica desabilitado (o valor digitado fica guardado)
    function aplicarResell(tr) {
        const v = c => (($(`[data-item="${c}"]`, tr) || {}).value || '').trim();
        const resell = v('resellDeal') === 'Resell', deal = v('referralDeal');
        const livre = { referralDeal: resell, totalResellContractDuration: resell, referralFee: resell && deal === 'Yes', totalResellPurchasePrice: resell && deal === 'No' };
        Object.entries(livre).forEach(([c, on]) => { const el = $(`[data-item="${c}"]`, tr); if (el) el.disabled = somenteLeitura || !on; });
    }

    function ler(sec, nome) {
        return $$('tbody tr', sec).map(tr => {
            const o = {};
            COLECOES[nome].forEach(([c, , t]) => {
                const el = $(`[data-item="${c}"]`, tr);
                const v = el ? el.value.trim() : '';
                if (!v) { o[c] = null; return; }
                o[c] = t === 'numero' ? (util().paraNumero ? util().paraNumero(v) : Number(v)) : t === 'percentual' ? Number(v) : v;
            });
            return o;
        }).filter(o => Object.entries(o).some(([c, v]) => v !== null && v !== (NOVO[nome] || {})[c]));
    }

    function aplicarDependencias(drawer) {
        Object.entries(DEPENDE).forEach(([nome, campo]) => {
            const sec = $(`[data-colecao="${nome}"]`, drawer), sel = $(`[data-campo="${campo}"]`);
            if (sec && sel) sec.classList.toggle('d-none', !/^yes$/i.test((sel.value || '').trim()));
        });
    }

    document.addEventListener('hub:split-aberta', e => {
        const drawer = $('#drawer');
        if (!drawer) return;
        somenteLeitura = !!(e.detail && e.detail.somenteLeitura);
        const split = (e.detail && e.detail.split) || {};
        Object.keys(COLECOES).forEach(nome => { const sec = $(`[data-colecao="${nome}"]`, drawer); if (sec) montar(sec, nome, split[nome] || []); });
        aplicarDependencias(drawer);
    });

    document.addEventListener('hub:split-salvando', e => {
        const drawer = $('#drawer');
        if (!drawer || !e.detail) return;
        const s = e.detail.split;
        for (const nome of Object.keys(COLECOES)) {
            const sec = $(`[data-colecao="${nome}"]`, drawer);
            if (!sec) continue;
            const itens = ler(sec, nome);
            if (itens.length > MAX) { $('.msg-colecao', sec).textContent = `Informe no máximo ${MAX} itens.`; e.preventDefault(); return; }
            s[nome] = sec.classList.contains('d-none') ? [] : itens;
        }
    });

    document.addEventListener('click', e => {
        const drawer = e.target.closest('#drawer');
        if (!drawer) return;
        const inc = e.target.closest('[data-incluir-item]'), rem = e.target.closest('[data-remover-item]');
        if (inc) {
            const sec = inc.closest('[data-colecao]'), nome = sec.dataset.colecao;
            if ($$('tbody tr', sec).length >= MAX) { $('.msg-colecao', sec).textContent = `Informe no máximo ${MAX} itens.`; return; }
            $('tbody', sec).insertAdjacentHTML('beforeend', linha(nome, Object.assign({}, NOVO[nome])));
            if (nome === 'growthPlatforms') aplicarResell($('tbody tr:last-child', sec));
            if (util().marcarAlterado) util().marcarAlterado();
        }
        if (rem) { rem.closest('tr').remove(); if (util().marcarAlterado) util().marcarAlterado(); }
    });

    document.addEventListener('change', e => {
        const tr = e.target.closest && e.target.closest('#drawer [data-colecao="growthPlatforms"] tbody tr');
        if (tr && e.target.matches('[data-item="resellDeal"], [data-item="referralDeal"]')) aplicarResell(tr);
    });

    // Trocar a resposta para No com itens na lista: confirma a remoção; desistindo, volta para Yes
    document.addEventListener('change', async e => {
        const drawer = e.target.closest('#drawer');
        if (!drawer || !e.target.matches('[data-campo="split.includesGrowthPlatforms"], [data-campo="split.areAssetsInvolved"]')) return;
        const nome = Object.keys(DEPENDE).find(n => DEPENDE[n] === e.target.dataset.campo);
        const sec = $(`[data-colecao="${nome}"]`, drawer);
        if (sec && !/^yes$/i.test(e.target.value || '') && ler(sec, nome).length) {
            const ok = util().confirmar ? await util().confirmar('Os itens da lista serão removidos ao salvar a split. Continuar?', 'Remover') : true;
            if (!ok) { e.target.value = 'Yes'; e.target.dispatchEvent(new Event('change', { bubbles: true })); return; }
            $('tbody', sec).innerHTML = '';
        }
        aplicarDependencias(drawer);
    });
})();
