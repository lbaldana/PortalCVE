// Datas de auditoria (criação, alteração, submissão, comentários): a API grava em UTC; a tela mostra no horário de Brasília.
// Datas de negócio (campos só de data) não passam por aqui.
(function () {
    'use strict';

    const FUSO = 'America/Sao_Paulo';

    // Valor sem fuso vindo da API é UTC
    function paraData(v) {
        if (!v) return null;
        const s = v instanceof Date ? null : String(v);
        const d = s === null ? v : new Date(/([zZ]|[+-]\d{2}:?\d{2})$/.test(s) ? s : s + 'Z');
        return isNaN(d) ? null : d;
    }
    const formatar = (v, opcoes) => { const d = paraData(v); return d ? d.toLocaleString('pt-BR', Object.assign({ timeZone: FUSO }, opcoes)).replace(',', '') : ''; };

    window.hubDatas = {
        dataHora: v => formatar(v, { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' }),
        data: v => formatar(v, { day: '2-digit', month: '2-digit', year: 'numeric' }),
        horaAgora: () => formatar(new Date(), { hour: '2-digit', minute: '2-digit' })
    };
})();
