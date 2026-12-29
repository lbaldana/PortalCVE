// Busca de pessoa do formulário (campos de pessoa e Team Member): um componente para todos os campos.
// O <select> continua guardando o valor (option value = e-mail, data-nome = nome): o que é gravado não muda.
// Digitar direto no campo abre a busca já com o que foi digitado (sem clique extra). Mesmo endpoint de antes.
(function () {
    'use strict';

    const URL_PADRAO = '/FormularioSolicitacao/BuscarPessoas';
    const tecla = ev => ev.key && ev.key.length === 1 && !ev.ctrlKey && !ev.altKey && !ev.metaKey;

    function montar(sel, op) {
        op = op || {};
        if (!window.jQuery || !jQuery.fn.select2) return null;
        const $sel = jQuery(sel);
        $sel.select2({
            width: '100%', allowClear: true, placeholder: 'Buscar por nome ou e-mail', minimumInputLength: 2, selectOnClose: false,
            language: {
                inputTooShort: a => `Digite pelo menos ${a.minimum - a.input.length} caractere(s)`,
                searching: () => 'Buscando…', noResults: () => 'Nenhuma pessoa encontrada',
                errorLoading: () => 'Não foi possível buscar. Tente novamente.'
            },
            dropdownParent: op.dropdownParent || jQuery(sel.parentElement),   // a lista abre junto do campo
            ajax: {
                delay: 300,
                url: op.url || URL_PADRAO,
                data: p => ({ termo: p.term }),
                processResults: r => ({ results: ((r && r.data) || r || []).map(u => ({ id: u.email, text: `${u.name || u.nome} (${u.email})`, nome: u.name || u.nome })) })
            }
        }).on('select2:select', e => {
            const o = sel.selectedOptions[0];
            if (o) o.dataset.nome = e.params.data.nome;
            if (op.aoEscolher) op.aoEscolher(e);
        }).on('select2:clear', () => { if (op.aoLimpar) op.aoLimpar(); });

        const s2 = $sel.data('select2');
        // Tab com a lista aberta: fecha sem escolher e segue para o próximo campo (o Select2 escolheria o destacado)
        const dropdown = s2 && s2.$dropdown && s2.$dropdown[0];
        if (dropdown) {
            dropdown.addEventListener('keydown', ev => {
                if (ev.key !== 'Tab' || !s2.isOpen()) return;
                ev.preventDefault();
                ev.stopImmediatePropagation();
                $sel.select2('close');
                const caixaSel = s2.$selection && s2.$selection[0];
                const focaveis = Array.from(document.querySelectorAll('a[href], button, input, select, textarea, [tabindex]:not([tabindex="-1"])'))
                    .filter(e => !e.disabled && e.offsetParent !== null && !e.closest('.select2-dropdown') && !e.classList.contains('select2-hidden-accessible') || e === caixaSel);
                const i = focaveis.indexOf(caixaSel);
                const alvo = i >= 0 ? focaveis[i + (ev.shiftKey ? -1 : 1)] : null;
                if (alvo) alvo.focus(); else if (caixaSel) caixaSel.focus();
            }, true);
        }
        const caixa = s2 && s2.$selection && s2.$selection[0];
        if (caixa) {
            caixa.addEventListener('keydown', ev => {
                if (sel.disabled || !tecla(ev) || s2.isOpen()) return;
                ev.preventDefault();
                $sel.select2('open');
                const busca = s2.dropdown && s2.dropdown.$search && s2.dropdown.$search[0];
                if (!busca) return;
                busca.value = ev.key;
                busca.dispatchEvent(new Event('input', { bubbles: true }));
                busca.focus();
                // a abertura faz uma busca vazia logo depois: repete a busca com o texto atual
                setTimeout(() => busca.dispatchEvent(new Event('input', { bubbles: true })), 0);
            });
        }
        return $sel;
    }

    window.hubPessoa = { montar };
})();
