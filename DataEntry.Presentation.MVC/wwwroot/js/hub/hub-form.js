// Formulário de solicitação HUB: liga o HTML do protótipo (04-prototipo-tela.html) aos endpoints do FormularioSolicitacaoController.
// Cada campo da tela tem data-campo = "Propriedade JSON" do dicionário. O JSON enviado é montado só a partir desses atributos.
(function () {
    'use strict';

    const cfg = window.hubForm || {};          // { id, modo: 'novo'|'editar'|'detalhes', podeEditarStatusBck, urls: {...} }
    const urls = Object.assign({
        obter: '/FormularioSolicitacao/Obter',
        salvar: '/FormularioSolicitacao/SalvarRascunho',
        submeter: '/FormularioSolicitacao/Submeter',
        excluir: '/FormularioSolicitacao/Excluir',
        opcoes: '/FormularioSolicitacao/Opcoes',
        sl3: '/FormularioSolicitacao/ServiceLines3',
        sl4: '/FormularioSolicitacao/ServiceLines4',
        pessoas: '/FormularioSolicitacao/BuscarPessoas',
        resumo: '/FormularioSolicitacao/Resumo',
        lista: '/FormularioSolicitacao',
        detalhes: '/FormularioSolicitacao/Detalhes',
        editar: '/FormularioSolicitacao/Editar'
    }, cfg.urls || {});

    let id = cfg.id || null;
    let splits = [];
    let splitEditando = -1;
    let alterado = false;
    let ocupado = false;     // uma gravação por vez (clique duplo não cria dois registros)
    let travado = false;     // carga falhou: nada pode ser gravado por cima do rascunho
    let ultimoLido = null;   // última solicitação recebida da API
    let pronto = false;      // salvar e submeter só depois de carregar a solicitação (antes, gravariam o formulário vazio)
    let posSubmit = false;   // submetida em edição: o executivo altera só as abas depois de Dados para Oportunidade (exceto aba1PeloExecutivo); o HUB altera tudo
    let aba1PeloExecutivo = false;   // submetida com "Pendente Engagement Team" (26/11): o executivo altera também a aba Dados para Oportunidade
    const ehHub = cfg.podeEditarStatusBck === true;   // Central de Cadastro e Administrador
    const soAbasPosSubmit = () => posSubmit && !ehHub && !aba1PeloExecutivo;

    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.from((r || document).querySelectorAll(s));
    const token = () => ($('input[name="__RequestVerificationToken"]') || {}).value || '';

    // ---------- HTTP ----------
    async function http(metodo, url, corpo) {
        let resp;
        try {
            resp = await fetch(url, {
                method: metodo,
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token() },
                body: corpo === undefined ? undefined : JSON.stringify(corpo)
            });
        } catch { return { ok: false, status: 0, dados: null }; }   // sem rede ou servidor fora
        let dados = null;
        try { dados = await resp.json(); } catch { /* sem corpo */ }
        // Sessão vencida: o portal redireciona para o login e o fetch recebe HTML com 200
        if (resp.redirected) return { ok: false, status: 401, dados: null };
        return { ok: resp.ok, status: resp.status, dados };
    }
    const dadosDe = r => (r && r.dados && 'data' in r.dados) ? r.dados.data : r && r.dados;

    // ---------- Conversões ----------
    function paraNumero(txt) {
        if (txt === null || txt === undefined || String(txt).trim() === '') return null;
        const s = String(txt).replace(/R\$|\s/g, '');
        // 1.234,56 e 1.234 (milhar) no padrão brasileiro; 1234.56 também é aceito
        const n = s.includes(',') ? s.replace(/\./g, '').replace(',', '.') : /^\d{1,3}(\.\d{3})+$/.test(s) ? s.replace(/\./g, '') : s;
        const v = Number(n);
        return isNaN(v) ? null : v;
    }
    const formatarMoeda = v => v === null || v === undefined ? '' : Number(v).toLocaleString('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    const ehSimNao = el => $$('.seg-op:not([data-valor])', el).map(b => b.textContent.trim()).join('|') === 'Sim|Não';
    const VALOR_ANTERIOR = ' (valor anterior)';
    const emailDoNome = campo => campo.replace(/Nome$/, 'Email');

    // ---------- Ler e escrever um campo ----------
    function ler(el) {
        if (el.classList.contains('multi-lista')) return $$('input:checked', el).map(i => i.value);
        // Caixa única Yes/No: desmarcada só grava No se o registro já tinha No (vazio continua vazio)
        if (el.classList.contains('check-yesno')) return $('input', el).checked ? 'Yes' : (el.dataset.carregado === 'No' ? 'No' : null);
        if (el.classList.contains('seg')) {
            const on = $('.seg-op.on', el);
            if (!on) return null;
            if (on.dataset.valor) return on.dataset.valor;   // valor antigo fora das opções: volta como foi salvo
            return ehSimNao(el) ? on.textContent.trim() === 'Sim' : on.textContent.trim();
        }
        if (el.classList.contains('chips')) {
            const v = $$('input:checked', el).map(i => i.dataset.valor || i.parentElement.textContent.trim());
            // Condições da Independência gravam com "; " (as regras leem item a item); os demais seguem com ";"
            return v.length ? v.join(el.dataset.campo === 'condicoesIndependencia' ? '; ' : ';') : null;
        }
        if (el.classList.contains('person')) {
            const sel = $('select', el);
            const op = sel && sel.selectedOptions[0];
            if (!op || !op.value) return null;
            return { nome: op.dataset.nome || op.textContent.trim(), email: op.value };
        }
        if (el.type === 'date') return el.value || null;
        if (el.type === 'number') return el.value === '' ? null : Number(el.value);   // o navegador já entrega com ponto decimal
        if (el.getAttribute('inputmode') === 'decimal') return paraNumero(el.value);
        return el.value === '' ? null : el.value;
    }

    function escrever(el, v) {
        if (el.classList.contains('check-yesno')) {
            const texto = v === null || v === undefined ? '' : String(v);
            el.dataset.carregado = /^no$/i.test(texto) ? 'No' : texto;
            $('input', el).checked = /^yes$/i.test(texto);
            return;
        }
        if (el.classList.contains('multi-lista')) {
            const marcados = Array.isArray(v) ? v : [];
            // valor salvo que não está mais na lista continua visível e marcado
            marcados.filter(m => !$$('input', el).some(i => i.value === m)).forEach(m => el.insertAdjacentHTML('beforeend', chipMulti(m, true)));
            $$('input', el).forEach(i => i.checked = marcados.includes(i.value));
            return;
        }
        if (el.classList.contains('seg')) {
            const alvo = typeof v === 'boolean' ? (v ? 'Sim' : 'Não') : v;
            $$('.seg-op[data-valor]', el).forEach(b => b.remove());
            let achou = false;
            $$('.seg-op', el).forEach(b => { const on = b.textContent.trim() === alvo; achou = achou || on; b.classList.toggle('on', on); });
            if (alvo !== null && alvo !== undefined && alvo !== '' && !achou) {
                const b = document.createElement('button');
                b.type = 'button';
                b.className = 'seg-op on';
                b.dataset.valor = alvo;
                b.textContent = alvo + VALOR_ANTERIOR;
                el.appendChild(b);
            }
            return;
        }
        if (el.classList.contains('chips')) {
            const marcados = (v || '').split(';').map(m => m.trim()).filter(Boolean);
            $$('label[data-anterior]', el).forEach(l => l.remove());
            const valorDe = i => i.dataset.valor || i.parentElement.textContent.trim();
            marcados.filter(m => !$$('input', el).some(i => valorDe(i) === m)).forEach(m => el.insertAdjacentHTML('beforeend', chipMulti(m, true)));
            $$('input', el).forEach(i => i.checked = marcados.includes(valorDe(i)));
            return;
        }
        if (el.classList.contains('person')) {
            const sel = $('select', el);
            if (v && v.email && !$$('option', sel).some(o => o.value === v.email)) {
                const o = new Option(v.nome || v.email, v.email, true, true);
                o.dataset.nome = v.nome || '';
                sel.add(o);
            }
            sel.value = v && v.email ? v.email : '';
            // o Select2 não percebe mudança feita por código: sem isto ele mostra uma pessoa e grava outra
            if (window.jQuery && jQuery(sel).data('select2')) jQuery(sel).trigger('change.select2');
            atualizarPessoa(el);
            return;
        }
        if (el.type === 'date') { el.value = v ? String(v).substring(0, 10) : ''; return; }
        if (typeof v === 'boolean' && el.tagName === 'INPUT') { el.value = v ? 'Sim' : 'Não'; return; }
        if (el.getAttribute('inputmode') === 'decimal') { el.value = formatarMoeda(v); return; }
        if (el.tagName === 'SELECT') {
            const texto = v === null || v === undefined ? '' : String(v);
            // valor salvo fora da lista atual: continua visível, selecionado e é gravado como está
            $$('option[data-anterior]', el).filter(o => o.value !== texto).forEach(o => o.remove());
            if (texto && !$$('option', el).some(o => o.value === texto)) {
                const o = new Option(texto + VALOR_ANTERIOR, texto);
                o.dataset.anterior = '1';
                el.add(o);
            }
        }
        el.value = v === null || v === undefined ? '' : v;
    }

    const chipMulti = (o, anterior) => {
        const valor = String(o).replace(/&/g, '&amp;').replace(/"/g, '&quot;');
        return `<label class="chip"${anterior ? ' data-anterior="1"' : ''}><input type="checkbox" value="${valor}"${anterior ? ` data-valor="${valor}"` : ''}> ${String(o).replace(/&/g, '&amp;').replace(/</g, '&lt;')}${anterior ? VALOR_ANTERIOR : ''}</label>`;
    };

    function atualizarPessoa(el) {
        const sel = $('select', el), meta = $('.person-meta', el);
        const op = sel && sel.selectedOptions[0];
        if (meta) meta.textContent = op && op.value ? `${op.dataset.nome || op.textContent} | ${op.value}` : '';
    }

    // Campos de pessoa com duas colunas (xxxNome / xxxEmail) x uma coluna (grava o e-mail)
    function gravarNoObjeto(obj, campo, v) {
        if (v && typeof v === 'object' && 'email' in v) {
            if (/Nome$/.test(campo)) { obj[campo] = v.nome; obj[emailDoNome(campo)] = v.email; }
            else obj[campo] = v.email;
            return;
        }
        if (/Nome$/.test(campo) && obj[emailDoNome(campo)] === undefined) obj[emailDoNome(campo)] = null;
        obj[campo] = v;
    }
    function lerDoObjeto(obj, campo, el) {
        if (el.classList.contains('person')) {
            if (/Nome$/.test(campo)) return obj[emailDoNome(campo)] ? { nome: obj[campo], email: obj[emailDoNome(campo)] } : null;
            return obj[campo] ? { nome: obj[campo], email: obj[campo] } : null;
        }
        return obj[campo];
    }

    // ---------- Formulário inteiro ----------
    const camposPrincipais = () => $$('[data-campo]').filter(el => !el.dataset.campo.startsWith('split.') && !el.dataset.campo.startsWith('kd.'));
    const camposSplit = () => $$('#drawer [data-campo^="split."]');

    // Saíram da tela e continuam no contrato: o salvar devolve o valor gravado (a API apagaria o que não vier)
    const CAMPOS_FORA_DA_TELA = ['salesManager', 'percentualSalesManager', 'salesPartner', 'percentualSalesPartner', 'gerenteSuplente',
        'reservadoTextoBCK', 'reservaTextoDCCs', 'analistaDrms',
        'statusTextoBck', 'statusTextoIndependencia', 'statusTextoRisco', 'statusTextoOrcamento'];

    function coletar() {
        const o = {};
        // Somente leitura (retorno da integração) e o ID Oportunidade (botão próprio) não vão no salvar
        camposPrincipais().filter(el => (!el.readOnly || el.dataset.calculado) && !el.dataset.salvarSeparado).forEach(el => gravarNoObjeto(o, el.dataset.campo, ler(el)));
        o.splits = splits.map(s => Object.assign({}, s));
        if (ultimoLido) CAMPOS_FORA_DA_TELA.forEach(k => { if (!(k in o)) o[k] = ultimoLido[k]; });
        // Número escondido pela condição e inválido (ex.: anos do Recurring digitados antes de Recurring = No) vai vazio: a API apaga o valor
        camposPrincipais().filter(el => el.type === 'number' && escondidoPorCondicao(el) && !el.checkValidity()).forEach(el => gravarNoObjeto(o, el.dataset.campo, null));
        if (id) o.id = id;
        if (id && ultimoLido) o.versaoLida = ultimoLido.modifiedDate || ultimoLido.createdDate;
        const chavesDaTela = new Set(Object.keys(o));
        // Listas do KYC-BCK e outros blocos fora de data-campo: o JS do time completa o corpo antes de salvar e submeter
        emitir('hub:form-coletando', o);
        // complemento falhou: o que ele acrescentaria volta como estava salvo (a API apaga a lista que vier vazia)
        if (falhaNoEvento && ultimoLido) Object.keys(ultimoLido).forEach(k => { if (!(k in o)) o[k] = ultimoLido[k]; });
        // complemento que falhou ao montar devolve lista vazia: o que estava salvo não pode ser apagado
        if (falhouAoCarregar && ultimoLido) Object.keys(o).filter(k => !chavesDaTela.has(k) && k in ultimoLido).forEach(k => { o[k] = ultimoLido[k]; });
        // Depois do submit a aba Dados para Oportunidade não vai no corpo do executivo: a API a ignora e dado antigo dela não pode barrar o salvar
        if (soAbasPosSubmit()) {
            // lista do KYC que não veio no corpo seria apagada pela API
            if (ultimoLido) ['clientesAdicionais', 'pesquisasAdicionais'].forEach(k => { if (!(k in o) && k in ultimoLido) o[k] = ultimoLido[k]; });
            delete o.splits;
            $$('[data-aba-pane="0"] [data-campo], .cab [data-campo]').filter(el => el.dataset.perfilEdicao !== 'central').forEach(el => { delete o[el.dataset.campo]; delete o[emailDoNome(el.dataset.campo)]; });
        }
        return o;
    }

    function preencher(o) {
        dccsCarregado = { nao: /^não$/i.test(String(o.dccsExistente || '').trim()), numero: o.numeroDCCs != null && String(o.numeroDCCs) !== '' };
        camposPrincipais().forEach(el => escrever(el, lerDoObjeto(o, el.dataset.campo, el)));
        $$('[data-campo^="kd."]').forEach(el => escrever(el, o[el.dataset.campo.slice(3)]));
        atualizarCascatas();
        splits = (o.splits || []).map(s => Object.assign({}, s));
        renderSplits();
        aplicarRecurring();
        $$('textarea[maxlength]').forEach(t => t.dispatchEvent(new Event('input')));
        atualizarChips();
        atualizarMoeda();
        atualizarMultiTexto();
        const cab = (sel, v) => { const el = $(sel); if (el && v) el.textContent = v; };
        cab('#cab-solicitante', o.criadoPorEmail);
        cab('#cab-criada', window.hubDatas.dataHora(o.createdDate));
        cabecalhoId(o.jupiterOpportunityId);
        sincronizarNumero('jupiterOpportunityId');
        cab('#form-numero', '#' + o.id);
    }

    // ---------- Listas ----------
    const cacheOpcoes = {};
    const opcoesCascata = new Map();   // select filho -> todas as opções { texto, pai }
    const textos = opcoes => opcoes.map(o => o.texto);
    let falhasLista = 0;
    const urlsComFalha = new Set();
    // Lista que voltou vazia da API não fica muda: aviso no campo e registro no console (falha de rede tem o aviso geral)
    function avisarListaVazia(el, lista, url, opcoes) {
        if (opcoes.length || urlsComFalha.has(url)) return;
        console.warn(`[HUB] Lista sem opções no ambiente: ${lista}`);
        const caixa = el.closest('.campo') || el.parentElement;
        if (caixa && !$('.aviso-lista', caixa)) caixa.insertAdjacentHTML('beforeend', '<div class="aviso-lista form-text text-warning" role="status">Lista sem opções no ambiente.</div>');
    }
    async function carregarListas() {
        const selects = $$('select[data-campo]').filter(s => !s.closest('.person'));
        await Promise.all(selects.map(async s => {
            const lista = s.dataset.lista || '';
            if (s.id.endsWith('serviceLineL3')) {
                const sl = await buscar(urls.sl3);
                avisarListaVazia(s, 'Service Line L3', urls.sl3, sl);
                return preencherOpcoes(s, textos(sl));
            }
            if (s.id.endsWith('serviceLineL4')) return;
            if (!lista) return preencherOpcoes(s, []);
            const urlLista = `${urls.opcoes}?nomeInterno=${encodeURIComponent(lista)}`;
            const opcoes = await buscar(urlLista);
            avisarListaVazia(s, lista, urlLista, opcoes);
            if (s.dataset.listaPai) opcoesCascata.set(s, opcoes);
            else preencherOpcoes(s, textos(opcoes));
        }));
        await Promise.all($$('.multi-lista[data-lista]').map(async el => {
            const marcados = ler(el);
            const urlLista = `${urls.opcoes}?nomeInterno=${encodeURIComponent(el.dataset.lista)}`;
            const opcoes = await buscar(urlLista);
            avisarListaVazia(el, el.dataset.lista, urlLista, opcoes);
            el.innerHTML = textos(opcoes).map(o => chipMulti(o)).join('');
            escrever(el, marcados);
        }));
        await Promise.all($$('input[data-lista-multi]').map(async el => {
            const opcoes = textos(await buscar(`${urls.opcoes}?nomeInterno=${encodeURIComponent(el.dataset.listaMulti)}`));
            if (opcoes.length) montarMultiTexto(el, opcoes);   // lista vazia no ambiente: continua texto livre
        }));
        $$('select[data-lista-pai]').forEach(filho => {
            const pai = $(`[data-campo="${filho.dataset.listaPai}"]`);
            if (pai) pai.addEventListener('change', () => { filtrarCascata(filho, false); filho.dispatchEvent(new Event('change')); });
        });
        atualizarCascatas();
        const sl3 = $('select[data-campo$="serviceLineL3"]');
        if (sl3) sl3.addEventListener('change', () => carregarSl4(false));
        if (falhasLista) aviso('warning', 'Algumas listas não carregaram. Atualize a página (F5) antes de preencher.');
    }
    // Seleção múltipla sobre um campo de texto: o input continua sendo o valor gravado ("a; b"), só deixa de aparecer
    const SEPARADOR_MULTI = '; ';
    const valoresMulti = v => (v || '').split(';').map(x => x.trim()).filter(Boolean);
    function montarMultiTexto(el, opcoes) {
        const caixa = document.createElement('div');
        caixa.className = 'chips';
        caixa.dataset.multiDe = el.dataset.campo;
        caixa.innerHTML = opcoes.map(o => chipMulti(o)).join('');
        el.classList.add('d-none');
        el.after(caixa);
        caixa.addEventListener('change', e => {
            const marcados = $$('input:checked', caixa).map(i => i.value).join(SEPARADOR_MULTI);
            if (el.maxLength > 0 && marcados.length > el.maxLength) { e.target.checked = false; aviso('warning', 'Seleção acima do limite do campo.'); return; }
            el.value = marcados;
            alterado = true;
            contarMarcados();
        });
    }
    // Bloco recolhível (Tags): o cabeçalho mostra quantas opções estão marcadas
    function contarMarcados() {
        $$('[data-conta-campo]').forEach(s => { const el = $(`[data-campo="${s.dataset.contaCampo}"]`); s.textContent = `(${el ? valoresMulti(el.value).length : 0})`; });
    }
    function atualizarMultiTexto() {
        $$('[data-multi-de]').forEach(caixa => {
            const el = $(`[data-campo="${caixa.dataset.multiDe}"]`), marcados = valoresMulti(el.value);
            $$('label[data-anterior]', caixa).forEach(l => l.remove());
            marcados.filter(m => !$$('input', caixa).some(i => i.value === m)).forEach(m => caixa.insertAdjacentHTML('beforeend', chipMulti(m, true)));
            $$('input', caixa).forEach(i => i.checked = marcados.includes(i.value));
        });
        contarMarcados();
    }

    // Service Line L4 depende do L3 (endpoint próprio); trocar o L3 limpa o L4
    async function carregarSl4(manterValor) {
        const sl3 = $('select[data-campo$="serviceLineL3"]'), sl4 = $('select[data-campo$="serviceLineL4"]');
        if (!sl3 || !sl4) return;
        if (!manterValor) sl4.value = '';
        preencherOpcoes(sl4, sl3.value ? textos(await buscar(`${urls.sl4}?serviceLineL3=${encodeURIComponent(sl3.value)}`)) : []);
    }
    // Lista em cascata: o filho mostra só as opções cujo OpcaoPai é o texto escolhido no pai
    function filtrarCascata(filho, manterValor) {
        const pai = $(`[data-campo="${filho.dataset.listaPai}"]`);
        const v = pai ? pai.value : '';
        if (!manterValor) filho.value = '';
        preencherOpcoes(filho, v ? textos((opcoesCascata.get(filho) || []).filter(o => o.pai === v)) : []);
    }
    const atualizarCascatas = () => $$('select[data-lista-pai]').forEach(f => filtrarCascata(f, true));
    // Guarda a promessa: a mesma lista em vários campos faz uma chamada só. Falha não fica no cache.
    function buscar(url) {
        if (!cacheOpcoes[url]) cacheOpcoes[url] = http('GET', url).then(r => {
            if (!r.ok) { delete cacheOpcoes[url]; urlsComFalha.add(url); falhasLista++; return []; }
            const d = dadosDe(r);
            const lista = Array.isArray(d) ? d : (d && d.data) || [];
            // L4 vem com o L3 junto: o texto da opção é o próprio L4
            return lista.map(x => typeof x === 'string' ? { texto: x, pai: null }
                : { texto: x.opcao || x.serviceLineL4 || x.serviceLineL3 || x.texto || x.nome || '', pai: x.opcaoPai || null })
                .filter(o => o.texto);
        });
        return cacheOpcoes[url];
    }
    function preencherOpcoes(sel, opcoes) {
        const atual = sel.value;
        sel.innerHTML = '<option value="">Selecione…</option>' + opcoes.map(o => `<option>${o.replace(/</g, '&lt;')}</option>`).join('');
        if (atual) escrever(sel, atual);
    }

    // ---------- Pessoas (Select2) ----------
    function configurarPessoas() {
        $$('.person select option').forEach(o => { if (o.textContent.trim().startsWith('Selecione')) o.value = ''; });
        if (!window.hubPessoa) return;
        // Busca digitando direto no campo: componente único (hub-pessoa.js), mesmo endpoint e mesmo valor gravado
        $$('.person select').forEach(sel => {
            const box = sel.closest('.person');
            const rotulo = box.id && $(`label[for="${CSS.escape(box.id)}"]`);
            if (rotulo) sel.setAttribute('aria-label', rotulo.childNodes[0].textContent.trim());
            window.hubPessoa.montar(sel, { url: urls.pessoas, aoEscolher: () => atualizarPessoa(box), aoLimpar: () => atualizarPessoa(box) });
        });
    }

    // ---------- Splits ----------
    const totalOportunidade = () => paraNumero(($('[data-campo="expectedAmountBRL"]') || {}).value) || 0;

    // Texto vindo do banco exibido como texto (nunca como HTML)
    const textoSeguro = v => String(v ?? '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');
    function renderSplits() {
        const tb = $('#tb-split tbody');
        if (!tb) return;
        const total = totalOportunidade();
        let soma = 0;
        tb.innerHTML = splits.map((s, i) => {
            soma += Number(s.splitAmount) || 0;
            const pct = total ? ((Number(s.splitAmount) || 0) / total * 100).toFixed(2) : '—';
            return `<tr data-linha="${i}"><td>${i + 1}</td><td>${textoSeguro(s.splitLeaderNome) || '—'}</td><td>${textoSeguro(s.splitGeography) || '—'}</td><td>${textoSeguro(s.clientServiceLevel1) || '—'}</td>
                <td class="text-end">${formatarMoeda(s.splitAmount) || '—'}</td><td class="text-end">${pct}</td>
                <td class="text-end acao-split"><button type="button" class="btn btn-sm btn-link" data-editar="${i}"><i class="bi bi-pencil"></i></button>
                <button type="button" class="btn btn-sm btn-link text-danger" data-remover="${i}"><i class="bi bi-trash"></i></button></td></tr>`;
        }).join('');
        $('#split-vazio') && $('#split-vazio').classList.toggle('d-none', splits.length > 0);
        if (pronto && subStepTravado()) $$('button', tb).forEach(b => { b.disabled = true; b.dataset.travaNa = '1'; });
        $('#soma-v').textContent = formatarMoeda(soma);
        $('#soma-t').textContent = formatarMoeda(total);
        const barra = $('#soma-p'), st = $('#soma-st');
        barra.style.width = (total ? Math.min(100, soma / total * 100) : 0) + '%';
        const ok = total > 0 && Math.abs(soma - total) < 0.005;
        barra.style.background = ok ? 'var(--verde)' : soma > total ? 'var(--erro)' : 'var(--alerta)';
        st.innerHTML = !splits.length ? '' : ok ? '<span class="text-success"><i class="bi bi-check-circle"></i> Confere</span>'
            : `<span style="color:${soma > total ? 'var(--erro)' : 'var(--alerta)'}"><i class="bi bi-exclamation-triangle"></i> Diferença ${formatarMoeda(total - soma)}</span>`;
    }

    // Split Percentage = Split Amount / Total x 100, 2 casas (a API recalcula ao gravar)
    function percentualSplit(valor) {
        const total = totalOportunidade(), v = Number(valor);
        return total > 0 && valor !== null && valor !== undefined && valor !== '' && !isNaN(v) ? Math.round(v / total * 10000) / 100 : null;
    }
    function atualizarSplitCalculos() {
        const pct = $('[data-campo="split.splitPercentage"]'), valor = $('[data-campo="split.splitAmount"]');
        if (pct && valor) { const p = percentualSplit(paraNumero(valor.value)); pct.value = p === null ? '' : p.toFixed(2).replace('.', ','); }
        const csl3 = $('[data-campo="split.clientServiceLevel3"]'), acesso = $('[data-campo="split.accessType"]');
        if (!acesso) return;
        const caixa = acesso.closest('.campo');
        let aviso = caixa && $('.aviso-acesso', caixa);
        const ma = csl3 && /^m&a$/i.test((csl3.value || '').trim());
        if (ma && !aviso && caixa) {
            caixa.insertAdjacentHTML('beforeend', '<div class="aviso-acesso form-text text-warning">Client Service Level 3 = M&amp;A: confirme o Access Type. No fluxo atual, mantenha Default.</div>');
        } else if (!ma && aviso) aviso.remove();
    }

    function abrirSplit(i) {
        splitEditando = i;
        const s = i >= 0 ? splits[i] : {};
        camposSplit().forEach(el => { el.classList.remove('is-invalid'); const c = el.dataset.campo.slice(6); escrever(el, lerDoObjeto(s, c, el)); });
        const acesso = $('[data-campo="split.accessType"]');
        if (acesso && !acesso.value) escrever(acesso, 'Default');
        if (i < 0) padrao('split.splitGeography', 'Brazil');
        const entidade = $('[data-campo="split.contractingEntity"]'), cliente = $('[data-campo="cliente"]');
        if (entidade && cliente && !entidade.value) entidade.value = cliente.value;
        atualizarCascatas();
        atualizarSplitCalculos();
        $('#drawer-t').textContent = i >= 0 ? `Split ${i + 1}${s.splitLeaderNome ? ' · ' + s.splitLeaderNome : ''}` : 'Nova split';
        aplicarCondicoes();
        bootstrap.Offcanvas.getOrCreateInstance('#drawer').show();
        emitir('hub:split-aberta', { split: s, indice: i, somenteLeitura: cfg.modo === 'detalhes' });
        // coleções não montadas ficariam com os itens da split aberta antes: não deixa gravar esta split
        if ($('#btn-salvar-split')) $('#btn-salvar-split').disabled = falhaNoEvento;
    }
    function salvarSplit() {
        const invalidos = camposSplit().filter(el => el.tagName === 'INPUT' && !el.checkValidity());
        camposSplit().forEach(el => el.classList.toggle('is-invalid', invalidos.includes(el)));
        if (invalidos.length) { invalidos[0].focus(); return; }   // percentuais 0 a 100, valores >= 0
        const s = {};
        camposSplit().forEach(el => gravarNoObjeto(s, el.dataset.campo.slice(6), ler(el)));
        // Fora da tela: mantém o que estava gravado na split
        if (splitEditando >= 0) ['localClientServiceLevel5', 'localClientServiceLevel6'].forEach(k => { s[k] = splits[splitEditando][k]; });
        s.splitPercentage = percentualSplit(s.splitAmount);
        // outros scripts completam a split (coleções); preventDefault() mantém o painel aberto
        if (!emitir('hub:split-salvando', { split: s, indice: splitEditando }, true)) return;
        // complemento falhou: as coleções que já estavam na split não podem se perder
        if (falhaNoEvento && splitEditando >= 0) Object.keys(splits[splitEditando]).forEach(k => { if (!(k in s)) s[k] = splits[splitEditando][k]; });
        if (splitEditando >= 0) splits[splitEditando] = s; else splits.push(s);
        alterado = true;
        bootstrap.Offcanvas.getOrCreateInstance('#drawer').hide();
        renderSplits();
    }

    // ---------- Navegação (sub-abas 0..4 da aba 0, depois abas 1..3) ----------
    const seq = [[0, 0], [0, 1], [0, 2], [0, 3], [0, 4], [1, null], [2, null], [3, null], [4, null]];
    const PRIMEIRA_ABA_POS_SUBMIT = 5;
    let pos = 0;
    function ir(p, sequencia) {
        // Anterior/Próximo pulam as abas não aplicáveis; o clique na aba abre qualquer uma
        if (sequencia) {
            const ap = aplicabilidade(contextoTela());
            const naoAplicavel = i => seq[i][1] === null ? !ap.abas[seq[i][0]] : SUB_STEPS_NA.includes(String(seq[i][1])) && ap.subStepsNA;
            const passo = p >= pos ? 1 : -1;
            let i = p;
            while (i >= 0 && i < seq.length && naoAplicavel(i)) i += passo;
            p = i >= 0 && i < seq.length ? i : pos;
        }
        pos = Math.max(0, Math.min(seq.length - 1, p));
        const [a, s] = seq[pos];
        $$('[data-aba]').forEach(b => b.classList.toggle('active', +b.dataset.aba === a));
        $$('[data-aba-pane]').forEach(x => x.classList.toggle('d-none', +x.dataset.abaPane !== a));
        if (s !== null) {
            $$('.st').forEach(x => x.classList.toggle('ativo', +x.dataset.step === s));
            $$('[data-step-pane]').forEach(x => x.classList.toggle('d-none', +x.dataset.stepPane !== s));
        }
        // nome da aba sem o número e sem o contador de erros
        const soTexto = el => el ? Array.from(el.childNodes).filter(n => n.nodeType === 3).map(n => n.textContent).join('') : '';
        const nomeAtual = s !== null ? ($(`.st[data-step="${s}"] .st-l`) || {}).textContent : soTexto($(`[data-aba="${a}"]`));
        if ($('#pos')) $('#pos').textContent = `${pos + 1} de ${seq.length} · ${(nomeAtual || '').trim()}`;
        window.scrollTo({ top: 0, behavior: 'smooth' });
    }

    // ---------- Erros do submit (422) ----------
    function limparErros() {
        $$('.is-invalid').forEach(x => x.classList.remove('is-invalid'));
        $$('.msg-err').forEach(x => x.remove());
        $$('.aba-err,.st-err').forEach(x => { x.classList.add('d-none'); x.textContent = ''; });
    }
    // Campo escondido pela condição de exibição, pelo perfil ou com a seção inteira escondida (não vale para aba ou step inativo)
    const escondidoPorCondicao = el => !!el.closest('[data-exibir-se].d-none, .oculto-perfil, .oculto-executivo, section.bloco.d-none');
    // Devolve o texto das pendências em campos escondidos, para o aviso citar o campo (sem marca na tela)
    function mostrarErros(erros) {
        limparErros();
        const porAba = {}, porStep = {}, ocultos = [], itens = [];
        let primeiro = null, primeiroEl = null;
        // 422 da API: [{ id, message }]; 400 do model binding: { "$.campo": ["mensagem"] }
        const lista = Array.isArray(erros) ? erros
            : Object.entries(erros || {}).map(([k, v]) => ({ id: k, message: [].concat(v).join(' ') }));
        lista.forEach(er => {
            const campo = (er.id || er.campo || '').replace(/^\$\./, '').replace(/^\w/, c => c.toLowerCase());
            const m = /^splits(?:\[(\d+)\])?/.exec(campo);
            // Item das grades do KYC-BCK (ex.: pesquisasAdicionais[0].cpf): a posição é a da lista enviada, que descarta as linhas vazias
            const g = /^(pesquisasAdicionais|pesquisasQsa|clientesAdicionais)\[(\d+)\]\.(\w+)$/.exec(campo);
            let el;
            if (m) {
                el = m[1] !== undefined ? $(`#tb-split tr[data-linha="${m[1]}"]`) : $('#soma');
                if (el) el.classList.add('is-invalid');
                if ($('#soma-st')) $('#soma-st').insertAdjacentHTML('beforeend', ` <span class="msg-err d-inline">${er.message || er.mensagem}</span>`);
            } else if (g) {
                const sec = $(`[data-colecao="${g[1]}"]`);
                const linhas = sec ? $$('tbody tr', sec).filter(tr => $$('input', tr).some(i => i.value.trim())) : [];
                const tr = linhas[+g[2]], prop = g[3].replace(/^\w/, c => c.toLowerCase());
                el = tr && $(`[data-item="${prop}"], [data-qsa="${prop}"]`, tr);
                const rotulo = sec && ($('.bloco-t', sec) || {}).textContent;
                const linhaTela = tr ? $$('tbody tr', sec).indexOf(tr) + 1 : +g[2] + 1;
                itens.push(`${(rotulo || g[1]).trim()}, linha ${linhaTela}: ${er.message || er.mensagem}`);
                if (!el) return;
                el.classList.add('is-invalid');
                const td = el.closest('td');
                if (td) { $$('.msg-err', td).forEach(x => x.remove()); td.insertAdjacentHTML('beforeend', `<div class="msg-err">${er.message || er.mensagem}</div>`); }
            } else {
                el = $(`[data-campo="${campo}"]`) || $(`[data-campo="${campo.replace(/Email$/, 'Nome')}"]`) || $(`[data-erro-campo="${campo}"]`);
                // Erro da grade inteira do KYC-BCK (ex.: pesquisasAdicionais sem a Função): mensagem embaixo da grade
                const grade = !el && $(`[data-colecao="${campo}"]`);
                if (grade) {
                    grade.insertAdjacentHTML('beforeend', `<div class="msg-err">${er.message || er.mensagem}</div>`);
                    itens.push(er.message || er.mensagem);
                    const pa = grade.closest('[data-aba-pane]');
                    if (pa) porAba[pa.dataset.abaPane] = (porAba[pa.dataset.abaPane] || 0) + 1;
                    if (primeiro === null && pa) { primeiro = seq.findIndex(q => q[0] === +pa.dataset.abaPane); primeiroEl = grade; }
                    return;
                }
                if (!el) return;
                if (escondidoPorCondicao(el)) {
                    const rotulo = ((el.closest('.campo') || el).querySelector('label') || {}).textContent;
                    ocultos.push(`${(rotulo || campo).replace(/\*/g, '').trim()}: ${er.message || er.mensagem}`);
                    return;
                }
                el.classList.add('is-invalid');
                const c = el.closest('.campo');
                if (c) c.insertAdjacentHTML('beforeend', `<div class="msg-err">${er.message || er.mensagem}</div>`);
            }
            if (!el) return;
            const pa = el.closest('[data-aba-pane]'), ps = el.closest('[data-step-pane]');
            if (pa) porAba[pa.dataset.abaPane] = (porAba[pa.dataset.abaPane] || 0) + 1;
            if (ps) porStep[ps.dataset.stepPane] = (porStep[ps.dataset.stepPane] || 0) + 1;
            if (primeiro === null && pa) { primeiro = seq.findIndex(q => q[0] === +pa.dataset.abaPane && (ps ? q[1] === +ps.dataset.stepPane : true)); primeiroEl = el; }
        });
        Object.entries(porAba).forEach(([a, n]) => { const b = $(`[data-aba="${a}"] .aba-err`); if (b) { b.textContent = n; b.classList.remove('d-none'); } });
        Object.entries(porStep).forEach(([s, n]) => { const b = $(`.st[data-step="${s}"] .st-err`); if (b) { b.textContent = n; b.classList.remove('d-none'); } });
        if (primeiro !== null && primeiro >= 0) ir(primeiro);
        if (primeiroEl && primeiroEl.scrollIntoView) primeiroEl.scrollIntoView({ block: 'center' });
        // erro dentro de um bloco fechado do Get to Green: abre o bloco
        const bloco = primeiroEl && primeiroEl.closest('.accordion-collapse:not(.show)');
        if (bloco && window.bootstrap) bootstrap.Collapse.getOrCreateInstance(bloco, { toggle: false }).show();
        const semPonto = l => l.map(x => String(x).replace(/\.+$/, ''));
        return (itens.length ? ` ${semPonto(itens).join('; ')}.` : '') + (ocultos.length ? ` Pendência em campo não visível: ${semPonto(ocultos).join('; ')}.` : '');
    }
    // Números fora da faixa (min/max da tela) param antes de ir ao servidor
    function numerosInvalidos() {
        return $$('.conteudo input[type="number"]').filter(el => !escondidoPorCondicao(el) && !el.checkValidity())
            .map(el => ({ id: el.dataset.campo, message: 'Valor fora da faixa permitida.' }));
    }

    // ---------- Eventos para os outros JS da tela ----------
    // Exceção em um ouvinte não chega a quem disparou: vai para window 'error'. Sem isto o salvar seguia sem o dado e sem aviso.
    let falhaNoEvento = false;
    let falhouAoCarregar = false;
    function emitir(nome, detail, cancelavel) {
        const erros = [];
        const escuta = e => erros.push(e.message);
        window.addEventListener('error', escuta);
        let seguir = true;
        try { seguir = document.dispatchEvent(new CustomEvent(nome, { detail, cancelable: !!cancelavel })); }
        catch (e) { erros.push(e.message); }
        finally { window.removeEventListener('error', escuta); }
        falhaNoEvento = erros.length > 0;
        if (falhaNoEvento) {
            console.error(`[HUB] Falha em um complemento da tela (${nome}):`, erros);
            aviso('warning', 'Uma parte da tela não pôde ser processada. Confira os dados antes de continuar e avise o suporte.');
        }
        return seguir;
    }

    // ---------- Ações ----------
    function aviso(tipo, texto) {
        if (window.Swal) return Swal.fire({ icon: tipo, text: texto, confirmButtonText: 'OK' });
        alert(texto);
    }
    async function confirmar(texto, botao) {
        if (!window.Swal) return confirm(texto);
        const r = await Swal.fire({ icon: 'question', text: texto, showCancelButton: true, confirmButtonText: botao, cancelButtonText: 'Voltar' });
        return r.isConfirmed;
    }
    async function comTrava(fn) {
        if (ocupado || travado) return;
        ocupado = true;
        $$('#btn-salvar, #btn-prox, #btn-sub').forEach(b => b.disabled = true);
        try { return await fn(); }
        catch (e) { console.error('[HUB] Erro na tela ao gravar:', e); aviso('error', 'Ocorreu um erro na tela e a operação não foi concluída. Atualize a página (F5) e tente novamente.'); }
        finally { ocupado = false; aplicarTipo(); }
    }

    async function salvarRascunho(avancar) {
        if (!pronto) { aviso('info', 'Aguarde o carregamento da solicitação.'); return false; }
        limparErros();
        const inval = numerosInvalidos().concat(datasInvalidas());
        if (inval.length) { const extra = mostrarErros(inval); aviso('warning', 'Corrija os campos marcados.' + extra); return false; }
        // Sempre POST: o IIS do portal (WebDAV) rejeita PUT e DELETE; o controller decide create/update pelo id
        const r = await http('POST', urls.salvar, coletar());
        if (r.ok) {
            const d = dadosDe(r);
            ultimoLido = d || ultimoLido;
            // valores que o servidor calcula ou restaura (status, validação do DRMS, ID)
            if (d) {
                ['statusCriacaoOportunidade', 'statusAtendimento', 'validacaoDrmsHub'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el && c in d) escrever(el, d[c]); });
                if ('oportunidadeJaCriada' in d) jaCriadaGravada = d.oportunidadeJaCriada;
                const idOp = $('[data-campo="jupiterOpportunityId"]');
                if (idOp && 'jupiterOpportunityId' in d) { idOp.value = d.jupiterOpportunityId || ''; sincronizarNumero('jupiterOpportunityId'); cabecalhoId(d.jupiterOpportunityId); }
                const gup = $('[data-campo="gup"]');
                if (gup && 'gup' in d) gup.value = d.gup || '';
                // DCCS (24/11): a API mantém o que o perfil não altera; a tela relê resposta, Número e Link e recalcula a trava da resposta
                if ('dccsExistente' in d) {
                    dccsCarregado = { nao: /^não$/i.test(String(d.dccsExistente || '').trim()), numero: d.numeroDCCs != null && String(d.numeroDCCs) !== '' };
                    ['dccsExistente'].concat(DADOS_DCCS).forEach(c => { const el = $(`[data-campo="${c}"]`); if (el && c in d) escrever(el, lerDoObjeto(d, c, el)); });
                }
                aplicarEtapas();
                aplicarPendenteEt(d);
            }
            if (!id && d && d.id) {
                id = d.id;
                history.replaceState(null, '', `${urls.editar}/${id}`);
                cfg.modo = 'editar';
                document.body.classList.add('modo-editar');
                if ($('#form-numero')) $('#form-numero').textContent = '#' + id;
                // Cabeçalho (solicitante, criação, ID) só aparece depois de criada
                if (d.criadoPorEmail && $('#cab-solicitante')) $('#cab-solicitante').textContent = d.criadoPorEmail;
                if (d.createdDate && $('#cab-criada')) $('#cab-criada').textContent = window.hubDatas.dataHora(d.createdDate);
                if ($('.cab-info-linha')) $('.cab-info-linha').classList.remove('d-none');
                emitir('hub:solicitacao-criada', { id });
            }
            alterado = false;
            if ($('#salvo')) $('#salvo').innerHTML = `<i class="bi bi-cloud-check"></i> ${posSubmit ? 'Salvo' : 'Rascunho salvo'} às ${window.hubDatas.horaAgora()}`;
            if ($('#badge-st') && !posSubmit) { $('#badge-st').textContent = 'Rascunho'; $('#badge-st').className = 'badge-st st-rasc'; }
            if (!posSubmit) aplicarIdIntegracao(null);
            aplicarStageInicial();
            if (avancar) {
                // Descrições PT e EN obrigatórias na aba aberta (27/11): o Executivo é avisado e fica na aba (o salvar já gravou)
                const faltam = ehHub ? [] : ['descricaoOportunidadePt', 'descricaoOportunidadeIngles'].filter(c => {
                    const el = $(`[data-campo="${c}"]`), pane = el && el.closest('[data-aba-pane]');
                    if (!el || !pane || pane.classList.contains('d-none') || !el.offsetParent || el.disabled) return false;
                    const rot = el.closest('.campo') && $('.form-label', el.closest('.campo'));
                    const exigido = !!rot && $$('.req', rot).some(m => !m.classList.contains('d-none') && getComputedStyle(m).display !== 'none');
                    return exigido && !String(el.value || '').trim();
                });
                if (faltam.length) {
                    const extra = mostrarErros(faltam.map(c => ({ id: c, message: 'Obrigatório: preencha antes de continuar.' })));
                    aviso('warning', 'Alterações salvas. Preencha as descrições da oportunidade em português e em inglês antes de continuar.' + extra);
                    return true;
                }
                const antes = pos;
                ir(soAbasPosSubmit() ? Math.max(pos + 1, PRIMEIRA_ABA_POS_SUBMIT) : pos + 1, true);
                if (pos === antes) aviso('info', posSubmit ? 'Alterações salvas. Não há próxima etapa aplicável.' : 'Rascunho salvo. Não há próxima etapa aplicável; use Submeter.');
            }
            return true;
        }
        tratarErro(r);
        return false;
    }

    async function submeter() {
        if (!pronto) { aviso('info', 'Aguarde o carregamento da solicitação.'); return false; }
        limparErros();
        const inval = numerosInvalidos().concat(datasInvalidas(true));
        if (inval.length) { const extra = mostrarErros(inval); aviso('warning', 'Corrija os campos marcados.' + extra); return; }
        const r = await http('POST', urls.submeter, coletar());
        if (r.ok) {
            const d = dadosDe(r);
            alterado = false;
            await aviso('success', 'Solicitação submetida.');
            location.href = `${urls.detalhes}/${(d && d.id) || id}`;
            return;
        }
        tratarErro(r);
    }

    async function excluir() {
        if (!id) return;
        const modal = bootstrap.Modal.getOrCreateInstance('#modal-excluir');
        $('#excluir-nome').textContent = '#' + id;
        $('#btn-confirma-excluir').onclick = async () => {
            const r = await http('POST', `${urls.excluir}/${id}`);
            modal.hide();
            if (r.ok) { alterado = false; location.href = `${urls.lista}?msg=excluida`; return; }
            tratarErro(r);
        };
        modal.show();
    }

    function tratarErro(r) {
        const msg = (r.dados && (r.dados.message || r.dados.mensagem)) || 'Não foi possível concluir a operação.';
        if (r.status === 422 || r.status === 400) { const extra = mostrarErros(r.dados && r.dados.errors); aviso('warning', msg + extra); return; }
        if (r.status === 409) return aviso('info', (r.dados && r.dados.message) || 'Esta solicitação não pode ser alterada.');
        if (r.status === 404) return aviso('error', 'Solicitação não encontrada.');
        if (r.status === 401 || r.status === 403) return aviso('error', 'Sessão expirada ou sem permissão. Entre novamente no portal.');
        if (r.status === 0) return aviso('error', 'Sem conexão com o servidor. Tente novamente.');
        aviso('error', msg);
    }

    // ---------- Número da Oportunidade ----------
    // Dois campos na tela para o mesmo dado: Número da Oportunidade (Dados Gerais) e ID Oportunidade (retorno)
    function sincronizarNumero(origem) {
        const de = $(`[data-campo="${origem}"]`), para = $(`[data-campo="${origem === 'jupiterOpportunityId' ? 'numeroOportunidade' : 'jupiterOpportunityId'}"]`);
        if (de && para) para.value = de.value;
    }
    // Cabeçalho mostra só o número gravado
    const cabecalhoId = v => { if ($('#cab-id-integracao')) $('#cab-id-integracao').textContent = v || '—'; };
    // Sub-steps 2 a 5 opcionais (mesma regra de HUBEtapas.FluxoReduzido)
    const fluxoReduzido = () => aplicabilidade(contextoTela()).subStepsNA;
    // Sub-steps Não aplicável (2 a 4): somente leitura para quem não é HUB, como a aba Não aplicável (a API mantém o gravado)
    const SUB_STEPS_NA = ['1', '2', '3'];
    const subStepTravado = () => !ehHub && fluxoReduzido();
    function aplicarSubSteps() {
        const na = fluxoReduzido();
        SUB_STEPS_NA.forEach(s => {
            const pane = $(`[data-step-pane="${s}"]`);
            if (!pane) return;
            pane.classList.toggle('aba-nao-aplicavel', na);
            if (!ehHub) travarAbaNaoAplicavel(pane, na);
        });
        // destravar devolve o que o Framework Agreement trava (Parent x Child)
        if (!na && !ehHub) aplicarFramework();
        $$('.st').forEach(x => {
            // Related Details (sub-step 5) segue aplicável (homologação de 12/11)
            if (!SUB_STEPS_NA.includes(x.dataset.step)) return;
            x.classList.toggle('nao-aplicavel', na);
            const t = $('.aba-na', x);
            if (na && !t) x.insertAdjacentHTML('beforeend', '<span class="aba-na badge bg-secondary ms-1">Não aplicável</span>');
            if (!na && t) t.remove();
        });
        // os obrigatórios destes sub-steps deixam de valer: os asteriscos somem junto
        $$('[data-step-pane]:not([data-step-pane="0"]) .req, #drawer .req').forEach(r => r.classList.toggle('d-none', na));
        avisarSubSteps(na);
    }
    // Quem não é HUB é avisado de que os sub-steps Não aplicável não são gravados (a API mantém o valor já gravado)
    function avisarSubSteps(na) {
        const ativo = na && !ehHub && cfg.modo !== 'detalhes' && !travado && !soAbasPosSubmit();
        const campo = aplicabilidade(contextoTela()).perguntaJaCriada ? 'oportunidadeJaCriada' : 'tipoRequisicao';
        const caixa = ($(`[data-campo="${campo}"]`) || { closest: () => null }).closest('.campo');
        const atual = $('.aviso-substeps');
        if (atual && (!ativo || atual.parentElement !== caixa)) atual.remove();
        if (ativo && caixa && !$('.aviso-substeps', caixa))
            caixa.insertAdjacentHTML('beforeend', '<div class="aviso-substeps form-text text-warning" role="status"><i class="bi bi-exclamation-triangle" aria-hidden="true"></i> Basic Information, Split Information e Opportunity Details ficam Não aplicável: o que for preenchido nelas não será gravado.</div>');
    }

    // ---------- Regras entre campos ----------
    // Sem Tipo de solicitação o resto do formulário fica bloqueado (o rascunho não exige o tipo na API)
    function aplicarTipo() {
        const tipo = $('[data-campo="tipoRequisicao"]');
        if (!tipo || cfg.modo === 'detalhes' || travado) return;
        if (posSubmit) { $$('#btn-salvar, #btn-prox').forEach(b => b.disabled = false); return; }
        const livre = !!tipo.value;
        const conteudo = $('.conteudo');
        if (conteudo) { conteudo.inert = !livre; conteudo.classList.toggle('bloqueado', !livre); }
        $$('#btn-salvar, #btn-prox, #btn-sub').forEach(b => b.disabled = !livre);
        if ($('#aviso-tipo')) $('#aviso-tipo').classList.toggle('d-none', livre);
    }
    // Engagement filho e Aditivo (24/11): Opportunity Type = Expand, sem troca na tela, no rascunho (a API grava Expand no rascunho) ou quando a
    // Central troca o Tipo de uma submetida. Detalhes e submetida mostram o valor gravado; no fluxo reduzido o Basic Information não se aplica
    const TIPOS_EXPAND = ['Engagement filho', 'Aditivo'];
    let tipoTrocadoNaTela = false;
    function aplicarOpportunityTypeDoTipo() {
        const g = $('[data-campo="opportunityType"]');
        if (!g) return;
        const fixo = TIPOS_EXPAND.includes(tipoSolicitacao()) && cfg.modo !== 'detalhes' && !travado && (!posSubmit || ((ehHub || aba1PeloExecutivo) && tipoTrocadoNaTela))
            && !aplicabilidade(contextoTela()).subStepsNA;
        g.classList.toggle('seg-fixo', fixo);
        g.setAttribute('aria-disabled', String(fixo));
        g.title = fixo ? 'Engagement filho e Aditivo: o Opportunity Type é sempre Expand.' : '';
        // Nota visível (UX 25/11): com a trava, o motivo; ao sair de Engagement filho ou Aditivo com Expand, pede para conferir
        const caixa = g.closest('.campo');
        let nota = caixa && $('.nota-seg-fixo', caixa);
        if (caixa && !nota) { caixa.insertAdjacentHTML('beforeend', '<div class="nota-seg-fixo form-text d-none"><i class="bi bi-lock" aria-hidden="true"></i> <span></span></div>'); nota = $('.nota-seg-fixo', caixa); }
        const veioDoTipo = !fixo && g.dataset.eraFixo === '1' && ler(g) === 'Expand';
        if (nota) {
            nota.classList.toggle('d-none', !fixo && !veioDoTipo);
            $('i', nota).className = fixo ? 'bi bi-lock' : 'bi bi-exclamation-circle';
            $('span', nota).textContent = fixo ? 'Sempre Expand no Engagement filho e no Aditivo.' : 'O Expand veio do Tipo de solicitação anterior: confira o Opportunity Type.';
        }
        if (fixo) g.dataset.eraFixo = '1';
        if (!fixo) return;
        const ops = $$('.seg-op', g), expand = ops.find(o => !o.dataset.valor && o.textContent.trim() === 'Expand');
        if (!expand || expand.classList.contains('on')) return;
        ops.forEach(o => { if (o.dataset.valor) o.remove(); else o.classList.toggle('on', o === expand); });
        alterado = true;
        g.dispatchEvent(new Event('change', { bubbles: true }));   // Predecessor Opportunity aparece com Expand
    }
    // Mensagens que só aparecem quando o campo indicado está respondido com Sim
    function aplicarCondicoes() {
        aplicarOpportunityTypeDoTipo();
        $$('[data-exibir-se]').forEach(m => {
            const c = $(`[data-campo="${m.dataset.exibirSe}"]`);
            const v = c ? String(ler(c) ?? '').trim() : '';
            const regra = m.dataset.exibirValor ? new RegExp(m.dataset.exibirValor, 'i') : /^(sim|yes)$/i;
            // campo oculto pelo perfil (data-visivel-perfil) continua oculto mesmo com a condição atendida
            m.classList.toggle('d-none', m.classList.contains('oculto-perfil') || !regra.test(v));
        });
        // "A oportunidade já foi criada?" depende de dois campos (Tipo e Abertura de novo engagement)
        if (!aplicabilidade(contextoTela()).perguntaJaCriada)
            ['oportunidadeJaCriada', 'numeroOportunidade'].forEach(c => { const el = $(`[data-campo="${c}"]`), cx = el && el.closest('[data-exibir-se]'); if (cx) cx.classList.add('d-none'); });
        // Engagement filho (24/11): a Central cria a oportunidade do filho; a pergunta só aparece se já estiver respondida Sim (a API não a exige)
        // (com Sim gravado, continua visível mesmo trocada para Não, para poder voltar sem recarregar)
        else if (tipoSolicitacao() === 'Engagement filho' && !ehSim(valorDe('oportunidadeJaCriada')) && !ehSim(jaCriadaGravada)) {
            const el = $('[data-campo="oportunidadeJaCriada"]'), cx = el && el.closest('[data-exibir-se]');
            if (cx) cx.classList.add('d-none');
        }
        // Engagement filho (validação de 24/11): Dados Gerais que o Executivo não vê no rascunho (dicionário, "Oculto ao executivo
        // quando"). Os valores continuam no formulário e vão no salvar; Detalhes, submetida e a Central ficam como antes.
        // Submetida com Pendente Engagement Team (26/11): visíveis e bloqueados para o executivo (com o Tipo gravado ou o da tela); a API mantém o gravado
        $$('[data-oculto-executivo-se]').forEach(m => {
            const c = $(`[data-campo="${m.dataset.ocultoExecutivoSe}"]`);
            const v = c ? String(ler(c) ?? '').trim() : '';
            const oculto = !ehHub && cfg.modo !== 'detalhes' && !posSubmit && new RegExp(m.dataset.ocultoExecutivoValor).test(v);
            const gravado = String((ultimoLido || {})[m.dataset.ocultoExecutivoSe] ?? '').trim();
            const daCentral = aba1PeloExecutivo && cfg.modo !== 'detalhes' && (new RegExp(m.dataset.ocultoExecutivoValor).test(v) || new RegExp(m.dataset.ocultoExecutivoValor).test(gravado));
            m.classList.toggle('trava-filho', daCentral);
            $$('input, select, textarea, button', m).forEach(x => {
                if (daCentral && !x.disabled) { x.disabled = true; x.dataset.travaFilho = '1'; }
                else if (!daCentral && x.dataset.travaFilho) { x.disabled = false; delete x.dataset.travaFilho; }
            });
            m.title = daCentral ? 'Engagement filho: este dado é preenchido pela Central de Cadastro.' : '';
            m.classList.toggle('oculto-executivo', oculto);
            if (oculto) m.classList.add('d-none');
            else if (!m.hasAttribute('data-exibir-se') && !m.classList.contains('oculto-perfil')) m.classList.remove('d-none');
        });
        notaDadosGerais();
        // Seção cujos campos estão todos ocultos (ex.: DRMS existente com a resposta Não) some junto
        $$('.aba-pane section.bloco').filter(b => !b.classList.contains('oculto-perfil')).forEach(b => {
            const itens = $$(':scope > .row > *', b);
            if (itens.length) b.classList.toggle('d-none', itens.every(x => x.classList.contains('d-none')));
        });
        aplicarDccs();
    }
    // ---------- Independência: "DCCS existente?" (17/11, ajustado em 18/11) ----------
    // Sim: o Executivo informa o Número DCCS (até a Central finalizar o DCCS) e anexa o DCCS - Resultado, os dois obrigatórios para finalizar.
    // Não: a Central abre o DCCS (Número, datas, Analista e Link do DCCS); descrições PT e EN obrigatórias para finalizar, exceto com o cliente
    // no DESC. Condição marcada continua exigindo os Dados DCCS (com o cliente no DESC, informados pelo Executivo; ver aplicarDccs). Trocar a
    // resposta não apaga nada. A API confere tudo (HUBCamposRestritos, HUBFinalizacao, HUBOpportunityRules.DccsDoExecutivoPendentes).
    function condicaoMarcada() {
        const c = $('[data-campo="condicoesIndependencia"]');
        return !!c && $$('input:checked', c).some(i => i.parentElement.textContent.trim() !== NENHUMA_CONDICAO);
    }
    function marcaFinalizar(campo, obrigatorio, paraTodos) {
        const el = $(`[data-campo="${campo}"]`), rot = el && el.closest('.campo') && $('.form-label', el.closest('.campo'));
        if (!rot) return;
        let m = $('.req-fin', rot);
        if (!m && obrigatorio) { rot.insertAdjacentHTML('beforeend', ' <span class="req req-fin" title="Obrigatório para finalizar a aba">*</span>'); m = $('.req-fin', rot); }
        if (m) { m.classList.toggle('d-none', !obrigatorio); m.classList.toggle('req-todos', !!paraTodos); }
    }
    // Resposta "DCCS existente?" (24/11): carregada com Não e com o Número DCCS gravado, só a Central troca (a API mantém o gravado)
    let dccsCarregado = { nao: false, numero: false };
    // Cliente no DESC, Não e condição marcada (25/11, documento da gestão): o Executivo edita os cinco dados do DCCS até a Central finalizar o
    // DCCS, obrigatórios para submeter e para finalizar (a API não deixa apagar um valor gravado); com o cliente no DESC e Não, as descrições
    // não são exigidas
    const DADOS_DCCS = ['numeroDCCs', 'dataInicioDCCs', 'dataFimDCCs', 'analistaDCCs', 'linkDccs'];
    function marcaSubmit(campo, obrigatorio) {
        const el = $(`[data-campo="${campo}"]`), rot = el && el.closest('.campo') && $('.form-label', el.closest('.campo'));
        if (!rot) return;
        let m = $('.req-sub', rot);
        if (!m && obrigatorio) { rot.insertAdjacentHTML('beforeend', ' <span class="req req-sub" title="Obrigatório para submeter">*</span>'); m = $('.req-sub', rot); }
        if (m) m.classList.toggle('d-none', !obrigatorio);
    }
    function aplicarDccs() {
        const pergunta = $('[data-campo="dccsExistente"]');
        if (!pergunta) return;
        if (!ehHub && dccsCarregado.nao && dccsCarregado.numero) {
            pergunta.disabled = true;
            pergunta.title = 'Resposta Não com o Número DCCS gravado: só a Central de Cadastro altera esta resposta.';
        }
        const resposta = String(ler(pergunta) ?? '').trim().toLowerCase(), sim = resposta === 'sim', nao = resposta === 'não', cond = condicaoMarcada();
        const statusDccs = String(valorDe('statusDccs') ?? '').trim().toLowerCase(), encerrado = statusDccs === 'finalizado' || statusDccs === 'n/a';
        const desc = valorDe('clienteConstaDesc') === true, peloExecutivo = desc && nao && cond;
        // No rascunho os cinco são obrigatórios para submeter (asterisco do envio); na submetida, para finalizar. Aba não aplicável ou DCCS
        // encerrado: o envio não cobra (como a API)
        const submetida = !!(ultimoLido && ultimoLido.statusSolicitacao === 2);
        const pane = pergunta.closest('[data-aba-pane]'), abaNa = !!(pane && pane.classList.contains('aba-nao-aplicavel'));
        const exigeNoEnvio = peloExecutivo && !submetida && !encerrado && !abaNa;
        // Fora desse estado, datas, Analista e Link são só da Central (data-perfil-edicao="central", aplicarPerfil); o Número também do Executivo com Sim
        if (!ehHub) ['numeroDCCs', 'dataInicioDCCs', 'dataFimDCCs', 'analistaDCCs', 'linkDccs'].forEach(c => {
            const el = $(`[data-campo="${c}"]`);
            if (!el) return;
            const alvos = [el].concat($$('input, select, textarea, button', el));
            const doExecutivo = (c === 'numeroDCCs' && sim) || peloExecutivo;
            const livre = doExecutivo && !encerrado && cfg.modo !== 'detalhes' && !travado && !alvos.some(x => x.dataset.travaNa);
            alvos.forEach(x => x.disabled = !livre);
            el.setAttribute('aria-readonly', String(!livre));
            el.title = livre ? '' : doExecutivo && encerrado ? 'DCCS finalizado ou marcado como N/A pela Central de Cadastro.' : 'Somente Central de Cadastro e Administrador alteram este campo.';
        });
        // Link do DCCS: aparece com condição marcada, com Não ou quando já tem valor
        const link = $('[data-campo="linkDccs"]'), caixaLink = link && link.closest('.campo');
        if (caixaLink) caixaLink.classList.toggle('d-none', !(cond || nao || !!String(link.value || '').trim()));
        // Asterisco do Executivo só onde ele edita (DCCS encerrado ou aba não aplicável: sem asterisco para ele)
        const livreExec = !encerrado && !abaNa;
        marcaFinalizar('numeroDCCs', (sim || cond) && !exigeNoEnvio, (sim || peloExecutivo) && livreExec);
        // Condições (18/11): obrigatórias; o Executivo também vê o asterisco (a Central exige para finalizar; não bloqueiam o submit)
        marcaFinalizar('condicoesIndependencia', true, true);
        ['dataInicioDCCs', 'dataFimDCCs', 'analistaDCCs'].forEach(c => marcaFinalizar(c, cond && !exigeNoEnvio, peloExecutivo && livreExec));
        // Link do DCCS (27/11): editável, não obrigatório
        marcaFinalizar('linkDccs', false, false);
        DADOS_DCCS.forEach(c => marcaSubmit(c, exigeNoEnvio && c !== 'linkDccs'));
        // Descrições PT e EN (27/11): obrigatórias sempre que o Número DCCS for (Sim ou condição marcada), além do Não fora do DESC
        const descricoes = (nao && !desc) || sim || cond;
        ['descricaoOportunidadePt', 'descricaoOportunidadeIngles'].forEach(c => { marcaFinalizar(c, descricoes && !exigeNoEnvio, descricoes && livreExec); marcaSubmit(c, exigeNoEnvio); });
        const caixa = pergunta.closest('.campo');
        // Nota ao lado da pergunta, na largura da linha (não na do select)
        let nota = $('.nota-dccs');
        if (caixa && !nota) { caixa.insertAdjacentHTML('afterend', '<div class="col-12 col-xl-9 d-flex align-items-end"><div class="nota-dccs form-text d-none mb-2"><i class="bi bi-info-circle" aria-hidden="true"></i> <span></span></div></div>'); nota = $('.nota-dccs'); }
        if (nota) {
            nota.classList.toggle('d-none', !nao && !sim);
            $('span', nota).textContent = sim
                ? (ehHub ? 'Com DCCS existente: o Executivo informa o Número DCCS, anexa o DCCS - Resultado e preenche as descrições da oportunidade em português e em inglês, obrigatórios para finalizar a aba.'
                    : 'Com DCCS existente: informe o Número DCCS, anexe o DCCS - Resultado e preencha as descrições da oportunidade em português e em inglês (a Central de Cadastro exige para finalizar a aba).')
                : peloExecutivo ? (ehHub ? (encerrado ? 'Cliente no DESC, sem DCCS e com condição marcada: DCCS finalizado ou marcado como N/A; o Executivo não muda mais os dados do DCCS.'
                        : 'Cliente no DESC, sem DCCS e com condição marcada: o Executivo preenche Número, datas, Analista e as descrições da oportunidade em português e em inglês, obrigatórios ' + (exigeNoEnvio ? 'para submeter e ' : '') + 'para finalizar a aba (o Link do DCCS é opcional). Com o Número salvo, só a Central muda o "DCCS existente?".')
                    : encerrado ? 'DCCS finalizado ou marcado como N/A pela Central de Cadastro: os dados do DCCS não mudam mais aqui (para corrigir, peça pelos Comentários).'
                    : cfg.modo === 'detalhes' || abaNa ? 'Cliente no DESC, sem DCCS e com condição marcada: o Executivo preenche os dados do DCCS.'
                    : submetida ? 'Cliente no DESC, sem DCCS e com condição marcada: mantenha Número, Data Início, Data Fim, Analista e as descrições da oportunidade em português e em inglês preenchidos (a Central de Cadastro exige para finalizar a aba; o Link do DCCS é opcional). Um dado salvo pode ser trocado, não apagado. Com o Número salvo, só a Central muda o "DCCS existente?".'
                    : 'Cliente no DESC, sem DCCS e com condição marcada: preencha Número, Data Início, Data Fim, Analista e as descrições da oportunidade em português e em inglês, obrigatórios para submeter (o Link do DCCS é opcional). Um dado salvo pode ser trocado, não apagado. Com o Número salvo, só a Central muda o "DCCS existente?".')
                : desc ? (ehHub ? 'Cliente no DESC e sem DCCS: as descrições da oportunidade não são exigidas; com uma condição marcada, o Executivo preenche os dados do DCCS e as descrições.'
                    : 'Cliente no DESC e sem DCCS: as descrições da oportunidade não são exigidas. Se uma condição se aplicar, marque-a e preencha os dados do DCCS e as descrições.')
                : ehHub ? 'Sem DCCS: a Central de Cadastro abre o DCCS e informa Número, datas, Analista e o Link do DCCS; as descrições da oportunidade em português e em inglês são obrigatórias para finalizar a aba.'
                    : 'Sem DCCS: a Central de Cadastro abre o DCCS e informa o Link do DCCS; preencha as descrições da oportunidade em português e em inglês, que ela exige para finalizar a aba.';
        }
        document.dispatchEvent(new CustomEvent('hub:dccs-alterado', { detail: { sim, nao } }));
    }
    // Status de cada bloco do Get to Green no título da sanfona
    function atualizarChips() {
        $$('[data-status-of]').forEach(ch => {
            const s = $(`select[data-campo="${ch.dataset.statusOf}"]`);
            if (s) { ch.textContent = s.value || 'Not Yet Evaluated'; ch.dataset.v = s.value; }
        });
        atualizarG2gIncompleto();
    }
    // Get to Green: aviso do Júpiter enquanto algum status ou pergunta dos blocos estiver sem resposta
    function atualizarG2gIncompleto() {
        const aviso = $('[data-g2g-incompleto]');
        if (!aviso) return;
        const vazio = el => { const v = ler(el); return v == null || v === '' || (Array.isArray(v) && !v.length); };
        aviso.hidden = !$$('#acc-g2g [data-campo]').filter(el => el.tagName !== 'TEXTAREA').some(vazio);
    }
    // Símbolo dos valores = código da moeda de contratação (3 primeiras letras do texto da lista)
    function atualizarMoeda() {
        const c = ($('[data-campo="contractingCurrency"]') || {}).value || '';
        $$('.cur').forEach(x => x.textContent = c ? c.slice(0, 3) : '$');
    }
    // Carga falhou: a tela não pode gravar por cima do rascunho com campos vazios
    function travar() {
        travado = true;
        const c = $('.conteudo');
        if (c) { c.inert = true; c.classList.add('bloqueado'); }
        $$('#btn-salvar, #btn-prox, #btn-sub, #btn-excluir-ed').forEach(b => b.disabled = true);
    }

    // ---------- Basic Information ----------
    // Probability (23/11): editável. Trocar o Stage sugere o valor do Stage; ao abrir, fica o gravado (vazio recebe a sugestão). A API grava o
    // valor enviado e, vazio, calcula pelo Stage
    const PROBABILIDADE = { 'identified': 0, 'contacted': 0, 'qualified': 10, 'request to propose': 25, 'proposal submitted': 25, 'orals': 50, 'verbal commit': 90, 'closed won': 100 };
    function aplicarProbabilidade(e) {
        const st = $('[data-campo="stage"]'), pr = $('[data-campo="probability"]');
        if (!st || !pr) return;
        if (!(e && e.type === 'change') && pr.value !== '') return;
        const antes = pr.value, s = (st.value || '').trim().toLowerCase();
        pr.value = !s ? '' : s in PROBABILIDADE ? PROBABILIDADE[s] : /^closed/.test(s) ? 0 : '';
        // Valor digitado trocado pela sugestão do Stage: avisa ao lado do campo (some ao digitar)
        const caixa = pr.closest('.campo'), a = caixa && $('.aviso-prob', caixa);
        if (a) a.remove();
        if (caixa && e && e.isTrusted && antes !== '' && String(antes) !== String(pr.value))
            caixa.insertAdjacentHTML('beforeend', `<div class="aviso-prob form-text text-warning">Valor sugerido pelo Stage (antes: ${antes}%).</div>`);
    }
    // Expected Close Date <= Project Start Date <= Project End Date (a API confere de novo)
    function datasInvalidas(cobrarTudo) {
        const d = c => (($(`[data-campo="${c}"]`) || {}).value || '');
        const erros = [], fech = d('expectedCloseDate'), ini = d('expectedStartDate'), fim = d('projectedCloseDate');
        // Rascunho: dado antigo com datas invertidas e não alteradas continua salvando (a API confere no submit)
        const salvo = c => ((ultimoLido || {})[c] || '').toString().substring(0, 10);
        const mudou = (a, b) => cobrarTudo || !ultimoLido || salvo(a) !== d(a) || salvo(b) !== d(b);
        const datasDoProjeto = !cobrarTudo || !fluxoReduzido();
        if (datasDoProjeto && fech && ini && ini < fech && mudou('expectedCloseDate', 'expectedStartDate')) erros.push({ id: 'expectedStartDate', message: 'Project Start Date não pode ser antes da Expected Close Date.' });
        if (datasDoProjeto && ini && fim && fim < ini && mudou('expectedStartDate', 'projectedCloseDate')) erros.push({ id: 'projectedCloseDate', message: 'Project End Date não pode ser antes da Project Start Date.' });
        // KYC-BCK: conclusão do BCK não antes da data da solicitação
        const sol = d('dataInicio'), con = d('dataFim');
        if (sol && con && con < sol && mudou('dataInicio', 'dataFim')) erros.push({ id: 'dataFim', message: 'A data de conclusão do BCK não pode ser antes da data da solicitação.' });
        return erros;
    }

    // Proposal Due Date depois da Expected Close Date: aviso, não bloqueia
    function avisarDatas() {
        const d = c => (($(`[data-campo="${c}"]`) || {}).value || '');
        const avisar = (campo, ativo, texto) => {
            const caixa = ($(`[data-campo="${campo}"]`) || { closest: () => null }).closest('.campo');
            if (!caixa) return;
            const a = $('.aviso-data', caixa);
            if (ativo && !a) caixa.insertAdjacentHTML('beforeend', `<div class="aviso-data form-text text-warning">${texto}</div>`);
            else if (!ativo && a) a.remove();
        };
        const prop = d('opportunityCloseDate'), fech = d('expectedCloseDate');
        avisar('opportunityCloseDate', prop && fech && prop > fech, 'Proposal Due Date posterior à Expected Close Date.');
    }

    // Antes do primeiro salvar o Stage só vai até Request to Propose (a API recusa os demais); depois de salvo, todos
    const STAGES_INICIAIS = ['identified', 'contacted', 'qualified', 'request to propose'];
    function aplicarStageInicial() {
        const st = $('[data-campo="stage"]');
        if (!st || st.tagName !== 'SELECT') return;
        const novo = !id;
        $$('option', st).forEach(op => {
            const fora = novo && op.value !== '' && !STAGES_INICIAIS.includes(op.value.trim().toLowerCase());
            op.disabled = fora;
            op.hidden = fora;
        });
        if (novo && st.value && !STAGES_INICIAIS.includes(st.value.trim().toLowerCase())) { st.value = ''; aplicarProbabilidade({ type: 'change' }); }
        st.title = novo ? 'Antes do primeiro salvar, o Stage vai só até Request to Propose.' : '';
    }

    // ---------- Recurring ----------
    // Recurring = Yes: Total Global Opportunity Amount = Valor anual x anos (somente leitura; a API recalcula ao gravar). No: o valor anual é limpo.
    function aplicarRecurring() {
        const rec = $('[data-campo="recurring"]'), total = $('[data-campo="expectedAmountBRL"]'), anual = $('[data-campo="valorAnualRecorrente"]'), anos = $('[data-campo="recurringAnos"]');
        if (!rec || !total || !anual || !anos || cfg.modo === 'detalhes' || soAbasPosSubmit()) return;
        const sim = /^yes$/i.test(String(ler(rec) ?? '').trim());
        total.readOnly = sim;
        if (sim) total.dataset.calculado = '1'; else delete total.dataset.calculado;
        if (!sim) { anual.value = ''; return; }
        const v = paraNumero(anual.value), a = Number(anos.value) || 0;
        if (v !== null && a > 0) { total.value = formatarMoeda(Math.round(v * a * 100) / 100); renderSplits(); }
    }

    // ---------- Framework Agreement ----------
    // Parent = Yes bloqueia Child (e vice-versa); o bloqueado volta para vazio. A API confere de novo no submit.
    function aplicarFramework() {
        const par = $('[data-campo="isParentFrameworkAgreement"]'), chi = $('[data-campo="isChildFrameworkAgreement"]');
        if (!par || !chi || cfg.modo === 'detalhes' || soAbasPosSubmit()) return;
        const sim = el => /^yes$/i.test((el.value || '').trim());
        [[par, chi], [chi, par]].forEach(([a, b]) => {
            if (sim(a)) { if (b.value) { b.value = ''; alterado = true; } }
        });
        chi.disabled = sim(par);
        par.disabled = sim(chi);
        aplicarCondicoes();
    }

    // ---------- Aplicabilidade das abas (espelho de HUBEtapas na API) ----------
    // Abas: 0 Dados para Oportunidade, 1 KYC-BCK, 2 Independência & Conflitos, 3 Risco-DRMS, 4 Orçamento-PAF.
    // Tipo diferencia maiúsculas: valor antigo parecido ("Client Retention") segue o fluxo completo.
    const ehSim = v => /^sim$/i.test(String(v ?? '').trim()), ehNao = v => /^n[aã]o$/i.test(String(v ?? '').trim());
    function aplicabilidade(c) {
        const cr = c.tipo === 'Client retention', reav = c.tipo === 'Reavaliação do DRMS';
        const reavNao = reav && ehNao(c.abertura);
        // DRMS existente: KYC-BCK, Independência e Risco-DRMS Não aplicável até a Validação do HUB Reprovado (aguardando ou Aprovado).
        // Aditivo e Engagement filho: DRMS existente não desliga nada (o escopo pode mudar). PAF-Engagement não depende da validação.
        const drmsDesliga = ehSim(c.drms) && !/^reprovado$/i.test(String(c.vinculo || '').trim()) && c.tipo !== 'Aditivo' && c.tipo !== 'Engagement filho';
        const perguntaJaCriada = !cr && !reavNao;
        const abas = { 0: true, 1: !reavNao && !drmsDesliga, 2: !cr && !reavNao && !drmsDesliga, 3: !drmsDesliga, 4: !cr && !(reav && !ehSim(c.abertura)) };
        const porTipo = { 1: reavNao, 2: cr || reavNao, 3: false, 4: !abas[4] };
        return {
            abas, perguntaJaCriada,
            motivo: a => abas[a] ? null : porTipo[a] ? 'tipo' : 'drms',
            subStepsNA: !perguntaJaCriada || ehSim(c.jaCriada),
            aguardaVinculo: ehSim(c.drms) && !/^(vinculado|aprovado|reprovado)$/i.test(String(c.vinculo || '').trim()),
            // Aprovado (Vinculado antigo) com a aba Risco desligada pelo DRMS: Risco do cliente e do trabalho desabilitados para todos os perfis
            // (em Aditivo e Engagement filho a aba Risco segue aplicável e os riscos continuam editáveis)
            drmsAprovado: drmsDesliga && /^(aprovado|vinculado)$/i.test(String(c.vinculo || '').trim())
        };
    }
    const valorDe = campo => { const el = $(`[data-campo="${campo}"]`); return el ? ler(el) : null; };
    const tipoSolicitacao = () => (($('[data-campo="tipoRequisicao"]') || {}).value || '').trim();
    const contextoTela = () => ({ tipo: tipoSolicitacao(), abertura: valorDe('aberturaNovoEngagement'), jaCriada: valorDe('oportunidadeJaCriada'),
        drms: valorDe('utilizarDrmsExistente'), vinculo: valorDe('validacaoDrmsHub') });

    // ---------- DRMS existente ----------
    // Sim: Número obrigatório no submit; KYC-BCK, Independência e Risco-DRMS não aplicáveis (visíveis, fora da sequência) até a Validação do HUB Reprovado.
    // Não: o número é apagado (a API também apaga ao gravar); avisa antes e, se o usuário desistir, volta para Sim.
    function aplicarEtapas() {
        const ap = aplicabilidade(contextoTela());
        [1, 2, 3, 4].forEach(a => {
            const b = $(`[data-aba="${a}"]`);
            if (!b) return;
            const na = !ap.abas[a];
            b.classList.toggle('nao-aplicavel', na);
            const pane = $(`[data-aba-pane="${a}"]`);
            if (pane) pane.classList.toggle('aba-nao-aplicavel', na);
            if (pane && !ehHub) travarAbaNaoAplicavel(pane, na);
            b.title = !na ? '' : ap.motivo(a) !== 'drms' ? 'Não aplicável para este Tipo de solicitação.'
                : ap.aguardaVinculo ? 'Não aplicável: DRMS existente aguardando a Validação do HUB.' : 'Não aplicável: será utilizado um DRMS existente.';
            const t = $('.aba-na', b);
            if (na && !t) b.insertAdjacentHTML('beforeend', '<span class="aba-na badge bg-secondary ms-1">Não aplicável</span>');
            if (!na && t) t.remove();
            if (pane) {
                const motivo = ap.motivo(a) !== 'drms' ? 'para este Tipo de solicitação'
                    : ap.aguardaVinculo ? 'enquanto o DRMS existente aguarda a Validação do HUB (se a Central de Cadastro reprovar, a aba volta a valer)'
                    : 'porque será utilizado o DRMS existente aprovado pela Central de Cadastro';
                const texto = `Esta aba não se aplica ${motivo}.` + (ehHub ? '' : ' Os campos ficam somente leitura e o que estiver nela não é gravado.');
                let av = $(':scope > .aviso-aba-na', pane);
                if (na && !av) { pane.insertAdjacentHTML('afterbegin', '<div class="aviso aviso-aba-na" role="status"><i class="bi bi-info-circle" aria-hidden="true"></i> <span></span></div>'); av = $(':scope > .aviso-aba-na', pane); }
                if (na) $('span', av).textContent = texto;
                else if (av) av.remove();
            }
        });
        const validacao = $('[data-campo="validacaoDrmsHub"]');
        if (validacao && validacao.options[0] && !validacao.options[0].value)
            validacao.options[0].textContent = validacao.disabled && ap.aguardaVinculo ? 'Aguardando a validação do HUB' : cfg.modo === 'detalhes' ? '—' : 'Selecione…';
        travarRiscosDrmsAprovado(ap.drmsAprovado);
        // A aba Independência pode ter voltado a valer: o Número DCCS do Executivo depende de "DCCS existente?"
        aplicarDccs();
    }

    // DRMS existente Aprovado: Risco do cliente e Risco do trabalho desabilitados também para o HUB (o valor gravado continua visível).
    // Reabilita só o que esta regra travou.
    function travarRiscosDrmsAprovado(travar) {
        ['riscoCliente', 'riscoTrabalho'].forEach(c => {
            const el = $(`[data-campo="${c}"]`);
            if (!el) return;
            if (travar && !el.disabled) { el.disabled = true; el.dataset.travaDrms = '1'; el.title = 'Não se aplica: será utilizado o DRMS existente aprovado pela Central de Cadastro.'; }
            else if (!travar && el.dataset.travaDrms) {
                delete el.dataset.travaDrms; el.title = '';
                if (cfg.modo !== 'detalhes' && !el.dataset.travaNa) el.disabled = false;
            }
        });
    }

    // Aba não aplicável: somente leitura para quem não é HUB; o gravado continua visível e a API mantém o valor (HUBCamposPorAba).
    // Reabilita só o que ela mesma travou (não mexe no que o perfil, o modo ou o submit travaram).
    function travarAbaNaoAplicavel(pane, na) {
        if (na) $$('input, select, textarea, button', pane).filter(x => !x.disabled && !x.classList.contains('accordion-button')).forEach(x => { x.disabled = true; x.dataset.travaNa = '1'; });
        else $$('[data-trava-na]', pane).forEach(x => { delete x.dataset.travaNa; if (cfg.modo !== 'detalhes' && !x.closest('[data-perfil-edicao="central"]')) x.disabled = false; });
    }

    // Trocar de tipo limpa o número do engagement que deixou de valer (a API também limpa ao gravar)
    const CAMPO_DO_TIPO = { 'Engagement filho': 'numeroEngagementPai', 'Aditivo': 'numeroEngagementAditivo', 'Reavaliação do DRMS': 'numeroEngagementOrigem' };
    let tipoAnterior = '', jaCriadaGravada = null;
    async function trocarTipo() {
        const campoTipo = $('[data-campo="tipoRequisicao"]');
        const sumiu = $(`[data-campo="${CAMPO_DO_TIPO[tipoAnterior.trim()] || '-'}"]`);
        if (sumiu && sumiu.value && campoTipo.value !== tipoAnterior) {
            if (!await confirmar('O número do engagement informado será apagado. Continuar?', 'Apagar')) { escrever(campoTipo, tipoAnterior); aplicarCondicoes(); aplicarTipo(); aplicarEtapas(); return; }
            sumiu.value = '';
        }
        // Troca confirmada (revisão de 25/11: a troca desfeita no Voltar não destrava nem força o Opportunity Type da submetida)
        tipoTrocadoNaTela = true;
        // Abertura de novo engagement só na Reavaliação do DRMS
        if (tipoSolicitacao() !== 'Reavaliação do DRMS' && $('[data-campo="aberturaNovoEngagement"]')) escrever($('[data-campo="aberturaNovoEngagement"]'), '');
        // Client retention e Reavaliação sem novo engagement não têm a pergunta; o número já informado continua no ID Oportunidade
        if (!aplicabilidade(contextoTela()).perguntaJaCriada) escrever($('[data-campo="oportunidadeJaCriada"]'), '');
        // Engagement filho (24/11): a resposta Sim que ainda não foi gravada sai (a gravada continua e aparece)
        else if (tipoSolicitacao() === 'Engagement filho' && ehSim(valorDe('oportunidadeJaCriada')) && !ehSim(jaCriadaGravada)) escrever($('[data-campo="oportunidadeJaCriada"]'), '');
        tipoAnterior = campoTipo.value;
        alterado = true;
        aplicarCondicoes();
        aplicarEtapas();
        aplicarSubSteps();
    }
    // Abertura de novo engagement diferente de Não apaga o número do engagement de origem (a API também apaga ao gravar)
    let aberturaAnterior = '';
    async function trocarAbertura() {
        const campo = $('[data-campo="aberturaNovoEngagement"]'), origem = $('[data-campo="numeroEngagementOrigem"]');
        if (origem && origem.value && !ehNao(ler(campo))) {
            if (!await confirmar('O Número do engagement de origem informado será apagado. Continuar?', 'Apagar')) { escrever(campo, aberturaAnterior); aplicarCondicoes(); return; }
            origem.value = '';
        }
        if (!aplicabilidade(contextoTela()).perguntaJaCriada) escrever($('[data-campo="oportunidadeJaCriada"]'), '');
        aberturaAnterior = ler(campo) || '';
        alterado = true;
        aplicarCondicoes();
        aplicarEtapas();
        aplicarSubSteps();
    }
    let drmsAnterior = null;
    async function trocarDrms() {
        const campo = $('[data-campo="utilizarDrmsExistente"]'), numero = $('[data-campo="numeroCaseDrms"]');
        const nao = /^n[aã]o$/i.test(String(ler(campo) ?? '').trim());
        if (nao && numero && numero.value && /^sim$/i.test(String(drmsAnterior ?? ''))) {
            if (!await confirmar('O Número do DRMS informado será apagado. Continuar?', 'Apagar')) { escrever(campo, drmsAnterior); aplicarCondicoes(); return; }
        }
        if (nao && numero) numero.value = '';
        drmsAnterior = ler(campo);
        alterado = true;
        const validacao = $('[data-campo="validacaoDrmsHub"]');
        if (validacao) escrever(validacao, /^sim$/i.test(String(drmsAnterior ?? '')) ? validacao.value : '');
        aplicarEtapas();
    }

    // ---------- Independência: condições ----------
    // "Nenhuma" é excludente e pede confirmação; a API recusa a combinação
    const NENHUMA_CONDICAO = 'Nenhuma das condições acima se aplica.';
    async function trocarCondicao(e) {
        const caixa = e.currentTarget, alvo = e.target;
        if (alvo.tagName !== 'INPUT') return;
        const itens = $$('input', caixa);
        const nenhuma = itens.find(i => i.parentElement.textContent.trim() === NENHUMA_CONDICAO);
        if (alvo === nenhuma && alvo.checked) {
            if (!await confirmar('Confirma que nenhuma das condições se aplica a esta oportunidade?', 'Confirmar')) { alvo.checked = false; aplicarCondicoes(); return; }
            itens.filter(i => i !== nenhuma).forEach(i => i.checked = false);
        } else if (alvo.checked && nenhuma) nenhuma.checked = false;
        alterado = true;
        aplicarCondicoes();
    }

    // ---------- Riscos: Risco Final é o maior entre cliente e trabalho (a API recalcula ao gravar) ----------
    const NIVEIS_RISCO = ['normal', 'maior que o normal', 'muito maior que o normal'];
    function aplicarRiscoFinal() {
        const cli = $('[data-campo="riscoCliente"]'), tra = $('[data-campo="riscoTrabalho"]'), fin = $('[data-campo="riscofinal"]');
        if (!cli || !tra || !fin) return;
        const nivel = el => NIVEIS_RISCO.indexOf((el.value || '').trim().toLowerCase());
        const maior = [cli, tra].sort((a, b) => nivel(b) - nivel(a))[0];
        fin.value = nivel(maior) >= 0 ? maior.value : '';
        aplicarCondicoes();
    }

    // Faixa da etapa Dados Gerais para quem não é da Central. Engagement filho do Executivo sem nenhum campo visível na etapa: orientação
    // (revisão de UX de 25/11; com "A oportunidade já foi criada?" = Sim gravado, a pergunta aparece e a orientação não)
    function notaDadosGerais() {
        const nota = !ehHub && $('[data-step-pane="0"] > .aviso');
        if (!nota) return;
        const pane = nota.parentElement;
        const semCampos = $$('[data-oculto-executivo-se]', pane).some(m => m.classList.contains('oculto-executivo'))
            && !$$('[data-campo]', pane).some(el => !el.closest('.campo.d-none, [data-exibir-se].d-none, section.bloco.d-none, .oculto-executivo, .oculto-perfil'));
        // Pendente Engagement Team (26/11): os Dados Gerais do filho ficam bloqueados para o executivo; a nota diz por quê
        const daCentral = $$('.trava-filho', pane).length > 0;
        nota.innerHTML = '<i class="bi bi-info-circle"></i> Dados gerais da solicitação.'
            + (semCampos ? ' No Engagement filho, esta etapa não tem campos para preencher: siga para Basic Information e informe em Predecessor Opportunity o número da oportunidade pai.' : '')
            + (daCentral ? ' No Engagement filho, o Tipo de solicitação não muda nesta devolução e os dados do cliente, o DRMS e o engagement pai são preenchidos pela Central de Cadastro (bloqueados): altere o que foi pedido em Basic Information e nas sub-abas seguintes.' : '');
    }

    // ---------- ID Oportunidade (grava à parte, em qualquer status) ----------
    function aplicarIdIntegracao(o) {
        const campo = $('[data-campo="jupiterOpportunityId"]'), botao = $('#btn-salvar-id-integracao');
        if (!campo || !botao) return;
        // Só o HUB salva o ID (18/11); o criador informa o mesmo número em "Número da Oportunidade" com a oportunidade já criada
        notaDadosGerais();
        const pode = ehHub && !travado && (o ? o.podeEditarIdIntegracao === true : cfg.modo !== 'detalhes');
        campo.disabled = !pode;
        botao.disabled = !pode || !id;
        botao.title = !id ? 'Salve o rascunho antes de informar o Número da Oportunidade.' : '';
    }
    // Responsáveis Hub e Retorno da integração (18/11) são da Central: para os demais perfis ficam ocultos em Novo e Editar;
    // em Detalhes aparecem quando têm valor. Os status das abas continuam visíveis (19/11)
    function aplicarSecoesHub() {
        if (ehHub) return;
        ['responsavelCelula', 'jupiterOpportunityId'].forEach(c => {
            const el = $(`[data-campo="${c}"]`), sec = el && el.closest('section.bloco');
            if (!sec) return;
            const vazio = $$('[data-campo]', sec).every(x => { const v = ler(x); return v === null || v === undefined || String(v).trim() === ''; });
            if (cfg.modo === 'detalhes' && !vazio) return;
            $$(':scope > .row > *', sec).forEach(x => x.classList.add('d-none', 'oculto-perfil'));
            sec.classList.add('d-none');
        });
    }
    async function salvarIdIntegracao() {
        const campo = $('[data-campo="jupiterOpportunityId"]');
        if (!campo || !id) return;
        campo.classList.remove('is-invalid');
        const c = campo.closest('.campo'); if (c) $$('.msg-err', c).forEach(x => x.remove());
        const r = await http('POST', urls.salvar, { id, jupiterOpportunityId: campo.value.trim() || null, somenteIdIntegracao: true });
        if (r.ok) {
            const d = dadosDe(r);
            campo.value = (d && d.jupiterOpportunityId) || '';
            sincronizarNumero('jupiterOpportunityId');
            cabecalhoId(campo.value);
            if (ultimoLido && d) ultimoLido.modifiedDate = d.modifiedDate;
            aviso('success', 'Número da Oportunidade gravado.');
            return;
        }
        tratarErro(r);
    }

    // ---------- Modo detalhes ----------
    function aplicarModo(o) {
        const det = cfg.modo === 'detalhes';
        document.body.classList.toggle('modo-det', det);
        // Submetida: o botão Editar aparece para quem ainda pode alterar abas, comentários e anexos (a API devolve podeEditarAbas)
        const subEdita = !!o && o.statusSolicitacao === 2 && o.podeEditarAbas === true;
        document.body.classList.toggle('det-rasc', det && o && o.podeEditar !== false && o.statusSolicitacao !== 2);
        document.body.classList.toggle('det-sub', det && subEdita);
        document.body.classList.toggle('modo-editar', cfg.modo === 'editar');
        if (det) {
            $$('.conteudo input, .conteudo select, .conteudo textarea, .cab select').forEach(x => x.disabled = true);
            $$('.conteudo input, .conteudo textarea').forEach(x => x.placeholder = '—');
            $$('.conteudo select, .cab select').forEach(x => { if (x.options[0] && !x.options[0].value) x.options[0].textContent = '—'; });
            if ($('#faixa-det')) $('#faixa-det').classList.remove('d-none');
            if ($('#faixa-det-t')) $('#faixa-det-t').textContent = o && o.statusSolicitacao === 2
                ? (!subEdita ? 'Solicitação submetida: somente leitura.'
                    : ehHub ? 'Solicitação submetida. Clique em Editar para atribuir o Responsável Hub e alterar os status e as abas.'
                    : o.statusAtendimento === PENDENTE_ET ? 'Solicitação submetida e devolvida pela Central para ajuste. Clique em Editar para alterar o que foi pedido em qualquer aba e registrar nos Comentários o que mudou.'
                    : 'Solicitação submetida. Clique em Editar para alterar as abas KYC-BCK a PAF-Engagement e incluir comentários e anexos.')
                : o && o.podeEditar === false ? 'Modo visualização: somente leitura.' : 'Modo visualização. Clique em Editar para alterar este rascunho.';
        }
        if (o && $('#badge-st')) {
            const sub = o.statusSolicitacao === 2;
            $('#badge-st').textContent = sub ? 'Submetida' : 'Rascunho';
            $('#badge-st').className = 'badge-st ' + (sub ? 'st-sub' : 'st-rasc');
        }
    }

    // ---------- Edição depois do submit ----------
    // Aba Dados para Oportunidade somente leitura; a API também ignora o que vier dela. O ID Oportunidade grava à parte, em qualquer status.
    // Exceção (26/11): com o status Pendente Engagement Team o executivo altera a aba Dados como no rascunho (aba1PeloExecutivo).
    // ---------- Status "Pendente Engagement Team" (validação de 25/11) ----------
    // A Central devolve a solicitação ao Engagement Team: o Executivo altera o que foi pedido e registra nos Comentários; só a Central muda o status
    const PENDENTE_ET = 'Pendente Engagement Team';
    function aplicarPendenteEt(o) {
        let f = $('#faixa-pendente-et');
        const pendente = !!o && o.statusAtendimento === PENDENTE_ET;
        if (!f && !pendente) return;
        if (!f) {
            const ref = $('#faixa-det');
            if (!ref) return;
            ref.insertAdjacentHTML('afterend', '<div class="faixa-pend d-none" id="faixa-pendente-et" role="status"><i class="bi bi-exclamation-triangle" aria-hidden="true"></i> <span></span> <button type="button" class="btn btn-link btn-sm p-0 align-baseline" id="btn-pendente-comentarios">Abrir Comentários</button></div>');
            f = $('#faixa-pendente-et');
            $('#btn-pendente-comentarios').addEventListener('click', () => { const aba = $('#coment-aba'), painel = $('#coment-painel'); if (aba && (!painel || painel.hidden)) aba.click(); });
        }
        f.classList.toggle('d-none', !pendente);
        // Por situação: rascunho (altera, salva e submete), submetida (qualquer aba, 26/11) e visualização (só informa). O pedido e a resposta
        // ficam nos Comentários
        const editando = cfg.modo === 'editar' && !travado;
        $('span', f).textContent = ehHub
            ? (editando ? (o && o.statusSolicitacao === 2 ? 'Pendente Engagement Team: registre nos Comentários o que o Executivo deve alterar (com este status, ele altera qualquer aba, inclusive Dados para Oportunidade). Quando ele responder lá, confira e mude o Status da solicitação.' : 'Pendente Engagement Team: registre nos Comentários o que o Executivo deve alterar. Quando ele responder lá, confira e mude o Status da solicitação.')
                : 'Pendente Engagement Team: o pedido e a resposta do Executivo ficam nos Comentários; clique em Editar para mudar o Status da solicitação.')
            : editando && o.statusSolicitacao !== 2 ? 'A Central de Cadastro devolveu este rascunho para ajuste: veja nos Comentários o que foi pedido, altere, registre lá o que mudou, salve e submeta. A Central confere e muda o status.'
                : editando && posSubmit ? 'A Central de Cadastro devolveu esta solicitação para ajuste: veja nos Comentários o que foi pedido, altere o que foi pedido em qualquer aba, salve e registre nos Comentários o que mudou. A Central confere e muda o status.'
                    : 'A Central de Cadastro devolveu esta solicitação para ajuste: o que foi pedido e o que mudou ficam nos Comentários.';
    }

    function aplicarPosSubmit(o) {
        document.body.classList.add('pos-submit');
        document.body.classList.toggle('aba1-et', aba1PeloExecutivo);
        // HUB: preenche qualquer aba em nome do executivo, inclusive Dados para Oportunidade
        if (ehHub) {
            if ($('#faixa-det')) $('#faixa-det').classList.remove('d-none');
            if ($('#faixa-det-t')) $('#faixa-det-t').textContent = 'Solicitação submetida. Central de Cadastro e Administrador: todas as abas podem ser alteradas.';
            if ($('#aviso-tipo')) $('#aviso-tipo').classList.add('d-none');
            if ($('#btn-salvar')) $('#btn-salvar').textContent = 'Salvar';
            return;
        }
        const quando = o.dataSubmissao ? ' em ' + window.hubDatas.data(o.dataSubmissao).slice(0, 5) : '';
        // Pendente Engagement Team (26/11): aba Dados liberada como no rascunho; campos da Central bloqueados por aplicarPerfil; o "Número da
        // Oportunidade" só grava no rascunho (depois do submit, o ID Oportunidade é da Central, pelo Salvar ID)
        if (aba1PeloExecutivo) {
            const numero = $('[data-campo="numeroOportunidade"]');
            if (numero) {
                numero.disabled = true;
                const cx = numero.closest('.campo');
                if (cx && !$('.nota-id-central', cx)) cx.insertAdjacentHTML('beforeend', '<div class="nota-id-central form-text"><i class="bi bi-lock" aria-hidden="true"></i> Depois do submit, o Número da Oportunidade é gravado pela Central de Cadastro: peça a ela nos Comentários.</div>');
            }
            // Engagement filho (D-95): o Tipo não muda de nem para Engagement filho nesta devolução (os Dados Gerais do filho são da Central)
            const tipo = $('[data-campo="tipoRequisicao"]');
            if (tipo && String(o.tipoRequisicao || '').trim() === 'Engagement filho') { tipo.disabled = true; tipo.title = 'Engagement filho: o Tipo de solicitação não muda nesta devolução.'; }
            else if (tipo) $$('option', tipo).filter(x => x.value === 'Engagement filho').forEach(x => { x.disabled = true; x.title = 'Nesta devolução, a troca para Engagement filho é feita pela Central de Cadastro.'; });
            if ($('#faixa-det')) $('#faixa-det').classList.remove('d-none');
            if ($('#faixa-det-t')) $('#faixa-det-t').textContent = `Submetida${quando}, com o status Pendente Engagement Team: todas as abas podem ser alteradas, exceto os campos da Central. Quando a Central mudar o status, a aba Dados para Oportunidade volta a ser só leitura.`;
            if ($('#aviso-tipo')) $('#aviso-tipo').classList.add('d-none');
            if ($('#btn-salvar')) $('#btn-salvar').textContent = 'Salvar';
            return;
        }
        // Responsáveis do HUB: seguem editáveis para o perfil HUB, como os status (a API mantém o valor salvo para os demais perfis)
        const doHub = x => cfg.podeEditarStatusBck === true && x.closest('[data-perfil-edicao="central"]');
        const ficaAtivo = x => x.dataset.salvarSeparado || x.id === 'btn-salvar-id-integracao' || x.classList.contains('accordion-button') || doHub(x);
        $$('[data-aba-pane="0"] :is(input, select, textarea, button), .cab :is(input, select, textarea)').filter(x => !ficaAtivo(x)).forEach(x => x.disabled = true);
        if ($('#faixa-det')) $('#faixa-det').classList.remove('d-none');
        if ($('#faixa-det-t')) $('#faixa-det-t').textContent = `Submetida${quando}: os dados da aba Dados para Oportunidade só a Central de Cadastro altera (peça o ajuste pelos Comentários). As abas 2 a 5 continuam editáveis.`;
        if ($('#aviso-tipo')) $('#aviso-tipo').classList.add('d-none');
        if ($('#btn-salvar')) $('#btn-salvar').textContent = 'Salvar';
    }

    // ---------- Perfil ----------
    // data-perfil-edicao="central" (Status do BCK): só Central de Cadastro e Administrador alteram na tela.
    // Para os demais o campo fica desabilitado, mas o valor carregado continua indo no salvar (o update grava todos os campos).
    function aplicarPerfil() {
        if (cfg.podeEditarStatusBck === true) return;
        // Só o HUB finaliza as abas: o asterisco "obrigatório para finalizar" some para os demais (inclusive nos anexos, criados depois)
        document.body.classList.add('perfil-sem-hub');
        // data-visivel-perfil="central" (status do Orçamento): os demais perfis não veem; o valor segue no salvar e a API mantém o gravado
        $$('[data-visivel-perfil="central"]').forEach(el => el.classList.add('d-none', 'oculto-perfil'));
        $$('.bloco').filter(b => b.querySelector('.oculto-perfil') && !$$('.row > *', b).some(x => !x.classList.contains('oculto-perfil'))).forEach(b => b.classList.add('d-none'));
        $$('[data-perfil-edicao="central"]').forEach(el => {
            [el].concat($$('input, select, textarea, button', el)).forEach(x => x.disabled = true);
            el.setAttribute('aria-readonly', 'true');
            el.title = 'Somente Central de Cadastro e Administrador alteram este campo.';
        });
    }

    // ---------- Valores padrão de solicitação nova ----------
    function padrao(campo, valor) {
        const el = $(`[data-campo="${campo}"]`);
        if (el && !el.value && $$('option', el).some(o => o.value === valor)) escrever(el, valor);
    }
    function aplicarPadroesNovaSolicitacao() {
        padrao('statusCriacaoOportunidade', 'Inicial');
        padrao('stage', 'Identified');
        padrao('primaryGeography', 'Brazil');
        padrao('contractingCurrency', 'BRL - Brazilian Real');
        padrao('oralsAnticipated', 'No');
        padrao('rfpProcess', 'No');
        atualizarMoeda();
    }

    // ---------- Início ----------
    async function iniciar() {
        $$('[data-aba]').forEach(b => b.addEventListener('click', () => {
            const a = +b.dataset.aba;
            ir(a === 0 ? seq.findIndex(q => q[0] === 0 && q[1] === +((($('.st.ativo') || {}).dataset || {}).step || 0)) : seq.findIndex(q => q[0] === a));
        }));
        $$('.st').forEach(x => x.addEventListener('click', () => ir(seq.findIndex(q => q[0] === 0 && q[1] === +x.dataset.step))));
        $('#btn-ant') && $('#btn-ant').addEventListener('click', () => ir(pos - 1, true));
        $('#btn-prox-det') && $('#btn-prox-det').addEventListener('click', () => ir(pos + 1, true));
        $('#btn-prox') && $('#btn-prox').addEventListener('click', () => comTrava(() => salvarRascunho(true)));
        $('#btn-salvar') && $('#btn-salvar').addEventListener('click', () => comTrava(() => salvarRascunho(false)));
        $('#btn-sub') && $('#btn-sub').addEventListener('click', () => comTrava(submeter));
        $$('#btn-excluir-ed, #btn-excluir-det').forEach(b => b.addEventListener('click', excluir));
        $('#btn-editar') && $('#btn-editar').addEventListener('click', () => location.href = `${urls.editar}/${id}`);
        $('#btn-cancelar') && $('#btn-cancelar').addEventListener('click', async () => {
            if (!alterado || await confirmar('Sair sem salvar as alterações?', 'Sair')) { alterado = false; location.href = urls.lista; }
        });
        window.addEventListener('beforeunload', e => { if (alterado && cfg.modo !== 'detalhes') { e.preventDefault(); e.returnValue = ''; } });
        // A sessão do portal vence com 30 min parado; com a tela aberta, mantém viva
        setInterval(() => { if (cfg.modo !== 'detalhes') http('GET', urls.resumo); }, 10 * 60 * 1000);

        $$('.seg').forEach(g => $$('.seg-op', g).forEach(o => o.addEventListener('click', () => {
            if (g.classList.contains('seg-fixo')) return;   // Opportunity Type fixo em Expand (Engagement filho e Aditivo)
            const ja = o.classList.contains('on');
            // Sim/Não com aparência de rádio (seg-radio): o segundo clique não desmarca (UX 25/11, como um rádio)
            if (ja && g.classList.contains('seg-radio')) return;
            if (g.dataset.eraFixo) { delete g.dataset.eraFixo; const n = g.closest('.campo') && $('.nota-seg-fixo', g.closest('.campo')); if (n) n.classList.add('d-none'); }
            $$('.seg-op', g).forEach(x => x.classList.remove('on'));
            if (!ja) o.classList.add('on');
            alterado = true;
            g.dispatchEvent(new Event('change', { bubbles: true }));   // campos que dependem da resposta (ex.: predecessora com Renew ou Expand)
        })));
        document.addEventListener('click', e => {
            const o = e.target.closest('.seg-op[data-valor]');
            if (!o || o.closest('.seg-fixo')) return;
            const g = o.closest('.seg');
            if (o.classList.contains('on')) o.classList.remove('on');
            else { $$('.seg-op', g).forEach(x => x.classList.remove('on')); o.classList.add('on'); }
            alterado = true;
            g.dispatchEvent(new Event('change', { bubbles: true }));
        });
        // Ícone "i" ao lado do rótulo (Tipo de solicitação, 23/11): abre e fecha a explicação; Esc ou clique fora fecha
        const fecharAjuda = () => $$('.btn-ajuda[aria-expanded="true"]').forEach(b => {
            b.setAttribute('aria-expanded', 'false');
            const p = document.getElementById(b.dataset.ajuda);
            if (p) p.classList.add('d-none');
        });
        document.addEventListener('click', e => {
            const b = e.target.closest('.btn-ajuda');
            if (!b) { if (!e.target.closest('.ajuda-painel')) fecharAjuda(); return; }
            e.preventDefault();
            const aberto = b.getAttribute('aria-expanded') === 'true';
            fecharAjuda();
            const p = document.getElementById(b.dataset.ajuda);
            if (!aberto && p) { b.setAttribute('aria-expanded', 'true'); p.classList.remove('d-none'); }
        });
        document.addEventListener('keydown', e => { if (e.key === 'Escape') fecharAjuda(); });
        $$('textarea[maxlength]').forEach(t => t.addEventListener('input', () => {
            const c = t.nextElementSibling;
            if (c && c.classList.contains('contador')) c.textContent = `${t.value.length} / ${t.maxLength}`;
        }));
        $$('[data-campo^="kd."]').forEach(c => {
            const o = $(`[data-campo="${c.dataset.campo.slice(3)}"]`);
            if (!o) return;
            ['input', 'change'].forEach(ev => {
                c.addEventListener(ev, () => o.value = c.value);
                o.addEventListener(ev, () => c.value = o.value);
            });
        });
        const tipo = $('[data-campo="tipoRequisicao"]');
        if (tipo) { tipo.addEventListener('change', aplicarTipo); tipo.addEventListener('change', trocarTipo); }
        $$('[data-exibir-se]').forEach(m => {
            const c = $(`[data-campo="${m.dataset.exibirSe}"]`);
            if (c) c.addEventListener('change', aplicarCondicoes);
        });
        $$('[data-status-of]').forEach(ch => {
            const s = $(`select[data-campo="${ch.dataset.statusOf}"]`);
            if (s) s.addEventListener('change', atualizarChips);
        });
        const accG2g = $('#acc-g2g');
        if (accG2g) ['click', 'change'].forEach(ev => accG2g.addEventListener(ev, () => setTimeout(atualizarG2gIncompleto, 0)));
        atualizarG2gIncompleto();
        ['isParentFrameworkAgreement', 'isChildFrameworkAgreement'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el) el.addEventListener('change', aplicarFramework); });
        const stage = $('[data-campo="stage"]');
        if (stage) stage.addEventListener('change', aplicarProbabilidade);
        ['opportunityCloseDate', 'expectedCloseDate', 'kd.opportunityCloseDate', 'kd.expectedCloseDate'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el) el.addEventListener('change', avisarDatas); });
        ['recurring', 'recurringAnos', 'valorAnualRecorrente'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el) ['input', 'change', 'blur'].forEach(ev => el.addEventListener(ev, aplicarRecurring)); });
        ['split.splitAmount', 'split.clientServiceLevel3'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el) ['input', 'change', 'blur'].forEach(ev => el.addEventListener(ev, atualizarSplitCalculos)); });
        $$('.multi-lista').forEach(el => el.addEventListener('change', () => alterado = true));
        const drms = $('[data-campo="utilizarDrmsExistente"]');
        if (drms) (drms.classList.contains('seg') ? $$('.seg-op', drms) : [drms]).forEach(x => x.addEventListener(drms.classList.contains('seg') ? 'click' : 'change', trocarDrms));
        ['riscoCliente', 'riscoTrabalho'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el) el.addEventListener('change', aplicarRiscoFinal); });
        const condicoes = $('[data-campo="condicoesIndependencia"]');
        if (condicoes) condicoes.addEventListener('change', trocarCondicao);
        const dccsExistente = $('[data-campo="dccsExistente"]');
        if (dccsExistente) dccsExistente.addEventListener('change', () => { alterado = true; aplicarDccs(); });
        const validacaoDrms = $('[data-campo="validacaoDrmsHub"]');
        if (validacaoDrms) validacaoDrms.addEventListener('change', aplicarEtapas);
        const jaCriada = $('[data-campo="oportunidadeJaCriada"]');
        if (jaCriada) jaCriada.addEventListener('change', () => { alterado = true; aplicarSubSteps(); });
        const abertura = $('[data-campo="aberturaNovoEngagement"]');
        if (abertura) abertura.addEventListener('change', trocarAbertura);
        ['jupiterOpportunityId', 'numeroOportunidade'].forEach(c => { const el = $(`[data-campo="${c}"]`); if (el) el.addEventListener('input', () => sincronizarNumero(c)); });
        $('#btn-salvar-id-integracao') && $('#btn-salvar-id-integracao').addEventListener('click', salvarIdIntegracao);
        const moedaSel = $('[data-campo="contractingCurrency"]');
        if (moedaSel) moedaSel.addEventListener('change', atualizarMoeda);
        $$('input[inputmode="decimal"]').forEach(i => i.addEventListener('blur', () => { const v = paraNumero(i.value); i.value = v === null ? '' : formatarMoeda(v); renderSplits(); }));
        document.addEventListener('input', () => alterado = true);
        // pendência marcada no submit some assim que o campo muda
        document.addEventListener('change', e => {
            const c = e.target.closest && e.target.closest('[data-campo]');
            if (!c) return;
            c.classList.remove('is-invalid');
            const caixa = c.closest('.campo');
            if (caixa) $$('.msg-err', caixa).forEach(x => x.remove());
        });

        $('#btn-add-split') && $('#btn-add-split').addEventListener('click', () => abrirSplit(-1));
        $('#btn-salvar-split') && $('#btn-salvar-split').addEventListener('click', salvarSplit);
        $('#tb-split') && $('#tb-split').addEventListener('click', e => {
            if (subStepTravado()) return;
            const ed = e.target.closest('[data-editar]'), rm = e.target.closest('[data-remover]');
            if (ed) abrirSplit(+ed.dataset.editar);
            if (rm) confirmar('Remover esta split?', 'Remover').then(sim => {
                if (sim) { splits.splice(+rm.dataset.remover, 1); alterado = true; renderSplits(); }
            });
        });

        configurarPessoas();
        try { await carregarListas(); }
        catch { travar(); aviso('error', 'Não foi possível carregar o formulário. Atualize a página (F5).'); return; }

        let o = null;
        if (id) {
            const r = await http('GET', `${urls.obter}/${id}`);
            if (!r.ok) { travar(); tratarErro(r); return; }
            o = dadosDe(r);
            ultimoLido = o;
            posSubmit = cfg.modo === 'editar' && !!o && o.podeEditarAbas === true;
            aba1PeloExecutivo = posSubmit && !ehHub && o.statusAtendimento === PENDENTE_ET;
            if (cfg.modo === 'editar' && o && !posSubmit && (o.podeEditar === false || o.statusSolicitacao === 2)) { location.href = `${urls.detalhes}/${id}`; return; }
            preencher(o);
            await carregarSl4(true);
        } else {
            if ($('.cab-info-linha')) $('.cab-info-linha').classList.add('d-none');
            renderSplits();
            aplicarPadroesNovaSolicitacao();
        }
        aplicarModo(o);
        aplicarPerfil();
        aplicarIdIntegracao(o);
        aplicarSecoesHub();
        aplicarProbabilidade();
        aplicarStageInicial();
        aplicarFramework();
        aplicarRecurring();
        aplicarTipo();
        aplicarCondicoes();
        drmsAnterior = ler($('[data-campo="utilizarDrmsExistente"]') || document.createElement('input'));
        tipoAnterior = ($('[data-campo="tipoRequisicao"]') || {}).value || '';
        jaCriadaGravada = valorDe('oportunidadeJaCriada');
        aberturaAnterior = valorDe('aberturaNovoEngagement') || '';
        aplicarEtapas();
        aplicarSubSteps();
        avisarDatas();
        if (posSubmit) aplicarPosSubmit(o);
        aplicarPendenteEt(o);
        // detail = solicitação lida da API (null em solicitação nova)
        emitir('hub:form-carregado', o);
        falhouAoCarregar = falhaNoEvento;
        alterado = false;
        pronto = true;
        if (posSubmit && !aba1PeloExecutivo) ir(PRIMEIRA_ABA_POS_SUBMIT, true); else ir(0);
    }

    // marcarAlterado: o JS do time avisa alteração não salva (pergunta ao sair da tela)
    window.hubFormUtil = { paraNumero, formatarMoeda, confirmar, marcarAlterado: () => { alterado = true; } };
    document.addEventListener('DOMContentLoaded', iniciar);
})();
