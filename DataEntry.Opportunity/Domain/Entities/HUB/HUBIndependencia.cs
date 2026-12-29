namespace DataEntry.Opportunity.Domain.Entities.HUB;

// Aba Independência: "Nenhuma" é excludente; qualquer outra condição torna o DCCS obrigatório (documento de telas).
public static class HUBIndependencia
{
    public const string NenhumaCondicao = "Nenhuma das condições acima se aplica.";

    private static string[] Itens(string? valor) => (valor ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static bool NenhumaExclusiva(string? valor)
    {
        var itens = Itens(valor);
        return !itens.Contains(NenhumaCondicao) || itens.Length == 1;
    }

    public static bool ExigeDccs(string? valor) => Itens(valor).Any(i => i != NenhumaCondicao);

    // "DCCS existente?" (17/11): Sim exige Número DCCS e anexo DCCS - Resultado para finalizar; Não exige as descrições PT e EN, exceto com o
    // cliente no DESC (ExigeDescricoes).
    // Sem resposta (registro antigo): nenhuma exigência nova até alguém responder.
    public const string DccsExistenteSim = "Sim";
    public const string DccsExistenteNao = "Não";

    public static bool DccsSim(string? valor) => string.Equals(valor?.Trim(), DccsExistenteSim, StringComparison.OrdinalIgnoreCase);

    public static bool DccsNao(string? valor) => string.Equals(valor?.Trim(), DccsExistenteNao, StringComparison.OrdinalIgnoreCase);

    // Número DCCS obrigatório para finalizar: condição marcada (exceto Nenhuma) ou "DCCS existente?" = Sim (17/11)
    public static bool ExigeNumero(string? condicoes, string? dccsExistente) => ExigeDccs(condicoes) || DccsSim(dccsExistente);

    // Descrições PT e EN: com "DCCS existente?" = Não fora do DESC (17/11) e sempre que o Número DCCS for obrigatório (27/11). Cliente no DESC,
    // Não e só "Nenhuma" (ou nada) marcada: não são exigidas (25/11)
    public static bool ExigeDescricoes(bool? clienteConstaDesc, string? dccsExistente, string? condicoes)
        => (DccsNao(dccsExistente) && clienteConstaDesc != true) || ExigeNumero(condicoes, dccsExistente);

    // Cliente no DESC, "DCCS existente?" = Não e condição marcada: o Executivo informa Número, datas, Analista e Link do DCCS, obrigatórios no
    // envio e para finalizar
    public static bool DccsPeloExecutivo(bool? clienteConstaDesc, string? dccsExistente, string? condicoes)
        => clienteConstaDesc == true && DccsNao(dccsExistente) && ExigeDccs(condicoes);

    public static bool DccsEncerrado(string? statusDccs)
        => string.Equals(statusDccs?.Trim(), "Finalizado", StringComparison.OrdinalIgnoreCase) || string.Equals(statusDccs?.Trim(), "N/A", StringComparison.OrdinalIgnoreCase);
}
