/* ==========================================================================================
   Solicitação de oportunidade (fluxo HUB)
   Dados para Oportunidade (Dados Gerais, Basic Information, Split Information, Opportunity
   Details, Related Details) → KYC - BCK → Independência → Risco - DRMS → Orçamento - PAF.
   A tela aplica as regras para orientar o usuário; a API revalida tudo ao salvar.
   ========================================================================================== */
(function () {
    'use strict';

    const app = document.getElementById('oprApp');
    if (!app) return;

    const ID = parseInt(app.dataset.id, 10);

    // ------------------------------------------------------------------ constantes
    const STEP = { DadosGerais: 1, Basic: 2, Split: 3, Details: 4, Related: 5, Kyc: 6, Indep: 7, Risk: 8, Budget: 9 };
    const DRMS_STEPS = [STEP.Kyc, STEP.Indep, STEP.Risk];
    const MAIN_TABS = [
        { label: 'Dados para Oportunidade', steps: [1, 2, 3, 4, 5] },
        { label: 'KYC - BCK', steps: [6] },
        { label: 'Independência', steps: [7] },
        { label: 'Risco - DRMS', steps: [8] },
        { label: 'Orçamento - PAF', steps: [9] }
    ];
    const DOC = { CPF: 1, CNPJ: 2, NIF: 3 };
    const LOOKUP = { NaoConsultado: 0, Localizado: 1, NaoLocalizado: 2, DocumentoInvalido: 3, Indisponivel: 4, TempoExcedido: 5, ErroIntegracao: 6 };
    const CONFIRM = { Pendente: 0, Confirmado: 1, AtualizacaoSolicitada: 2, NovoCadastroSolicitado: 3 };
    const CONFIRM_ACTION = { Confirm: 1, RequestUpdate: 2, RequestNewRegistration: 3 };
    const CLOSED_STAGES = [8, 9, 10, 11];
    const COMPETITOR_STAGES = [8, 9];
    const OPP_TYPE = { New: 1, Renew: 2, Expand: 3 };
    const NONE_CONDITION = 99;
    const RISK_OPTIONS = [{ value: 1, text: 'Normal' }, { value: 2, text: 'Maior que o normal' }, { value: 3, text: 'Muito maior que o normal' }];
    const MAX_FILE = 10 * 1024 * 1024;
    const FILE_EXT = ['.pdf', '.jpg', '.jpeg', '.png'];
    const MAX_YEARS = 30;

    // ------------------------------------------------------------------ estado
    const S = {
        view: null,
        req: null,
        current: STEP.DadosGerais,
        dirty: new Set(),
        busy: false,
        lookupBusy: false,
        lookupError: null,
        lookups: new Map(),
        lookupPromises: new Map(),
        people: new Map(),
        split: { index: -1, data: null },
        initialized: false
    };

    // ------------------------------------------------------------------ utilitários
    const qs = (sel, root) => (root || document).querySelector(sel);
    const qsa = (sel, root) => Array.from((root || document).querySelectorAll(sel));
    const clone = (o) => (o == null ? o : JSON.parse(JSON.stringify(o)));
    const isEmpty = (v) => v === null || v === undefined || (typeof v === 'string' && v.trim() === '') || (Array.isArray(v) && v.length === 0);
    const esc = (v) => String(v ?? '').replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

    function debounce(fn, ms) {
        let t;
        return function (...args) { clearTimeout(t); t = setTimeout(() => fn.apply(this, args), ms); };
    }

    function pathTokens(path) {
        return path.replace(/\[(\d+)\]/g, '.$1').split('.').filter(Boolean);
    }

    function getPath(obj, path) {
        return pathTokens(path).reduce((o, k) => (o == null ? undefined : o[k]), obj);
    }

    function setPath(obj, path, value) {
        const tokens = pathTokens(path);
        let o = obj;
        for (let i = 0; i < tokens.length - 1; i++) {
            const k = tokens[i];
            if (o[k] == null) o[k] = /^\d+$/.test(tokens[i + 1]) ? [] : {};
            o = o[k];
        }
        o[tokens[tokens.length - 1]] = value;
    }

    /** basicInfo.stage → BasicInfo.Stage ; splits[0].l1Code → Splits[0].L1Code (chave de erro da API). */
    function errorKey(path) {
        return path.split('.').map((seg) => seg.charAt(0).toUpperCase() + seg.slice(1)).join('.');
    }

    /** BasicInfo.OpportunityName → basicInfo.opportunityName */
    function camelPath(key) {
        return key.split('.').map((seg) => seg.charAt(0).toLowerCase() + seg.slice(1)).join('.');
    }

    function fmtDecimal(v, digits) {
        if (v === null || v === undefined || v === '' || isNaN(v)) return '';
        const d = digits === undefined ? 2 : digits;
        return Number(v).toLocaleString('pt-BR', { minimumFractionDigits: d, maximumFractionDigits: d });
    }

    function parseDecimal(s) {
        if (s === null || s === undefined) return null;
        const t = String(s).trim();
        if (t === '') return null;
        const n = parseFloat(t.replace(/\./g, '').replace(',', '.'));
        return isNaN(n) ? null : Math.round(n * 100) / 100;
    }

    function dateInput(v) {
        return v ? String(v).substring(0, 10) : '';
    }

    function fmtDate(v) {
        if (!v) return '';
        const [y, m, d] = String(v).substring(0, 10).split('-');
        return `${d}/${m}/${y}`;
    }

    function fmtDateTime(v) {
        if (!v) return '';
        const s = String(v);
        const d = new Date(/[zZ]|[+-]\d\d:\d\d$/.test(s) ? s : s + 'Z');
        return d.toLocaleDateString('pt-BR') + ' ' + d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
    }

    function fmtSize(bytes) {
        if (!bytes) return '';
        return bytes >= 1048576 ? (bytes / 1048576).toFixed(1).replace('.', ',') + ' MB' : Math.ceil(bytes / 1024) + ' KB';
    }

    function personLabel(id) {
        if (!id) return '';
        const p = S.people.get(id);
        return p ? p.name : `Usuário #${id}`;
    }

    function toast(icon, text) {
        if (!window.Swal) return;
        Swal.fire({ toast: true, position: 'top-end', icon, title: text, showConfirmButton: false, timer: 3500, timerProgressBar: true });
    }

    async function confirmDialog(text, title) {
        if (!window.Swal) return window.confirm(text);
        const r = await Swal.fire({ title: title || 'Confirmação', text, icon: 'question', showCancelButton: true, confirmButtonText: 'Confirmar', cancelButtonText: 'Cancelar', confirmButtonColor: '#26890d' });
        return r.isConfirmed;
    }

    function errorDialog(text) {
        if (window.Swal) Swal.fire({ icon: 'error', title: 'Atenção', text });
        else window.alert(text);
    }

    // ------------------------------------------------------------------ documentos
    function normDoc(type, value) {
        if (!value) return '';
        if (type === DOC.CPF) return String(value).replace(/\D/g, '');
        if (type === DOC.CNPJ) return S.view?.allowAlphanumericCnpj
            ? String(value).replace(/[^a-zA-Z0-9]/g, '').toUpperCase()
            : String(value).replace(/\D/g, '');
        return String(value).trim().toUpperCase();
    }

    function validCpf(c) {
        if (!/^\d{11}$/.test(c) || /^(\d)\1+$/.test(c)) return false;
        const dv = (len) => {
            let sum = 0;
            for (let i = 0; i < len; i++) sum += Number(c[i]) * (len + 1 - i);
            const r = (sum * 10) % 11;
            return r === 10 ? 0 : r;
        };
        return dv(9) === Number(c[9]) && dv(10) === Number(c[10]);
    }

    function validCnpj(c) {
        if (!/^[A-Z0-9]{12}\d{2}$/.test(c) || /^(.)\1+$/.test(c)) return false;
        if (!S.view?.allowAlphanumericCnpj && !/^\d{14}$/.test(c)) return false;
        const val = (ch) => ch.charCodeAt(0) - 48;
        const dv = (base, w) => {
            let sum = 0;
            for (let i = 0; i < w.length; i++) sum += val(base[i]) * w[i];
            const r = sum % 11;
            return r < 2 ? 0 : 11 - r;
        };
        const w1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        const w2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        const d1 = dv(c, w1);
        const d2 = dv(c.substring(0, 12) + d1, w2);
        return Number(c[12]) === d1 && Number(c[13]) === d2;
    }

    /** null = válido; string = mensagem. */
    function docError(type, value) {
        if (!type) return 'Selecione o tipo de documento.';
        const n = normDoc(type, value);
        if (!n) return 'Informe o número do documento.';
        if (type === DOC.CPF) return n.length !== 11 ? 'CPF deve conter 11 dígitos.' : (validCpf(n) ? null : 'CPF inválido.');
        if (type === DOC.CNPJ) return n.length !== 14 ? 'CNPJ deve conter 14 caracteres.' : (validCnpj(n) ? null : 'CNPJ inválido.');
        if (n.length > 30) return 'NIF deve ter no máximo 30 caracteres.';
        if (!/^[A-Z0-9\-./ ]+$/.test(n)) return 'NIF contém caracteres inválidos.';
        return null;
    }

    function docComplete(type, value) {
        const n = normDoc(type, value);
        return (type === DOC.CPF && n.length === 11) || (type === DOC.CNPJ && n.length === 14) || (type === DOC.NIF && n.length > 0);
    }

    function fmtDoc(type, value) {
        const n = normDoc(type, value);
        if (type === DOC.CPF && n.length === 11) return n.replace(/^(\d{3})(\d{3})(\d{3})(\d{2})$/, '$1.$2.$3-$4');
        if (type === DOC.CNPJ && n.length === 14) return n.replace(/^(.{2})(.{3})(.{3})(.{4})(.{2})$/, '$1.$2.$3/$4-$5');
        return value || '';
    }

    function applyDocMask(input, type) {
        if (!window.jQuery || !jQuery.fn.mask) return;
        const $el = jQuery(input);
        $el.unmask();
        input.removeAttribute('maxlength');
        if (type === DOC.CPF) {
            $el.mask('000.000.000-00');
        } else if (type === DOC.CNPJ) {
            if (S.view?.allowAlphanumericCnpj) {
                // CNPJ alfanumérico: letras exibidas em maiúsculas via CSS; normalização em normDoc/servidor.
                $el.mask('AA.AAA.AAA/AAAA-00', { translation: { A: { pattern: /[A-Za-z0-9]/ } } });
            } else {
                $el.mask('00.000.000/0000-00');
            }
        } else {
            input.setAttribute('maxlength', '30');
        }
    }

    // ------------------------------------------------------------------ comunicação
    function antiForgery() {
        return qs('input[name="__RequestVerificationToken"]', app)?.value || '';
    }

    async function call(method, action, opts) {
        const o = opts || {};
        const url = new URL('/OpportunityRequest/' + action, window.location.origin);
        Object.entries(o.query || {}).forEach(([k, v]) => { if (v !== undefined && v !== null) url.searchParams.set(k, v); });

        const headers = { 'X-Requested-With': 'XMLHttpRequest' };
        let body;
        if (method !== 'GET') headers.RequestVerificationToken = antiForgery();
        if (o.form) body = o.form;
        else if (o.body !== undefined) { headers['Content-Type'] = 'application/json'; body = JSON.stringify(o.body); }

        let res;
        try {
            res = await fetch(url, { method, headers, body, credentials: 'same-origin' });
        } catch (e) {
            throw new Error('Falha de comunicação com o servidor. Verifique sua conexão e tente novamente.');
        }

        const text = await res.text();
        let data = null;
        try { data = text ? JSON.parse(text) : null; } catch (e) { data = null; }

        if (res.status === 401 && data && data.redirect) {
            window.location.href = data.redirect;
            throw new Error('Sessão expirada.');
        }
        if (res.status === 403) throw new Error('Você não tem permissão para esta ação.');
        if (!res.ok) throw new Error((data && (data.message || data.title)) || `Erro ${res.status} ao processar a solicitação.`);
        return data;
    }

    // ------------------------------------------------------------------ listas (lookup)
    function lookupKey(category, parent) {
        return `${category}|${parent || ''}`;
    }

    async function ensureLookup(category, parent) {
        const key = lookupKey(category, parent);
        if (S.lookups.has(key)) return S.lookups.get(key);
        if (S.lookupPromises.has(key)) return S.lookupPromises.get(key);

        const p = call('GET', 'Lookups', { query: { category, parentCode: parent || '' } })
            .then((items) => { S.lookups.set(key, items || []); return items || []; })
            .catch(() => { S.lookups.set(key, []); return []; })
            .finally(() => S.lookupPromises.delete(key));
        S.lookupPromises.set(key, p);
        return p;
    }

    function lookupText(category, code, parent) {
        if (!code) return '';
        const lists = [S.lookups.get(lookupKey(category, parent)), S.lookups.get(lookupKey(category, ''))];
        for (const list of lists) {
            const item = (list || []).find((i) => String(i.code).toLowerCase() === String(code).toLowerCase());
            if (item) return item.description;
        }
        return code;
    }

    function fillOptions(select, options, value, placeholder) {
        const current = value === null || value === undefined ? '' : String(value);
        const html = [`<option value="">${esc(placeholder || 'Selecione...')}</option>`];
        let found = current === '';
        options.forEach((o) => {
            const v = String(o.value);
            if (v === current) found = true;
            html.push(`<option value="${esc(v)}"${o.disabled ? ' disabled' : ''}>${esc(o.text)}</option>`);
        });
        if (!found) html.push(`<option value="${esc(current)}">${esc(current)} (indisponível)</option>`);
        select.innerHTML = html.join('');
        select.value = current;
    }

    async function fillLookupSelect(select, value, parent) {
        const category = select.dataset.lookup;
        const needsParent = select.dataset.lookupParent || select.dataset.splitParent;
        if (needsParent && !parent) {
            fillOptions(select, [], value, needsParent === 'stage' ? 'Selecione...' : 'Selecione o nível anterior');
            return;
        }
        const items = await ensureLookup(category, parent);
        fillOptions(select, items.map((i) => ({ value: i.code, text: i.description })), value,
            items.length ? 'Selecione...' : 'Sem opções cadastradas');
    }

    async function fillLookupsIn(root) {
        const selects = qsa('select[data-lookup][data-path]', root);
        await Promise.all(selects.map((sel) => {
            const parent = sel.dataset.lookupParent === 'stage' ? (S.req.basicInfo.stage ? String(S.req.basicInfo.stage) : '') : null;
            return fillLookupSelect(sel, getPath(S.req, sel.dataset.path), parent);
        }));
    }

    // ------------------------------------------------------------------ leitura/escrita de campos
    function readEl(el) {
        const type = el.dataset.type;
        if (type === 'checkbox') return el.checked;
        const v = el.value;

        // Documento: estado sempre sem máscara (a máscara é só visual).
        const path = el.dataset.path || '';
        if (path === 'documentNumber') return normDoc(S.req.documentTypeId, v) || null;
        const kycDoc = /^kycAdditionalClients\[(\d+)\]\.documentNumber$/.exec(path);
        if (kycDoc) return normDoc((S.req.kycAdditionalClients[parseInt(kycDoc[1], 10)] || {}).documentTypeId, v) || null;

        switch (type) {
            case 'int': return v === '' ? null : parseInt(v, 10);
            case 'decimal': return parseDecimal(v);
            case 'bool': return v === '' ? null : v === 'true';
            case 'date': return v || null;
            default: return v === '' ? null : v;
        }
    }

    function writeEl(el, value) {
        const type = el.dataset.type;
        if (el.type === 'radio') { el.checked = value !== null && value !== undefined && String(value) === el.value; return; }
        if (type === 'checkbox') { el.checked = !!value; return; }
        if (type === 'decimal') { if (document.activeElement !== el) el.value = fmtDecimal(value); return; }
        if (type === 'date') { el.value = dateInput(value); return; }
        if (el.dataset.path === 'documentNumber') { el.value = fmtDoc(S.req.documentTypeId, value); return; }
        if (el.tagName === 'SELECT') {
            const v = value === null || value === undefined ? '' : String(value);
            if (v && !qsa('option', el).some((o) => o.value === v)) {
                const opt = document.createElement('option');
                opt.value = v; opt.textContent = v;
                el.appendChild(opt);
            }
            el.value = v;
            return;
        }
        el.value = value === null || value === undefined ? '' : value;
    }

    const boundSelector = 'input[data-path], select[data-path], textarea[data-path]';

    function writeAll(root) {
        qsa(boundSelector, root || app).forEach((el) => writeEl(el, getPath(S.req, el.dataset.path)));
        qsa('textarea.opr-counted', root || app).forEach(updateCounter);
    }

    function stepOf(el) {
        const sec = el.closest('[data-step]');
        return sec ? parseInt(sec.dataset.step, 10) : S.current;
    }

    function markDirty(step) {
        S.dirty.add(step || S.current);
    }

    function updateCounter(ta) {
        let c = ta.nextElementSibling;
        if (!c || !c.classList.contains('opr-counter')) {
            c = document.createElement('div');
            c.className = 'opr-counter';
            ta.after(c);
        }
        c.textContent = `${(ta.value || '').length} / ${ta.getAttribute('maxlength')}`;
    }

    // ------------------------------------------------------------------ componente: pessoa
    function mountPerson(box, accessor) {
        box.innerHTML =
            '<div class="opr-person-box">' +
            '<span class="opr-avatar"><i class="bi bi-person"></i></span>' +
            '<div class="opr-person-field">' +
            '<input type="text" class="form-control form-control-sm" placeholder="Buscar por nome ou e-mail" autocomplete="off" />' +
            '<div class="opr-person-results"></div>' +
            '</div>' +
            '<button type="button" class="btn btn-sm btn-link text-secondary opr-person-clear" title="Remover"><i class="bi bi-x-lg"></i></button>' +
            '</div>' +
            '<div class="opr-person-meta"></div>';

        const input = qs('input', box);
        const results = qs('.opr-person-results', box);
        const meta = qs('.opr-person-meta', box);
        const clear = qs('.opr-person-clear', box);
        let items = [];
        let active = -1;
        let seq = 0;

        function refresh() {
            const id = accessor.get();
            const p = id ? S.people.get(id) : null;
            input.value = id ? (p ? p.name : `Usuário #${id}`) : '';
            meta.innerHTML = p ? `${esc(p.name)} | ${esc(p.email)}${p.isActive ? '' : ' <span class="text-danger">(inativo)</span>'}` : '';
            clear.classList.toggle('invisible', !id || input.disabled);
        }

        function close() {
            results.classList.remove('show');
            results.innerHTML = '';
            items = [];
            active = -1;
        }

        function select(p) {
            S.people.set(p.userId, p);
            accessor.set(p.userId);
            close();
            refresh();
            box.classList.remove('opr-invalid');
        }

        function renderResults(msg) {
            if (msg) { results.innerHTML = `<div class="opr-person-empty">${esc(msg)}</div>`; results.classList.add('show'); return; }
            results.innerHTML = items.map((p, i) =>
                `<button type="button" class="opr-person-item${i === active ? ' active' : ''}" data-i="${i}"><strong>${esc(p.name)}</strong><small>${esc(p.email)}</small></button>`).join('');
            results.classList.add('show');
        }

        const search = debounce(async (term) => {
            const my = ++seq;
            if (term.length < 3) { items = []; renderResults('Digite ao menos 3 caracteres.'); return; }
            renderResults('Buscando...');
            try {
                const found = await call('GET', 'People', { query: { term } });
                if (my !== seq) return;
                items = found || [];
                active = items.length ? 0 : -1;
                if (!items.length) renderResults('Nenhuma pessoa ativa encontrada.');
                else renderResults();
            } catch (e) {
                if (my === seq) renderResults(e.message);
            }
        }, 300);

        input.addEventListener('input', () => search(input.value.trim()));
        input.addEventListener('focus', () => { if (input.value && accessor.get()) input.select(); });
        input.addEventListener('keydown', (e) => {
            if (!results.classList.contains('show') || !items.length) return;
            if (e.key === 'ArrowDown') { active = Math.min(items.length - 1, active + 1); renderResults(); e.preventDefault(); }
            else if (e.key === 'ArrowUp') { active = Math.max(0, active - 1); renderResults(); e.preventDefault(); }
            else if (e.key === 'Enter') { if (active >= 0) select(items[active]); e.preventDefault(); }
            else if (e.key === 'Escape') { close(); refresh(); }
        });
        // Sem texto livre: ao sair sem selecionar, volta para a pessoa selecionada.
        input.addEventListener('blur', () => setTimeout(() => { close(); refresh(); }, 200));
        results.addEventListener('mousedown', (e) => {
            const b = e.target.closest('.opr-person-item');
            if (b) { e.preventDefault(); select(items[parseInt(b.dataset.i, 10)]); }
        });
        clear.addEventListener('click', () => { accessor.set(null); refresh(); });

        box._opr = {
            refresh,
            setDisabled(disabled) {
                input.disabled = !!disabled;
                box.classList.toggle('opr-disabled', !!disabled);
                refresh();
            }
        };
        refresh();
    }

    function mountPeopleIn(root) {
        qsa('.opr-person[data-path]', root).forEach((box) => {
            if (box._opr) { box._opr.refresh(); return; }
            const path = box.dataset.path;
            mountPerson(box, {
                get: () => getPath(S.req, path),
                set: (v) => {
                    const before = getPath(S.req, path);
                    if (before === v) return;
                    setPath(S.req, path, v);
                    markDirty(stepOf(box));
                    clearFieldError(box);
                    onChanged(path, v, before);
                }
            });
        });
    }

    // ------------------------------------------------------------------ componente: seleção múltipla
    async function renderMulti(box) {
        const path = box.dataset.path;
        const category = box.dataset.lookup;
        const items = await ensureLookup(category);
        const selected = getPath(S.req, path) || [];
        const disabled = box.classList.contains('opr-disabled');

        const chips = selected.map((code) =>
            `<span class="opr-chip">${esc(lookupText(category, code))}${disabled ? '' : `<button type="button" data-remove="${esc(code)}" title="Remover">&times;</button>`}</span>`).join('');
        const available = items.filter((i) => !selected.some((c) => String(c).toLowerCase() === String(i.code).toLowerCase()));

        box.innerHTML =
            `<div class="opr-chips">${chips || '<span class="text-muted small">Nenhuma opção selecionada</span>'}</div>` +
            `<select class="form-select form-select-sm mt-1"${disabled ? ' disabled' : ''}>` +
            `<option value="">${items.length ? 'Adicionar...' : 'Sem opções cadastradas'}</option>` +
            available.map((i) => `<option value="${esc(i.code)}">${esc(i.description)}</option>`).join('') +
            '</select>';

        qs('select', box).addEventListener('change', (e) => {
            if (!e.target.value) return;
            const list = (getPath(S.req, path) || []).slice();
            list.push(e.target.value);
            setPath(S.req, path, list);
            markDirty(stepOf(box));
            clearFieldError(box);
            renderMulti(box);
            applyRules();
        });
        qsa('[data-remove]', box).forEach((b) => b.addEventListener('click', () => {
            const code = b.dataset.remove;
            setPath(S.req, path, (getPath(S.req, path) || []).filter((c) => c !== code));
            markDirty(stepOf(box));
            renderMulti(box);
            applyRules();
        }));
    }

    // ------------------------------------------------------------------ componente: anexo
    function attachmentOf(typeId) {
        return (S.view.attachments || []).find((a) => a.attachmentType === typeId);
    }

    function uploadRequired(box) {
        if (box.hasAttribute('data-required')) return true;
        if (box.dataset.requiredWhen === 'pmr') return finalRisk() >= 2;
        return false;
    }

    function renderUpload(box) {
        const typeId = parseInt(box.dataset.typeId, 10);
        const att = attachmentOf(typeId);
        box.dataset.field = 'Attachments.' + box.dataset.name;
        const req = uploadRequired(box) ? ' <span class="text-danger">*</span>' : '';
        const label = `<div class="form-label mb-1">${esc(box.dataset.label)}${req}</div>`;

        if (att) {
            const by = att.uploadedByUserId ? personLabel(att.uploadedByUserId) : '';
            box.innerHTML = label +
                '<div class="opr-file">' +
                `<i class="bi ${att.contentType === 'application/pdf' ? 'bi-file-earmark-pdf' : 'bi-file-earmark-image'} fs-4"></i>` +
                `<div class="flex-grow-1 text-truncate"><div class="text-truncate" title="${esc(att.fileName)}">${esc(att.fileName)}</div>` +
                `<small class="text-muted">${fmtSize(att.sizeBytes)}${att.uploadedAt ? ' · ' + fmtDateTime(att.uploadedAt) : ''}${by ? ' · ' + esc(by) : ''}</small></div>` +
                `<a class="btn btn-sm btn-outline-secondary" href="/OpportunityRequest/DownloadAttachment?id=${ID}&type=${typeId}" title="Baixar"><i class="bi bi-download"></i></a>` +
                '<button type="button" class="btn btn-sm btn-outline-danger" data-act="remove" title="Remover"><i class="bi bi-trash"></i></button>' +
                '</div>';
            qs('[data-act="remove"]', box).addEventListener('click', () => removeAttachment(box, typeId));
            return;
        }

        box.innerHTML = label +
            '<label class="opr-drop">' +
            '<input type="file" accept=".pdf,.jpg,.jpeg,.png" hidden />' +
            '<i class="bi bi-paperclip"></i>' +
            '<span>Clique para anexar ou arraste o arquivo aqui<br><small class="text-muted">Formatos aceitos: PDF, JPG, PNG (máx. 10 MB)</small></span>' +
            '</label>';

        const drop = qs('.opr-drop', box);
        const input = qs('input[type=file]', box);
        input.addEventListener('change', () => { if (input.files[0]) uploadAttachment(box, typeId, input.files[0]); });
        drop.addEventListener('dragover', (e) => { e.preventDefault(); drop.classList.add('over'); });
        drop.addEventListener('dragleave', () => drop.classList.remove('over'));
        drop.addEventListener('drop', (e) => {
            e.preventDefault();
            drop.classList.remove('over');
            if (e.dataTransfer.files[0]) uploadAttachment(box, typeId, e.dataTransfer.files[0]);
        });
    }

    async function uploadAttachment(box, typeId, file) {
        const ext = (file.name.match(/\.[^.]+$/) || [''])[0].toLowerCase();
        if (!FILE_EXT.includes(ext)) { errorDialog('Formato não aceito. Envie PDF, JPG ou PNG.'); renderUpload(box); return; }
        if (file.size > MAX_FILE) { errorDialog('O arquivo excede o limite de 10 MB.'); renderUpload(box); return; }

        box.innerHTML = `<div class="form-label mb-1">${esc(box.dataset.label)}</div><div class="opr-file"><span class="spinner-border spinner-border-sm text-success"></span><span>Enviando ${esc(file.name)}...</span></div>`;
        const form = new FormData();
        form.append('file', file);
        try {
            const res = await call('POST', 'UploadAttachment', { query: { id: ID, type: typeId }, form });
            if (!res || !res.success) { errorDialog((res && res.message) || 'Não foi possível anexar o arquivo.'); }
            else {
                S.view.attachments = (S.view.attachments || []).filter((a) => a.attachmentType !== typeId).concat([res.attachment]);
                box.classList.remove('opr-invalid');
                qsa('.opr-feedback', box.parentElement).forEach((f) => f.remove());
                toast('success', res.message || 'Arquivo anexado.');
            }
        } catch (e) {
            errorDialog(e.message);
        }
        renderUpload(box);
    }

    async function removeAttachment(box, typeId) {
        if (!(await confirmDialog(`Remover o anexo "${box.dataset.label}"?`))) return;
        try {
            const res = await call('POST', 'DeleteAttachment', { query: { id: ID, type: typeId } });
            if (!res || !res.success) { errorDialog((res && res.message) || 'Não foi possível remover o anexo.'); return; }
            S.view.attachments = (S.view.attachments || []).filter((a) => a.attachmentType !== typeId);
            renderUpload(box);
            toast('success', 'Anexo removido.');
        } catch (e) {
            errorDialog(e.message);
        }
    }

    // ------------------------------------------------------------------ abas
    function stepState(step) {
        return (S.view.steps || []).find((s) => s.step === step);
    }

    function applicable(step) {
        // Reflete na hora a resposta do DRMS, mesmo antes de salvar.
        if (DRMS_STEPS.includes(step)) return S.req.usesExistingDrms !== true;
        return true;
    }

    function canOpen(step) {
        const st = stepState(step);
        return !!st && applicable(step) && (st.canOpen || step === STEP.DadosGerais);
    }

    function renderTabs() {
        const main = qs('#oprMainTabs');
        main.innerHTML = MAIN_TABS.map((t, i) => {
            const states = t.steps.map(stepState).filter(Boolean);
            const isApplicable = t.steps.some(applicable);
            const completed = states.length && states.every((s) => s.completed);
            const open = t.steps.some(canOpen);
            const active = t.steps.includes(S.current);
            const cls = ['opr-main-tab', active ? 'active' : '', completed ? 'completed' : '', !isApplicable ? 'na' : '', !open && !active ? 'locked' : ''].join(' ');
            const badge = !isApplicable ? '<span class="opr-na-badge" title="Não aplicável: será utilizado um DRMS existente.">N/A – DRMS existente</span>' : '';
            return `<li class="${cls}" data-tab="${i}"><span class="opr-num">${completed ? '<i class="bi bi-check"></i>' : i + 1}</span>${esc(t.label)}${badge}</li>`;
        }).join('');

        qsa('li', main).forEach((li) => li.addEventListener('click', () => {
            const tab = MAIN_TABS[parseInt(li.dataset.tab, 10)];
            if (!tab.steps.some(applicable)) { toast('info', 'Etapa não aplicável: será utilizado um DRMS existente.'); return; }
            let target = tab.steps[0];
            if (tab.steps.length > 1) {
                const openable = tab.steps.filter(canOpen);
                target = tab.steps.includes(S.current) ? S.current : (openable[openable.length - 1] || tab.steps[0]);
            }
            goTo(target);
        }));

        const sub = qs('#oprSubTabs');
        if (S.current > STEP.Related) { sub.classList.add('d-none'); return; }
        sub.classList.remove('d-none');
        sub.innerHTML = [1, 2, 3, 4, 5].map((step) => {
            const st = stepState(step) || {};
            const cls = ['opr-sub-tab', step === S.current ? 'active' : '', st.completed ? 'completed' : '', !canOpen(step) && step !== S.current ? 'locked' : ''].join(' ');
            return `<li class="${cls}" data-step="${step}"><span class="opr-num">${st.completed ? '<i class="bi bi-check"></i>' : step}</span>${esc(st.label || '')}</li>`;
        }).join('');
        qsa('li', sub).forEach((li) => li.addEventListener('click', () => goTo(parseInt(li.dataset.step, 10))));
    }

    async function goTo(step) {
        if (step === S.current) return;
        if (!applicable(step)) { toast('info', 'Etapa não aplicável: será utilizado um DRMS existente.'); return; }
        if (!canOpen(step)) { toast('info', 'Conclua as etapas anteriores com "Continuar" para liberar esta etapa.'); return; }

        if (S.dirty.has(S.current)) {
            const choice = await askUnsaved();
            if (choice === 'cancel') return;
            if (choice === 'save') { if (!(await save(false))) return; }
            else discardChanges();
        }
        S.current = step;
        showStep();
    }

    async function askUnsaved() {
        if (!window.Swal) return window.confirm('Há alterações não salvas nesta etapa. Deseja salvar o rascunho antes de sair?') ? 'save' : 'discard';
        const r = await Swal.fire({
            title: 'Alterações não salvas',
            text: 'Há alterações não salvas nesta etapa. Deseja salvar o rascunho antes de sair?',
            icon: 'warning',
            showCancelButton: true,
            showDenyButton: true,
            confirmButtonText: 'Salvar rascunho',
            denyButtonText: 'Descartar',
            cancelButtonText: 'Continuar editando',
            confirmButtonColor: '#26890d'
        });
        return r.isConfirmed ? 'save' : r.isDenied ? 'discard' : 'cancel';
    }

    function discardChanges() {
        S.req = clone(S.view.request);
        S.dirty.clear();
        renderAll();
    }

    function showStep() {
        qsa('.opr-step', app).forEach((s) => s.classList.toggle('d-none', parseInt(s.dataset.step, 10) !== S.current));
        clearErrors();
        renderTabs();
        const section = currentSection();
        fillLookupsIn(section).then(() => applyRules());
        if (S.current === STEP.Split) preloadSplitLookups();
        applyRules();
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }

    function currentSection() {
        return qs(`.opr-step[data-step="${S.current}"]`, app);
    }

    // ------------------------------------------------------------------ erros
    function clearErrors(root) {
        const r = root || app;
        qsa('.is-invalid', r).forEach((e) => e.classList.remove('is-invalid'));
        qsa('.opr-invalid', r).forEach((e) => e.classList.remove('opr-invalid'));
        qsa('.opr-feedback', r).forEach((e) => e.remove());
        qsa('.table-danger', r).forEach((e) => e.classList.remove('table-danger'));
        qsa('.opr-errors', r).forEach((e) => { e.innerHTML = ''; });
    }

    function clearFieldError(el) {
        el.classList.remove('is-invalid', 'opr-invalid');
        const holder = el.closest('.input-group') || el;
        const fb = holder.nextElementSibling;
        if (fb && fb.classList.contains('opr-feedback')) fb.remove();
    }

    function findTargets(field, root) {
        const r = root || app;
        const targets = qsa(`[data-field="${CSS.escape(field)}"]`, r);
        qsa('[data-path]', r).forEach((el) => {
            if (!el.matches('input, select, textarea, .opr-person, .opr-multi')) return;
            if (el.type === 'radio') return;
            if (errorKey(el.dataset.path) === field && !targets.includes(el)) targets.push(el);
        });
        return targets;
    }

    function markInvalid(el, message) {
        if (el.matches('input, select, textarea')) el.classList.add('is-invalid');
        else el.classList.add('opr-invalid');
        const holder = el.closest('.input-group') || el;
        let fb = holder.nextElementSibling;
        if (!fb || !fb.classList.contains('opr-feedback')) {
            fb = document.createElement('div');
            fb.className = 'opr-feedback';
            holder.after(fb);
        }
        fb.textContent = message;
    }

    function showErrors(errors, message, root) {
        const scope = root || currentSection();
        clearErrors(scope);
        const list = [];
        (errors || []).forEach((err) => {
            if (!list.includes(err.message)) list.push(err.message);
            const splitMatch = /^Splits\[(\d+)\]/.exec(err.field);
            if (splitMatch && !root) {
                const row = qs(`#oprSplitRows tr[data-index="${splitMatch[1]}"]`);
                if (row) row.classList.add('table-danger');
                return;
            }
            findTargets(err.field, scope).forEach((t) => markInvalid(t, err.message));
        });

        const box = qs('.opr-errors', scope);
        if (box) {
            box.innerHTML = `<div class="alert alert-danger"><div class="fw-semibold">${esc(message || 'Corrija os campos destacados.')}</div>` +
                (list.length ? `<ul class="mb-0 mt-1">${list.map((m) => `<li>${esc(m)}</li>`).join('')}</ul>` : '') + '</div>';
        }
        const first = qs('.is-invalid, .opr-invalid, .table-danger', scope) || box;
        if (first) first.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }

    // ------------------------------------------------------------------ Dados Gerais: Portal de Clientes
    function docInput() { return qs('#oprDocNumber'); }

    function lookupMatchesDocument() {
        return normDoc(S.req.documentTypeId, S.req.documentNumber) === (S.req.clientLookupDocumentNumber || '');
    }

    function renderLookupPanel() {
        const panel = qs('#oprLookupPanel');
        const r = S.req;
        const btn = qs('#oprLookupBtn');
        btn.disabled = S.lookupBusy;
        btn.innerHTML = S.lookupBusy ? '<span class="spinner-border spinner-border-sm"></span>' : '<i class="bi bi-search"></i>';
        qs('#oprDocType').disabled = S.lookupBusy;
        docInput().readOnly = S.lookupBusy;

        if (S.lookupBusy) {
            panel.innerHTML = '<div class="opr-lookup opr-lookup-busy"><span class="spinner-border spinner-border-sm text-success"></span> Consultando o Portal de Clientes...</div>';
            return;
        }
        if (S.lookupError) {
            panel.innerHTML = `<div class="alert alert-danger d-flex justify-content-between align-items-center"><span><i class="bi bi-exclamation-octagon"></i> ${esc(S.lookupError)}</span>` +
                '<button type="button" class="btn btn-sm btn-outline-danger" data-act="lookup">Tentar novamente</button></div>';
            bindLookupPanel(panel);
            return;
        }
        if (r.clientLookupResult === LOOKUP.NaoConsultado) {
            panel.innerHTML = '<div class="form-text"><i class="bi bi-info-circle"></i> Ao informar o tipo e o número do documento, o cadastro é consultado automaticamente no Portal de Clientes.</div>';
            return;
        }
        if (!lookupMatchesDocument()) {
            panel.innerHTML = '<div class="alert alert-warning d-flex justify-content-between align-items-center"><span><i class="bi bi-arrow-repeat"></i> O documento foi alterado após a última consulta.</span>' +
                '<button type="button" class="btn btn-sm btn-outline-success" data-act="lookup">Consultar novamente</button></div>';
            bindLookupPanel(panel);
            return;
        }

        const msg = esc(r.clientLookupMessage || '');
        const when = r.clientLookupAt ? `<small class="text-muted ms-2">Consulta em ${fmtDateTime(r.clientLookupAt)}</small>` : '';
        let html = '';

        switch (r.clientLookupResult) {
            case LOOKUP.Localizado: {
                const c = r.portalClient || {};
                html += `<div class="opr-lookup"><div class="d-flex justify-content-between align-items-center mb-2"><div class="fw-semibold text-success"><i class="bi bi-check-circle"></i> ${msg}${when}</div>` +
                    '<button type="button" class="btn btn-sm btn-link" data-act="lookup">Consultar novamente</button></div>' +
                    '<div class="row g-2 opr-readonly">' +
                    roField('Razão social', c.orgName, 'col-md-4') +
                    roField('Nome da entidade', c.entityName, 'col-md-4') +
                    roField('Documento', fmtDoc(r.documentTypeId, c.taxId), 'col-md-4') +
                    roField('Endereço', c.address, 'col-md-6') +
                    roField('Cidade / UF', [c.city, c.state].filter(Boolean).join(' / '), 'col-md-3') +
                    roField('Status no Portal', c.status, 'col-md-3') +
                    roField('GUP', c.gup, 'col-md-4') +
                    '</div>';

                if (r.clientConfirmation === CONFIRM.Confirmado) {
                    html += `<div class="alert alert-success mt-2 mb-0 d-flex justify-content-between align-items-center"><span><i class="bi bi-patch-check"></i> Dados confirmados${r.clientConfirmedByUserId ? ' por ' + esc(personLabel(r.clientConfirmedByUserId)) : ''}${r.clientConfirmedAt ? ' em ' + fmtDateTime(r.clientConfirmedAt) : ''}. Cliente associado à oportunidade.</span>` +
                        '<button type="button" class="btn btn-sm btn-outline-secondary" data-act="update">Atualizar conta</button></div>';
                } else if (r.clientConfirmation === CONFIRM.AtualizacaoSolicitada) {
                    html += '<div class="alert alert-warning mt-2 mb-0"><i class="bi bi-pencil-square"></i> Atualização cadastral solicitada. Conclua a atualização no Portal de Clientes e clique em <strong>Consultar novamente</strong> para confirmar os dados atualizados. O avanço fica bloqueado até a confirmação.' +
                        '<div class="mt-2 d-flex gap-2"><button type="button" class="btn btn-sm btn-outline-secondary" data-act="open-update">Abrir atualização cadastral</button>' +
                        '<button type="button" class="btn btn-sm btn-success" data-act="lookup">Consultar novamente</button></div></div>';
                } else {
                    html += '<div class="d-flex gap-2 mt-2">' +
                        '<button type="button" class="btn btn-sm btn-success" data-act="confirm"><i class="bi bi-check2"></i> Confirmar que os dados da conta estão atualizados</button>' +
                        '<button type="button" class="btn btn-sm btn-outline-secondary" data-act="update"><i class="bi bi-pencil"></i> Atualizar conta</button></div>';
                }
                html += '</div>';
                break;
            }
            case LOOKUP.NaoLocalizado:
                html = `<div class="alert alert-warning"><div><i class="bi bi-person-x"></i> ${msg}${when}</div>` +
                    '<div class="small mt-1">O cliente não é criado automaticamente: o cadastro depende do formulário do Portal de Clientes, com os dados já informados. Após concluir o cadastro, clique em <strong>Consultar novamente</strong>.</div>' +
                    (r.clientConfirmation === CONFIRM.NovoCadastroSolicitado ? '<div class="small mt-1 text-success"><i class="bi bi-box-arrow-up-right"></i> Cadastro aberto em outra aba.</div>' : '') +
                    '<div class="mt-2 d-flex gap-2"><button type="button" class="btn btn-sm btn-success" data-act="register"><i class="bi bi-person-plus"></i> Cadastrar cliente no Portal de Clientes</button>' +
                    '<button type="button" class="btn btn-sm btn-outline-success" data-act="lookup">Consultar novamente</button></div></div>';
                break;
            case LOOKUP.DocumentoInvalido:
                html = `<div class="alert alert-danger"><i class="bi bi-x-octagon"></i> ${msg}</div>`;
                break;
            default:
                html = `<div class="alert alert-danger"><div><i class="bi bi-cloud-slash"></i> ${msg || 'Não foi possível validar o cadastro.'}${when}</div>` +
                    '<div class="small mt-1">Isto não significa que o cliente não esteja cadastrado.</div>' +
                    '<div class="mt-2"><button type="button" class="btn btn-sm btn-outline-danger" data-act="lookup">Tentar novamente</button></div></div>';
        }

        panel.innerHTML = html;
        bindLookupPanel(panel);
    }

    function roField(label, value, col) {
        return `<div class="${col}"><div class="opr-ro-label">${esc(label)}</div><div class="opr-ro-value">${esc(value || '—')}</div></div>`;
    }

    function bindLookupPanel(panel) {
        qsa('[data-act]', panel).forEach((b) => b.addEventListener('click', () => {
            switch (b.dataset.act) {
                case 'lookup': lookupClient(false); break;
                case 'confirm': clientConfirmation(CONFIRM_ACTION.Confirm); break;
                case 'update': clientConfirmation(CONFIRM_ACTION.RequestUpdate); break;
                case 'register': clientConfirmation(CONFIRM_ACTION.RequestNewRegistration); break;
                case 'open-update': openClientUpdate(window.open('about:blank', '_blank')); break;
            }
        }));
    }

    const CLIENT_FIELDS = ['documentTypeId', 'documentNumber', 'clientName', 'clientLookupResult', 'clientLookupMessage', 'clientLookupAt',
        'clientLookupDocumentNumber', 'portalClient', 'clientConfirmation', 'clientConfirmedByUserId', 'clientConfirmedAt', 'modifiedAt', 'modifiedByUserId'];

    /** Atualiza só os campos do cliente (preserva o que ainda não foi salvo nas demais seções). */
    function mergeClientFields(view) {
        if (!view) return;
        CLIENT_FIELDS.forEach((f) => {
            S.req[f] = clone(view.request[f]);
            S.view.request[f] = clone(view.request[f]);
        });
        (view.people || []).forEach((p) => S.people.set(p.userId, p));
        writeAll(qs('.opr-step[data-step="1"]'));
        renderStatus();
    }

    async function lookupClient(auto) {
        if (S.lookupBusy) return; // impede consultas duplicadas
        const type = S.req.documentTypeId;
        const err = docError(type, S.req.documentNumber);
        if (err) {
            if (!auto) markInvalid(type ? docInput() : qs('#oprDocType'), err);
            return;
        }
        if (auto && lookupMatchesDocument() && S.req.clientLookupResult === LOOKUP.Localizado) return;

        S.lookupBusy = true;
        S.lookupError = null;
        clearFieldError(docInput());
        renderLookupPanel();
        try {
            const res = await call('POST', 'LookupClient', {
                body: { opportunityRequestId: ID, documentTypeId: type, documentNumber: S.req.documentNumber, clientName: S.req.clientName }
            });
            mergeClientFields(res.view);
            if (res.result === LOOKUP.Localizado && res.client && !S.req.clientName) {
                S.req.clientName = res.client.orgName || res.client.entityName || null;
                writeAll(qs('.opr-step[data-step="1"]'));
                markDirty(STEP.DadosGerais);
            }
        } catch (e) {
            S.lookupError = 'Não foi possível validar o cadastro no Portal de Clientes. ' + e.message;
        } finally {
            S.lookupBusy = false;
            renderLookupPanel();
            applyRules();
        }
    }

    const autoLookup = debounce(() => {
        if (docComplete(S.req.documentTypeId, S.req.documentNumber) && !docError(S.req.documentTypeId, S.req.documentNumber)) lookupClient(true);
    }, 700);

    function openClientUpdate(win) {
        const id = S.req.portalClient && S.req.portalClient.clientId;
        if (!id) { if (win) win.close(); return; }
        const url = `/Client/Edit?clientId=${id}`;
        if (win) win.location = url; else window.open(url, '_blank');
    }

    async function clientConfirmation(action) {
        // Abre a aba já no clique (evita bloqueio de pop-up) e define o destino após a API.
        const win = action === CONFIRM_ACTION.Confirm ? null : window.open('about:blank', '_blank');
        try {
            const res = await call('POST', 'ClientConfirmation', { query: { id: ID }, body: { action } });
            if (!res || !res.success) {
                if (win) win.close();
                errorDialog((res && res.message) || 'Não foi possível concluir a ação.');
                return;
            }
            mergeClientFields(res.view);
            clearFieldError(qs('[data-field="ClientConfirmation"]'));
            if (res.message) toast('success', res.message);

            if (action === CONFIRM_ACTION.RequestUpdate) openClientUpdate(win);
            if (action === CONFIRM_ACTION.RequestNewRegistration && win) {
                const q = new URLSearchParams({
                    documentTypeId: S.req.documentTypeId || '',
                    documentNumber: normDoc(S.req.documentTypeId, S.req.documentNumber),
                    entityName: S.req.clientName || ''
                });
                win.location = `/Client/Create?${q.toString()}`;
            }
        } catch (e) {
            if (win) win.close();
            errorDialog(e.message);
        } finally {
            renderLookupPanel();
            applyRules();
        }
    }

    // ------------------------------------------------------------------ Split Information
    function totalAmount() {
        return S.req.basicInfo.totalGlobalOpportunityAmount;
    }

    function splitPct(amount) {
        const total = totalAmount();
        if (amount === null || amount === undefined || !total || total <= 0) return null;
        return Math.round((amount / total) * 10000) / 100;
    }

    function preloadSplitLookups() {
        Promise.all(['SPLIT_GEOGRAPHY', 'LOCAL_CLIENT_SERVICE_LEVEL', 'L3'].map((c) => ensureLookup(c)))
            .then(() => { renderSplits(); applyRules(); });
    }

    function renderSplits() {
        const tbody = qs('#oprSplitRows');
        const splits = S.req.splits || [];
        if (!splits.length) {
            tbody.innerHTML = '<tr><td colspan="7" class="text-center text-muted py-3">Nenhuma split adicionada.</td></tr>';
            return;
        }
        tbody.innerHTML = splits.map((s, i) => {
            const pct = splitPct(s.amount);
            return `<tr data-index="${i}">` +
                `<td>${i + 1}</td>` +
                `<td>${esc(personLabel(s.splitLeaderUserId) || '—')}</td>` +
                `<td>${esc(lookupText('SPLIT_GEOGRAPHY', s.geographyCode) || '—')}</td>` +
                `<td>${esc(lookupText('LOCAL_CLIENT_SERVICE_LEVEL', s.localClientServiceLevelCode) || '—')}</td>` +
                `<td class="text-end">${s.amount !== null && s.amount !== undefined ? fmtDecimal(s.amount) : '—'}</td>` +
                `<td class="text-end">${pct !== null ? fmtDecimal(pct) : '—'}</td>` +
                '<td class="text-end text-nowrap">' +
                '<button type="button" class="btn btn-sm btn-link text-success" data-act="edit" title="Editar"><i class="bi bi-pencil"></i></button>' +
                '<button type="button" class="btn btn-sm btn-link text-danger" data-act="delete" title="Excluir"><i class="bi bi-trash"></i></button>' +
                '</td></tr>';
        }).join('');

        qsa('tr[data-index]', tbody).forEach((tr) => {
            const i = parseInt(tr.dataset.index, 10);
            qs('[data-act="edit"]', tr).addEventListener('click', () => openSplit(i));
            qs('[data-act="delete"]', tr).addEventListener('click', async () => {
                if (!(await confirmDialog(`Excluir a split ${i + 1}? O Split Percentage será recalculado.`))) return;
                S.req.splits.splice(i, 1);
                markDirty(STEP.Split);
                renderSplits();
                applyRules();
            });
        });
    }

    function splitModalEl() { return qs('#oprSplitModal'); }

    function splitField(path) {
        return {
            get: () => S.split.data[path],
            set: (v) => { S.split.data[path] = v; onSplitChanged(path); }
        };
    }

    function openSplit(index) {
        S.split.index = index;
        S.split.data = index >= 0 ? clone(S.req.splits[index]) : {
            opportunityRequestSplitId: null, splitLeaderUserId: null, splitManagerUserId: null,
            l1Code: null, l2Code: null, l3Code: null, l4Code: null, localClientServiceLevelCode: null,
            geographyCode: null, amount: null, percentage: null,
            assetsInvolved: null, assetsDetail: null, allianceInvolved: null, allianceDetail: null
        };

        const form = qs('#oprSplitForm');
        clearErrors(form);
        qs('#oprSplitTitle').textContent = index >= 0 ? `Split ${index + 1}` : 'Nova split';

        qsa('.opr-person[data-split-path]', form).forEach((box) => {
            const accessor = splitField(box.dataset.splitPath);
            if (!box._opr) mountPerson(box, { get: () => S.split.data[box.dataset.splitPath], set: (v) => accessor.set(v) });
            box._opr.refresh();
        });
        qsa('input[data-split-path], select[data-split-path]', form).forEach((el) => {
            const v = S.split.data[el.dataset.splitPath];
            if (el.dataset.type === 'decimal') el.value = fmtDecimal(v);
            else el.value = v === null || v === undefined ? '' : String(v);
        });
        refreshSplitLookups();
        refreshSplitRules();
        bootstrap.Modal.getOrCreateInstance(splitModalEl()).show();
    }

    async function refreshSplitLookups(fromPath) {
        const form = qs('#oprSplitForm');
        const selects = qsa('select[data-split-path][data-lookup]', form);
        for (const sel of selects) {
            const parentPath = sel.dataset.splitParent;
            if (fromPath && parentPath !== fromPath && fromPath !== undefined) continue;
            const parent = parentPath ? S.split.data[parentPath] : null;
            await fillLookupSelect(sel, S.split.data[sel.dataset.splitPath], parent);
        }
    }

    function onSplitChanged(path) {
        const d = S.split.data;
        // Cascata L1 → L2 → L3 → L4.
        const chain = ['l1Code', 'l2Code', 'l3Code', 'l4Code'];
        const idx = chain.indexOf(path);
        if (idx >= 0) {
            for (let i = idx + 1; i < chain.length; i++) d[chain[i]] = null;
            const form = qs('#oprSplitForm');
            chain.slice(idx + 1).forEach((p) => {
                const sel = qs(`select[data-split-path="${p}"]`, form);
                fillLookupSelect(sel, null, d[sel.dataset.splitParent]);
            });
        }
        if (path === 'assetsInvolved' && d.assetsInvolved !== true) { d.assetsDetail = null; qs('#oprSplitAssetsDetail').value = ''; }
        if (path === 'allianceInvolved' && d.allianceInvolved !== true) { d.allianceDetail = null; qs('#oprSplitAllianceDetail').value = ''; }
        refreshSplitRules();
    }

    function refreshSplitRules() {
        const d = S.split.data;
        const form = qs('#oprSplitForm');
        qsa('[data-split-show="assets"]', form).forEach((e) => e.classList.toggle('d-none', d.assetsInvolved !== true));
        qsa('[data-split-show="alliance"]', form).forEach((e) => e.classList.toggle('d-none', d.allianceInvolved !== true));
        const pct = splitPct(d.amount);
        qs('#oprSplitPct').value = pct !== null ? fmtDecimal(pct) : '';
    }

    function applySplit() {
        const d = S.split.data;
        d.percentage = splitPct(d.amount);
        const missing = [];
        if (!d.splitLeaderUserId) missing.push('Split Leader');
        if (!d.splitManagerUserId) missing.push('Split Manager');
        ['l1Code', 'l2Code', 'l3Code', 'l4Code'].forEach((p, i) => { if (!d[p]) missing.push('L' + (i + 1)); });
        if (!d.localClientServiceLevelCode) missing.push('Local Client Service Level');
        if (d.amount === null || d.amount === undefined) missing.push('Split Amount');
        if (!d.geographyCode) missing.push('Split Geography');
        if (d.assetsInvolved === null || d.assetsInvolved === undefined) missing.push('Are Assets Involved?');
        if (d.assetsInvolved === true && !d.assetsDetail) missing.push('Detalhes dos Assets');
        if (d.allianceInvolved === null || d.allianceInvolved === undefined) missing.push('Includes Growth Platforms (Alliance/TR)?');
        if (d.allianceInvolved === true && !d.allianceDetail) missing.push('Alliance');
        if (d.amount !== null && d.amount < 0) { showErrors([{ field: 'amount', message: 'Split Amount não pode ser negativo.' }], 'Corrija a split.', qs('#oprSplitForm')); return; }

        if (S.split.index >= 0) S.req.splits[S.split.index] = d;
        else S.req.splits.push(d);
        markDirty(STEP.Split);
        bootstrap.Modal.getOrCreateInstance(splitModalEl()).hide();
        renderSplits();
        applyRules();
        if (missing.length) toast('warning', `Split salva com pendências: ${missing.join(', ')}. Obrigatórios para Continuar.`);
    }

    // ------------------------------------------------------------------ KYC: tabelas
    function renderKycTables() {
        const clients = S.req.kycAdditionalClients || [];
        const cBody = qs('#oprKycClientRows');
        cBody.innerHTML = clients.length ? clients.map((c, i) =>
            `<tr data-index="${i}"><td>${i + 1}</td>` +
            `<td><input class="form-control form-control-sm" maxlength="250" placeholder="Digite a razão social" data-path="kycAdditionalClients[${i}].companyName" /></td>` +
            `<td><select class="form-select form-select-sm" data-path="kycAdditionalClients[${i}].documentTypeId" data-type="int"><option value="">Tipo</option><option value="2">CNPJ</option><option value="1">CPF</option><option value="3">NIF</option></select></td>` +
            `<td><input class="form-control form-control-sm opr-kyc-doc" placeholder="Digite o CNPJ/CPF/NIF" data-path="kycAdditionalClients[${i}].documentNumber" /></td>` +
            '<td class="text-center"><button type="button" class="btn btn-sm btn-link text-danger" data-act="remove" title="Excluir"><i class="bi bi-trash"></i></button></td></tr>').join('')
            : '<tr><td colspan="5" class="text-muted small">Nenhum cliente adicional.</td></tr>';

        const searches = S.req.kycAdditionalSearches || [];
        const sBody = qs('#oprKycSearchRows');
        sBody.innerHTML = searches.length ? searches.map((s, i) =>
            `<tr data-index="${i}"><td>${i + 1}</td>` +
            `<td><input class="form-control form-control-sm" maxlength="250" placeholder="Digite o nome completo" data-path="kycAdditionalSearches[${i}].fullName" /></td>` +
            `<td><input class="form-control form-control-sm" maxlength="150" placeholder="Digite a função" data-path="kycAdditionalSearches[${i}].role" /></td>` +
            '<td class="text-center"><button type="button" class="btn btn-sm btn-link text-danger" data-act="remove" title="Excluir"><i class="bi bi-trash"></i></button></td></tr>').join('')
            : '<tr><td colspan="4" class="text-muted small">Nenhuma pesquisa adicional.</td></tr>';

        writeAll(cBody);
        writeAll(sBody);
        qsa('tr[data-index]', cBody).forEach((tr) => {
            const i = parseInt(tr.dataset.index, 10);
            const doc = qs('.opr-kyc-doc', tr);
            applyDocMask(doc, clients[i].documentTypeId);
            doc.value = fmtDoc(clients[i].documentTypeId, clients[i].documentNumber);
            qs('[data-act="remove"]', tr).addEventListener('click', () => { S.req.kycAdditionalClients.splice(i, 1); markDirty(STEP.Kyc); renderKycTables(); });
        });
        qsa('tr[data-index]', sBody).forEach((tr) => {
            const i = parseInt(tr.dataset.index, 10);
            qs('[data-act="remove"]', tr).addEventListener('click', () => { S.req.kycAdditionalSearches.splice(i, 1); markDirty(STEP.Kyc); renderKycTables(); });
        });
    }

    // ------------------------------------------------------------------ Basic Information: recorrência
    function renderRecurringRows() {
        const box = qs('#oprRecurringRows');
        const n = Math.max(0, Math.min(MAX_YEARS, parseInt(S.req.basicInfo.recurringYears, 10) || 0));
        if (box.childElementCount === n && box.dataset.currency === (S.req.basicInfo.contractingCurrencyCode || '')) return;
        box.dataset.currency = S.req.basicInfo.contractingCurrencyCode || '';

        const html = [];
        for (let y = 1; y <= n; y++) {
            const item = (S.req.recurringYears || []).find((r) => r.yearNumber === y);
            html.push(`<div class="col-md-3"><label class="form-label required-label">Ano ${y}</label>` +
                `<div class="input-group input-group-sm"><span class="input-group-text">${esc(S.req.basicInfo.contractingCurrencyCode || '—')}</span>` +
                `<input class="form-control text-end opr-money opr-year" data-year="${y}" data-field="RecurringYears[${y}]" placeholder="0,00" value="${item && item.amount !== null ? fmtDecimal(item.amount) : ''}" /></div></div>`);
        }
        box.innerHTML = html.join('');
        qsa('.opr-year', box).forEach((inp) => {
            if (window.jQuery && jQuery.fn.mask) jQuery(inp).mask('#.##0,00', { reverse: true });
            const handler = () => {
                const y = parseInt(inp.dataset.year, 10);
                const amount = parseDecimal(inp.value);
                const list = S.req.recurringYears || (S.req.recurringYears = []);
                const item = list.find((r) => r.yearNumber === y);
                if (item) item.amount = amount; else list.push({ yearNumber: y, amount });
                markDirty(STEP.Basic);
                clearFieldError(inp);
                applyRules();
            };
            inp.addEventListener('input', handler);
            inp.addEventListener('keyup', handler);
        });
    }

    function basicPending() {
        const r = S.req;
        const b = r.basicInfo;
        const pending = [];
        const stageKey = b.stage ? String(b.stage) : '1';
        const required = (S.view.requiredFieldsByStage || {})[stageKey] || [];

        required.forEach((key) => {
            let value;
            if (key === 'BasicInfo.BillingArrangement') value = r.billingArrangement;
            else if (key === 'BasicInfo.Sgo') value = r.sgo;
            else value = getPath(r, camelPath(key));
            if (isEmpty(value)) pending.push({ field: key, message: `${labelFor(key)} é obrigatório.` });
        });

        if ([OPP_TYPE.Renew, OPP_TYPE.Expand].includes(b.opportunityType) && isEmpty(b.predecessorOpportunityCode))
            pending.push({ field: 'BasicInfo.PredecessorOpportunityCode', message: 'Informe o Código da Opportunity Predecessora.' });

        if (CLOSED_STAGES.includes(b.stage)) {
            if (isEmpty(b.closedReasonCode)) pending.push({ field: 'BasicInfo.ClosedReasonCode', message: 'Selecione o Motivo do encerramento.' });
            if (isEmpty(b.closedComments)) pending.push({ field: 'BasicInfo.ClosedComments', message: 'Informe os Comentários do encerramento.' });
            if (COMPETITOR_STAGES.includes(b.stage) && isEmpty(b.competitorCode))
                pending.push({ field: 'BasicInfo.CompetitorCode', message: 'Selecione o competidor.' });
        }

        if (b.isRecurring === true) {
            const n = parseInt(b.recurringYears, 10);
            if (!n || n < 1 || n > MAX_YEARS) pending.push({ field: 'BasicInfo.RecurringYears', message: `Informe a duração do contrato (1 a ${MAX_YEARS} anos).` });
            else for (let y = 1; y <= n; y++) {
                const item = (r.recurringYears || []).find((x) => x.yearNumber === y);
                if (!item || item.amount === null || item.amount === undefined) pending.push({ field: `RecurringYears[${y}]`, message: `Informe o valor do Ano ${y}.` });
                else if (item.amount < 0) pending.push({ field: `RecurringYears[${y}]`, message: `Valor do Ano ${y} não pode ser negativo.` });
            }
        }

        if (b.totalGlobalOpportunityAmount !== null && b.totalGlobalOpportunityAmount < 0)
            pending.push({ field: 'BasicInfo.TotalGlobalOpportunityAmount', message: 'Total Global Opportunity Amount não pode ser negativo.' });
        if (b.expectedCloseDate && b.projectStartDate && b.projectStartDate < b.expectedCloseDate)
            pending.push({ field: 'BasicInfo.ProjectStartDate', message: 'Project Start Date não pode ser anterior à Expected Close Date.' });
        if (b.projectStartDate && b.projectEndDate && b.projectEndDate < b.projectStartDate)
            pending.push({ field: 'BasicInfo.ProjectEndDate', message: 'Project End Date não pode ser anterior à Project Start Date.' });

        return pending;
    }

    function labelFor(key) {
        const l = qs(`[data-req="${CSS.escape(key)}"]`, app);
        return l ? l.textContent.replace('*', '').trim() : key;
    }

    // ------------------------------------------------------------------ regras da tela
    function finalRisk() {
        const c = S.req.risk.clientRisk;
        const w = S.req.risk.workRisk;
        return c && w ? Math.max(c, w) : null;
    }

    function dccsRequired() {
        const conds = S.req.independence.conditions || [];
        return conds.some((c) => c !== NONE_CONDITION) || S.req.independence.clientInDesc === false;
    }

    function setEnabled(el, enabled) {
        if (el.classList.contains('opr-person')) { if (el._opr) el._opr.setDisabled(!enabled); return; }
        el.disabled = !enabled;
    }

    function toggleRequired(label, required) {
        if (label) label.classList.toggle('required-label', !!required);
    }

    function applyRules() {
        if (!S.req) return;
        const r = S.req;
        const b = r.basicInfo;
        const hub = !!S.view.isHub;

        // --- Campos exclusivos do HUB (RN-14 / RN-15)
        qsa('[data-hub-only]', app).forEach((el) => {
            setEnabled(el, hub);
            el.title = hub ? '' : 'Edição permitida somente ao time do HUB.';
        });
        qsa('[data-hub-req]', app).forEach((l) => toggleRequired(l, hub));

        // --- Dados Gerais
        const drmsInput = qs('#oprDrmsNumber');
        drmsInput.disabled = r.usesExistingDrms !== true;
        toggleRequired(qs('[data-required-when="drms"]'), r.usesExistingDrms === true);
        qs('#oprDrmsNote').innerHTML = r.usesExistingDrms === true
            ? '<span><i class="bi bi-info-circle"></i> KYC - BCK, Independência e Risco - DRMS ficam desabilitadas (não aplicáveis).</span>'
            : '';

        const sm = r.salesManagerPercentage;
        const sp = r.salesPartnerPercentage;
        const totalPct = (sm || 0) + (sp || 0);
        const pctBox = qs('#oprPctTotal');
        if (sm !== null || sp !== null) {
            const ok = Math.abs(totalPct - 100) < 0.001;
            pctBox.innerHTML = `Total: <strong class="${ok ? 'text-success' : 'text-danger'}">${fmtDecimal(totalPct)}%</strong>${ok ? '' : ' (deve totalizar 100%)'}`;
        } else pctBox.innerHTML = '';

        qs('#oprHubRiscosAudit').textContent = r.hubRiscosChangedByUserId ? `Alterado por ${personLabel(r.hubRiscosChangedByUserId)} em ${fmtDateTime(r.hubRiscosChangedAt)}` : '';
        qs('#oprHubFinanceAudit').textContent = r.hubFinanceChangedByUserId ? `Alterado por ${personLabel(r.hubFinanceChangedByUserId)} em ${fmtDateTime(r.hubFinanceChangedAt)}` : '';

        // --- Basic Information
        const stages = S.view.stages || [];
        const unlocked = !!b.advancedStagesUnlocked;
        qs('#oprStageNote').textContent = unlocked ? '' : 'Demais estágios liberados após o primeiro salvamento válido em Request to Propose.';
        const stage = stages.find((s) => s.stage === b.stage);
        qs('#oprProbability').value = stage ? fmtDecimal(stage.probability, 0) : '';

        qs('#oprPredecessorBox').classList.toggle('d-none', ![OPP_TYPE.Renew, OPP_TYPE.Expand].includes(b.opportunityType));
        const closed = CLOSED_STAGES.includes(b.stage);
        const needsCompetitor = COMPETITOR_STAGES.includes(b.stage);
        qs('#oprClosedBox').classList.toggle('d-none', !closed);
        qs('#oprCompetitorBasicBox').classList.toggle('d-none', !needsCompetitor);

        qsa('.opr-currency-symbol', document).forEach((e) => { e.textContent = b.contractingCurrencyCode || '—'; });

        qs('#oprRecurringBox').classList.toggle('d-none', b.isRecurring !== true);
        if (b.isRecurring === true) renderRecurringRows();

        const reqKeys = (S.view.requiredFieldsByStage || {})[b.stage ? String(b.stage) : '1'] || [];
        qsa('[data-req]', app).forEach((l) => toggleRequired(l, reqKeys.includes(l.dataset.req)));

        const pendingBox = qs('#oprBasicPending');
        if (S.current === STEP.Basic) {
            const pending = basicPending();
            pendingBox.classList.toggle('d-none', pending.length === 0);
            pendingBox.innerHTML = pending.length
                ? `<div class="fw-semibold"><i class="bi bi-exclamation-triangle"></i> Pendências para salvar e continuar (${pending.length}):</div><ul class="mb-0">${pending.map((p) => `<li>${esc(p.message)}</li>`).join('')}</ul>`
                : '';
        }

        // --- Split Information
        const splits = r.splits || [];
        const sum = splits.reduce((acc, s) => acc + (Number(s.amount) || 0), 0);
        const total = totalAmount();
        qs('#oprSplitSum').textContent = fmtDecimal(sum);
        qs('#oprSplitTotal').textContent = total !== null && total !== undefined ? fmtDecimal(total) : '—';
        const diff = total !== null && total !== undefined ? Math.round((sum - total) * 100) / 100 : null;
        qs('#oprSplitBar').style.width = total ? Math.min(100, (sum / total) * 100) + '%' : '0%';
        qs('#oprSplitDiff').innerHTML = diff === null
            ? '<span class="text-warning small"><i class="bi bi-exclamation-triangle"></i> Informe o Total Global Opportunity Amount na Basic Information.</span>'
            : diff === 0 ? '<span class="text-success small"><i class="bi bi-check-circle"></i> Splits consistentes</span>'
                : `<span class="text-danger small"><i class="bi bi-exclamation-triangle"></i> Diferença ${fmtDecimal(diff)}</span>`;

        const ss = r.splitSettings;
        const parentSel = qs('#oprIsParent');
        const childSel = qs('#oprIsChild');
        childSel.disabled = ss.isParentFramework === true;
        parentSel.disabled = ss.isChildFramework === true;
        qs('#oprParentBox').classList.toggle('d-none', ss.isParentFramework !== true);
        qs('#oprChildBox').classList.toggle('d-none', ss.isChildFramework !== true);
        qs('#oprReferredByBox').classList.toggle('d-none', String(ss.tagCode || '').toUpperCase() !== 'GIP');
        const l3List = S.lookups.get(lookupKey('L3', '')) || [];
        const hasMA = splits.some((s) => {
            if (!s.l3Code) return false;
            const desc = (l3List.find((i) => i.code === s.l3Code) || {}).description || '';
            return /M&A|Mergers/i.test(s.l3Code) || /M&A|Mergers/i.test(desc);
        });
        qs('#oprMaBox').classList.toggle('d-none', !hasMA);
        qs('#oprGipHint').classList.toggle('d-none', !(r.gipCode && String(ss.tagCode || '').toUpperCase() !== 'GIP'));

        // --- Related Details
        const comp = qs('#oprCompetitor');
        comp.disabled = !needsCompetitor;
        toggleRequired(qs('#oprCompetitorLabel'), needsCompetitor);
        qs('#oprCompetitorNote').textContent = needsCompetitor
            ? 'Obrigatório para Closed Won / Closed Lost.'
            : 'Habilitado quando o Stage (Basic Information) for Closed Won ou Closed Lost.';

        // --- KYC - BCK
        qs('#oprKycClient').value = (r.portalClient && r.portalClient.orgName) || r.clientName || '';

        // --- Independência
        const conds = r.independence.conditions || [];
        qsa('.opr-condition', app).forEach((cb) => { cb.checked = conds.includes(parseInt(cb.value, 10)); });
        const inDesc = r.independence.clientInDesc === true;
        qsa('[data-enable-when="inDesc"]', app).forEach((el) => setEnabled(el, inDesc));
        const dccs = dccsRequired();
        qsa('[data-enable-when="dccs"]', app).forEach((el) => setEnabled(el, dccs));
        qsa('[data-dccs-req]', app).forEach((l) => toggleRequired(l, dccs));
        qs('#oprDccsBadge').classList.toggle('d-none', !dccs);

        // --- Risco - DRMS
        const fr = finalRisk();
        qs('#oprFinalRisk').value = fr ? RISK_OPTIONS.find((o) => o.value === fr).text : '—';
        qs('#oprPmrHint').classList.toggle('alert-warning', fr >= 2);
        qsa('.opr-upload[data-required-when="pmr"]', app).forEach((box) => {
            const required = fr >= 2;
            if (box.dataset.lastRequired !== String(required)) { box.dataset.lastRequired = String(required); renderUpload(box); }
        });

        // --- Rodapé
        const continueBtn = qs('#oprContinue');
        const basicBlocked = S.current === STEP.Basic && basicPending().length > 0;
        continueBtn.disabled = S.busy || basicBlocked;
        continueBtn.title = basicBlocked ? 'Preencha as pendências da Basic Information.' : '';
        qs('#oprSaveDraft').disabled = S.busy;
    }

    // ------------------------------------------------------------------ reações às alterações
    async function onChanged(path, value, before) {
        const r = S.req;
        const b = r.basicInfo;

        switch (path) {
            case 'documentTypeId':
                applyDocMask(docInput(), value);
                docInput().value = fmtDoc(value, r.documentNumber);
                renderLookupPanel();
                autoLookup();
                break;

            case 'documentNumber':
                renderLookupPanel();
                autoLookup();
                break;

            case 'usesExistingDrms': {
                let ok = true;
                if (before === true && value === false) {
                    ok = await confirmDialog('O Número do DRMS informado será apagado e as etapas KYC - BCK, Independência e Risco - DRMS serão reabilitadas e passam a ser obrigatórias. Deseja continuar?', 'Alterar para "Não"');
                } else if (before === false && value === true) {
                    ok = await confirmDialog('As etapas KYC - BCK, Independência e Risco - DRMS serão desabilitadas (não aplicáveis). Os dados já preenchidos nessas etapas serão preservados. Deseja continuar?', 'Alterar para "Sim"');
                } else if (value === true) {
                    toast('info', 'Com DRMS existente, KYC - BCK, Independência e Risco - DRMS não se aplicam.');
                }
                if (!ok) {
                    r.usesExistingDrms = before;
                    qsa('input[name="oprUsesDrms"]', app).forEach((el) => writeEl(el, before));
                    break;
                }
                if (value !== true) { r.existingDrmsNumber = null; writeEl(qs('#oprDrmsNumber'), null); }
                renderTabs();
                break;
            }

            case 'salesManagerUserId':
            case 'salesPartnerUserId': {
                // Apenas um responsável: o respectivo percentual é 100% (item 8.3).
                const onlyManager = r.salesManagerUserId && !r.salesPartnerUserId;
                const onlyPartner = r.salesPartnerUserId && !r.salesManagerUserId;
                if (onlyManager && (r.salesManagerPercentage === null || r.salesManagerPercentage === undefined)) r.salesManagerPercentage = 100;
                if (onlyPartner && (r.salesPartnerPercentage === null || r.salesPartnerPercentage === undefined)) r.salesPartnerPercentage = 100;
                if (!r.salesManagerUserId && path === 'salesManagerUserId') r.salesManagerPercentage = null;
                if (!r.salesPartnerUserId && path === 'salesPartnerUserId') r.salesPartnerPercentage = null;
                writeEl(qs('#oprSmPct'), r.salesManagerPercentage);
                writeEl(qs('#oprSpPct'), r.salesPartnerPercentage);
                break;
            }

            case 'basicInfo.stage': {
                const st = (S.view.stages || []).find((s) => s.stage === value);
                b.probability = st ? st.probability : null;
                if (!CLOSED_STAGES.includes(value)) { b.closedReasonCode = null; b.closedComments = null; }
                if (!COMPETITOR_STAGES.includes(value)) b.competitorCode = null;
                else if (!before || !COMPETITOR_STAGES.includes(before)) toast('info', 'Closed Won/Lost: selecione o competidor.');
                await fillLookupSelect(qs('#oprClosedReason'), b.closedReasonCode, value ? String(value) : '');
                ['#oprClosedComments', '#oprCompetitor', '#oprCompetitorBasic'].forEach((s) => writeEl(qs(s), getPath(r, qs(s).dataset.path)));
                await fillLookupsIn(qs('.opr-step[data-step="5"]'));
                break;
            }

            case 'basicInfo.opportunityType':
                if (value === OPP_TYPE.New) { b.predecessorOpportunityCode = null; writeEl(qs('#oprPredecessor'), null); }
                break;

            case 'basicInfo.isRecurring':
                if (value !== true) { b.recurringYears = null; r.recurringYears = []; writeEl(qs('#oprRecurringYears'), null); qs('#oprRecurringRows').innerHTML = ''; }
                break;

            case 'basicInfo.recurringYears': {
                const n = Math.max(0, Math.min(MAX_YEARS, parseInt(value, 10) || 0));
                r.recurringYears = (r.recurringYears || []).filter((y) => y.yearNumber <= n);
                qs('#oprRecurringRows').innerHTML = '';
                break;
            }

            case 'basicInfo.totalGlobalOpportunityAmount':
                renderSplits();
                break;

            case 'basicInfo.contractingCurrencyCode':
                qs('#oprRecurringRows').innerHTML = '';
                break;

            case 'splitSettings.isParentFramework':
                if (value === true) { r.splitSettings.isChildFramework = false; writeEl(qs('#oprIsChild'), false); }
                if (value !== true) {
                    Object.assign(r.splitSettings, { expectedFrameworkAmount: null, frameworkStartDate: null, frameworkEndDate: null });
                    writeAll(qs('#oprParentBox'));
                }
                break;

            case 'splitSettings.isChildFramework':
                if (value === true) { r.splitSettings.isParentFramework = false; writeEl(qs('#oprIsParent'), false); }
                if (value !== true) { r.splitSettings.frameworkParentOpportunityCode = null; writeAll(qs('#oprChildBox')); }
                break;

            case 'splitSettings.tagCode':
                if (String(value || '').toUpperCase() !== 'GIP') {
                    r.splitSettings.referredByUserId = null;
                    const box = qs('#oprReferredByBox .opr-person');
                    if (box && box._opr) box._opr.refresh();
                }
                break;

            case 'independence.clientInDesc':
                if (value !== true) {
                    r.independence.lcspUserId = null;
                    r.independence.srmLink = null;
                    writeEl(qs('#oprSrmLink'), null);
                    const box = qs('.opr-person[data-path="independence.lcspUserId"]');
                    if (box && box._opr) box._opr.refresh();
                }
                clearDccsIfNotRequired();
                break;

            case 'risk.clientRisk':
            case 'risk.workRisk':
                r.risk.finalRisk = finalRisk();
                break;
        }

        if (/^kycAdditionalClients\[\d+\]\.documentTypeId$/.test(path)) {
            const i = parseInt(/\[(\d+)\]/.exec(path)[1], 10);
            const inp = qsa('#oprKycClientRows .opr-kyc-doc')[i];
            if (inp) { applyDocMask(inp, value); inp.value = fmtDoc(value, r.kycAdditionalClients[i].documentNumber); }
        }

        applyRules();
    }

    function clearDccsIfNotRequired() {
        if (dccsRequired()) return;
        Object.assign(S.req.independence, { dccsNumber: null, dccsStartDate: null, dccsEndDate: null, dccsAnalystUserId: null, dccsNotes: null });
        writeAll(qs('#oprDccsBox'));
        const box = qs('.opr-person[data-path="independence.dccsAnalystUserId"]');
        if (box && box._opr) box._opr.refresh();
    }

    async function onConditionChanged(cb) {
        const value = parseInt(cb.value, 10);
        const indep = S.req.independence;
        const previous = (indep.conditions || []).slice();
        let list = previous.slice();

        if (cb.checked) {
            if (value === NONE_CONDITION) {
                const ok = await confirmDialog('Confirma que nenhuma das condições acima se aplica à oportunidade/serviço proposto?', 'Nenhuma das condições');
                if (!ok) { applyRules(); return; }
                list = [NONE_CONDITION];
                indep.noConditionConfirmed = true;
            } else {
                list = list.filter((c) => c !== NONE_CONDITION && c !== value).concat([value]);
                indep.noConditionConfirmed = false;
            }
        } else {
            list = list.filter((c) => c !== value);
            if (value === NONE_CONDITION) indep.noConditionConfirmed = false;
        }

        indep.conditions = list;
        markDirty(STEP.Indep);
        clearFieldError(qs('#oprConditions'));
        clearDccsIfNotRequired();
        applyRules();
    }

    // ------------------------------------------------------------------ salvar
    async function save(advance) {
        if (S.busy) return false;
        const step = S.current;

        if (advance && step === STEP.Basic) {
            const pending = basicPending();
            if (pending.length) { showErrors(pending, 'Preencha as informações obrigatórias para continuar.'); return false; }
        }

        S.busy = true;
        applyRules();
        if (typeof window.showLoading === 'function') window.showLoading();
        try {
            const res = await call('POST', 'SaveStep', { query: { id: ID, step, advance }, body: S.req });
            if (!res || !res.success) {
                showErrors((res && res.errors) || [], (res && res.message) || 'Não foi possível salvar.');
                return false;
            }

            applyView(res.view);
            if (advance && res.nextStep) {
                S.current = res.nextStep;
                showStep();
                toast('success', res.message);
            } else if (advance && res.requestCompleted) {
                showStep();
                if (window.Swal) await Swal.fire({ icon: 'success', title: 'Solicitação concluída', text: res.message, confirmButtonColor: '#26890d' });
            } else {
                showStep();
                toast('success', res.message || 'Salvo.');
            }
            return true;
        } catch (e) {
            errorDialog(e.message);
            return false;
        } finally {
            S.busy = false;
            if (typeof window.hideLoading === 'function') window.hideLoading();
            applyRules();
        }
    }

    // ------------------------------------------------------------------ renderização
    function renderStatus() {
        const st = S.req.status;
        const badge = qs('#oprStatusBadge');
        badge.textContent = st === 3 ? 'Concluída' : st === 2 ? 'Em andamento' : 'Rascunho';
        badge.className = 'badge ' + (st === 3 ? 'bg-success' : st === 2 ? 'bg-primary' : 'bg-secondary');
        qs('#oprLastChange').textContent = S.req.modifiedAt
            ? `Última alteração: ${fmtDateTime(S.req.modifiedAt)}${S.req.modifiedByUserId ? ' por ' + personLabel(S.req.modifiedByUserId) : ''}`
            : '';
    }

    function fillStaticSelects() {
        const opts = S.view.hubStatusOptions || {};
        qsa('select[data-hub-status]', app).forEach((sel) => {
            fillOptions(sel, (opts[sel.dataset.hubStatus] || []).map((o) => ({ value: o.value, text: o.text })), getPath(S.req, sel.dataset.path), 'Selecione');
        });
        qsa('select.opr-risk', app).forEach((sel) => fillOptions(sel, RISK_OPTIONS, getPath(S.req, sel.dataset.path), 'Selecione'));
        // RN-02/RN-03: estágios após Request to Propose ficam indisponíveis até o primeiro save válido nele.
        fillOptions(qs('#oprStage'), (S.view.stages || []).map((s) => ({
            value: s.stage,
            text: s.label + (s.enabled ? '' : ' (após salvar em Request to Propose)'),
            disabled: !s.enabled
        })), S.req.basicInfo.stage);
    }

    function renderAll() {
        renderStatus();
        fillStaticSelects();
        writeAll();
        applyDocMask(docInput(), S.req.documentTypeId);
        docInput().value = fmtDoc(S.req.documentTypeId, S.req.documentNumber);
        mountPeopleIn(app);
        qsa('.opr-multi', app).forEach(renderMulti);
        qsa('.opr-upload', app).forEach(renderUpload);
        renderSplits();
        renderKycTables();
        qs('#oprRecurringRows').innerHTML = '';
        renderLookupPanel();
        renderTabs();
        applyRules();
    }

    function applyView(view) {
        S.view = view;
        S.req = clone(view.request);
        S.req.basicInfo = S.req.basicInfo || {};
        S.req.splitSettings = S.req.splitSettings || {};
        S.req.kyc = S.req.kyc || {};
        S.req.independence = S.req.independence || { conditions: [] };
        S.req.risk = S.req.risk || {};
        S.req.budget = S.req.budget || {};
        ['splits', 'recurringYears', 'sgo', 'billingArrangement', 'kycAdditionalClients', 'kycAdditionalSearches'].forEach((k) => { S.req[k] = S.req[k] || []; });
        S.dirty.clear();
        (view.people || []).forEach((p) => S.people.set(p.userId, p));
        renderAll();
    }

    function firstStep() {
        const current = S.req.currentStep || STEP.DadosGerais;
        return canOpen(current) ? current : STEP.DadosGerais;
    }

    // ------------------------------------------------------------------ eventos
    function onFieldEvent(e) {
        const el = e.target;
        if (!el.matches || !el.matches(boundSelector)) return;
        if (el.closest('.opr-person, .opr-multi, #oprSplitModal')) return;
        const isText = el.tagName === 'TEXTAREA' || (el.tagName === 'INPUT' && !['radio', 'checkbox', 'date', 'number'].includes(el.type));
        if (e.type !== 'change' && !isText) return;
        if (el.type === 'radio' && !el.checked) return;

        if (el.classList.contains('opr-percent') && /[^\d,]/.test(el.value)) {
            el.value = el.value.replace(/[^\d,]/g, '').replace(/,(?=.*,)/g, '');
        }

        const path = el.dataset.path;
        const before = getPath(S.req, path);
        const value = readEl(el);
        if (el.classList.contains('opr-counted')) updateCounter(el);
        if (JSON.stringify(before ?? null) === JSON.stringify(value ?? null)) return;

        setPath(S.req, path, value);
        markDirty(stepOf(el));
        clearFieldError(el.type === 'radio' ? (el.closest('[data-field]') || el) : el);
        onChanged(path, value, before);
    }

    function onSplitFieldEvent(e) {
        const el = e.target;
        if (!el.matches('input[data-split-path], select[data-split-path]')) return;
        const path = el.dataset.splitPath;
        let value;
        if (el.dataset.type === 'decimal') value = parseDecimal(el.value);
        else if (el.dataset.type === 'bool') value = el.value === '' ? null : el.value === 'true';
        else value = el.value === '' ? null : el.value;
        if (S.split.data[path] === value) return;
        S.split.data[path] = value;
        clearFieldError(el);
        onSplitChanged(path);
    }

    function wireEvents() {
        ['input', 'change', 'keyup'].forEach((ev) => app.addEventListener(ev, onFieldEvent));
        app.addEventListener('blur', (e) => {
            const el = e.target;
            if (el.matches && el.matches('input[data-type="decimal"][data-path]')) writeEl(el, getPath(S.req, el.dataset.path));
            if (el.id === 'oprDocNumber' && S.req.documentTypeId === DOC.NIF) autoLookup();
        }, true);

        qs('#oprLookupBtn').addEventListener('click', () => lookupClient(false));
        qs('#oprSaveDraft').addEventListener('click', () => save(false));
        qs('#oprContinue').addEventListener('click', () => save(true));
        qsa('.opr-condition', app).forEach((cb) => cb.addEventListener('change', () => onConditionChanged(cb)));

        qs('#oprAddSplit').addEventListener('click', () => openSplit(-1));
        qs('#oprSplitApply').addEventListener('click', applySplit);
        ['input', 'change', 'keyup'].forEach((ev) => qs('#oprSplitForm').addEventListener(ev, onSplitFieldEvent));

        qs('#oprAddKycClient').addEventListener('click', () => {
            S.req.kycAdditionalClients.push({ companyName: null, documentTypeId: DOC.CNPJ, documentNumber: null });
            markDirty(STEP.Kyc);
            renderKycTables();
        });
        qs('#oprAddKycSearch').addEventListener('click', () => {
            S.req.kycAdditionalSearches.push({ fullName: null, role: null });
            markDirty(STEP.Kyc);
            renderKycTables();
        });

        if (window.jQuery && jQuery.fn.mask) {
            jQuery('.opr-money', app).mask('#.##0,00', { reverse: true });
            jQuery('#oprSplitAmount').mask('#.##0,00', { reverse: true });
        }

        window.addEventListener('beforeunload', (e) => {
            if (S.dirty.size > 0) { e.preventDefault(); e.returnValue = ''; }
        });
    }

    async function init() {
        try {
            const view = await call('GET', 'Get', { query: { id: ID } });
            if (!S.initialized) { wireEvents(); S.initialized = true; }
            applyView(view);
            S.current = firstStep();
            qs('#oprLoading').classList.add('d-none');
            qs('#oprBody').classList.remove('d-none');
            showStep();
        } catch (e) {
            qs('#oprLoading').innerHTML = `<div class="alert alert-danger">${esc(e.message)}</div><a class="btn btn-outline-secondary" href="/OpportunityRequest">Voltar</a>`;
        }
    }

    init();
})();
