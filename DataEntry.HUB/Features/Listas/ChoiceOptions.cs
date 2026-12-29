using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Listas;

public record ChoiceOptionResponse
{
    public long Id { get; init; }
    public string Lista { get; init; } = string.Empty;
    public string Campo { get; init; } = string.Empty;
    public string NomeInterno { get; init; } = string.Empty;
    public string ColunaTabela { get; init; } = string.Empty;
    public string TipoCampo { get; init; } = string.Empty;
    public bool Obrigatorio { get; init; }
    public string ValorPadrao { get; init; } = string.Empty;
    public bool PermitePreenchimento { get; init; }
    public int Ordem { get; init; }
    public string Opcao { get; init; } = string.Empty;
    public string? OpcaoPai { get; init; }

    public static ChoiceOptionResponse From(ERSOpcoesEscolha e) => new()
    {
        Id = e.Id,
        Lista = e.Lista,
        Campo = e.Campo,
        NomeInterno = e.NomeInterno,
        ColunaTabela = e.ColunaTabela ?? string.Empty,
        TipoCampo = e.TipoCampo,
        Obrigatorio = e.Obrigatorio,
        ValorPadrao = e.ValorPadrao ?? string.Empty,
        PermitePreenchimento = e.PermitePreenchimento,
        Ordem = e.Ordem,
        Opcao = e.Opcao,
        OpcaoPai = e.OpcaoPai
    };
}

public record GetChoiceOptionByIdQuery(long Id) : IRequest<ChoiceOptionResponse>;

public class GetChoiceOptionByIdHandler(IHUBListasRepository repositorio) : IRequestHandler<GetChoiceOptionByIdQuery, ChoiceOptionResponse>
{
    public async Task<ChoiceOptionResponse> Handle(GetChoiceOptionByIdQuery query, CancellationToken cancellationToken)
        => ChoiceOptionResponse.From(await repositorio.ObterOpcaoAsync(query.Id, cancellationToken)
                                     ?? throw new NotFoundException("Opção não encontrada."));
}

public record GetChoiceOptionsByFieldQuery(string NomeInterno) : IRequest<IReadOnlyList<ChoiceOptionResponse>>;

public class GetChoiceOptionsByFieldHandler(IHUBListasRepository repositorio) : IRequestHandler<GetChoiceOptionsByFieldQuery, IReadOnlyList<ChoiceOptionResponse>>
{
    public async Task<IReadOnlyList<ChoiceOptionResponse>> Handle(GetChoiceOptionsByFieldQuery query, CancellationToken cancellationToken)
        => (await repositorio.ListarOpcoesPorCampoAsync(query.NomeInterno, cancellationToken)).Select(ChoiceOptionResponse.From).ToList();
}

public record ListChoiceOptionsQuery(int Pagina, int TamanhoPagina) : IRequest<PagedResult<ChoiceOptionResponse>>;

public class ListChoiceOptionsHandler(IHUBListasRepository repositorio) : IRequestHandler<ListChoiceOptionsQuery, PagedResult<ChoiceOptionResponse>>
{
    public async Task<PagedResult<ChoiceOptionResponse>> Handle(ListChoiceOptionsQuery query, CancellationToken cancellationToken)
    {
        var (pagina, tamanho) = Paginacao.Normalizar(query.Pagina, query.TamanhoPagina);
        return PagedResult<ChoiceOptionResponse>.From(await repositorio.ListarOpcoesAsync(pagina, tamanho, cancellationToken), pagina, tamanho, ChoiceOptionResponse.From);
    }
}
