using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using DataEntry.Opportunity.Domain.Entities.HUB;

namespace DataEntry.HUB.Features.Opportunity;

public sealed record ClienteAdicional
{
    public string? RazaoSocial { get; init; }
    public string? Documento { get; init; }
}

public sealed record PesquisaAdicional
{
    public string? NomeCompleto { get; init; }
    public string? Funcao { get; init; }
    public string? Cpf { get; init; }
}

// Pesquisa QSA (tabela própria): só o HUB grava; o CPF volta mascarado para os demais perfis
public sealed record PesquisaQsa
{
    public string? NomeCompleto { get; init; }
    public string? Funcao { get; init; }
    public string? Cpf { get; init; }

    public static PesquisaQsa From(HUBOpportunityPesquisaQsa p) => new() { NomeCompleto = p.NomeCompleto, Funcao = p.Funcao, Cpf = p.Cpf };
}

public partial record OpportunityFields
{
    public IReadOnlyList<ClienteAdicional>? ClientesAdicionais { get; init; }
    public IReadOnlyList<PesquisaAdicional>? PesquisasAdicionais { get; init; }

    // Gravada à parte (GravacaoOportunidade), só para o HUB. Sem a lista no corpo, o que estava gravado fica.
    public IReadOnlyList<PesquisaQsa>? PesquisasQsa { get; init; }

    // Cliente escolhido na consulta da tela (vários cadastros com o mesmo documento). Só indica qual cadastro ler; o GUP vem do cadastro.
    public int? ClienteId { get; init; }

    // Tipos de anexo do KYC-BCK marcados como não aplicáveis (só o HUB). Sem a lista no corpo, o que estava gravado fica.
    public IReadOnlyList<int>? AnexosNaoAplicaveis { get; init; }

    partial void CompletarEntidade(HUBOpportunity o)
    {
        o.ClientesAdicionaisJson = ListasKycJson.Gravar(ClientesAdicionais?
            .Where(c => c is not null && (Tem(c.RazaoSocial) || Tem(c.Documento)))
            .Select(c => new ClienteAdicional { RazaoSocial = Valor(c.RazaoSocial), Documento = Valor(c.Documento) }));
        o.PesquisasAdicionaisJson = ListasKycJson.Gravar(PesquisasAdicionais?
            .Where(p => p is not null && (Tem(p.NomeCompleto) || Tem(p.Funcao) || Tem(p.Cpf)))
            .Select(p => new PesquisaAdicional { NomeCompleto = Valor(p.NomeCompleto), Funcao = Valor(p.Funcao), Cpf = Valor(HUBDocumento.Digitos(p.Cpf)) }));
        CompletarBasicInformation(o);
        CompletarTeamMembers(o);
        CompletarRiscos(o);
        CompletarOrcamento(o);
        // Responsável Hub dá acesso à solicitação (17/11): e-mail sem espaço nas pontas, para casar com o login; vazio grava nulo
        o.AnalistaAtendimentoEmail = string.IsNullOrWhiteSpace(o.AnalistaAtendimentoEmail) ? null : o.AnalistaAtendimentoEmail.Trim();
        // "DCCS existente?" gravado como a opção da lista (Sim ou Não), qualquer que seja a caixa recebida
        if (HUBIndependencia.DccsSim(o.DccsExistente)) o.DccsExistente = HUBIndependencia.DccsExistenteSim;
        else if (HUBIndependencia.DccsNao(o.DccsExistente)) o.DccsExistente = HUBIndependencia.DccsExistenteNao;
        else if (string.IsNullOrWhiteSpace(o.DccsExistente)) o.DccsExistente = null;
    }

    private static bool Tem(string? valor) => !string.IsNullOrWhiteSpace(valor);

    private static string? Valor(string? valor) => Tem(valor) ? valor : null;
}

// Listas gravadas como JSON (camelCase, sem propriedades nulas). Lista vazia grava NULL; leitura de NULL devolve lista vazia.
internal static class ListasKycJson
{
    private static readonly JsonSerializerOptions Opcoes = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    public static string? Gravar<T>(IEnumerable<T>? itens)
    {
        var lista = itens?.ToList();
        return lista is { Count: > 0 } ? JsonSerializer.Serialize(lista, Opcoes) : null;
    }

    public static IReadOnlyList<T> Ler<T>(string? json)
        => string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<T>>(json, Opcoes) ?? [];
}
