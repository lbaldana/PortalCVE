using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;

namespace DataEntry.HUB.Features.Opportunity.Comentarios;

// Comentários da solicitação. Acesso: mesma regra da solicitação; sem acesso = 404. Sem edição e sem exclusão.
public sealed record ComentarioResponse(long Id, string Comentario, string CriadoPorEmail, string? CriadoPorNome, DateTime DataCriacao);

public sealed record ListarComentariosQuery(long OportunidadeId) : IRequest<IReadOnlyList<ComentarioResponse>>;
public sealed record IncluirComentarioCommand(long OportunidadeId, string? Comentario) : IRequest<ComentarioResponse>;

public sealed class ComentariosHandler(
    IHUBComentarioRepository comentarios,
    IHUBOpportunityRepository oportunidades,
    IDiretorioPessoas diretorio,
    ICurrentUser usuario,
    TimeProvider relogio)
    : IRequestHandler<ListarComentariosQuery, IReadOnlyList<ComentarioResponse>>,
      IRequestHandler<IncluirComentarioCommand, ComentarioResponse>
{
    public async Task<IReadOnlyList<ComentarioResponse>> Handle(ListarComentariosQuery query, CancellationToken cancellationToken)
    {
        await ConferirAcessoAsync(query.OportunidadeId, cancellationToken);
        return (await comentarios.ListarAsync(query.OportunidadeId, cancellationToken)).Select(Resposta).ToList();
    }

    public async Task<ComentarioResponse> Handle(IncluirComentarioCommand command, CancellationToken cancellationToken)
    {
        await ConferirAcessoAsync(command.OportunidadeId, cancellationToken);

        var texto = command.Comentario?.Trim();
        if (string.IsNullOrEmpty(texto))
            throw new RequestValidationException([new CampoErro("Comentario", "Escreva o comentário.")]);
        if (texto.Length > HUBOpportunityComentario.TamanhoMaximo)
            throw new RequestValidationException([new CampoErro("Comentario", $"O comentário passa de {HUBOpportunityComentario.TamanhoMaximo} caracteres.")]);

        var nome = await diretorio.NomeAsync(usuario.Email, cancellationToken);
        var comentario = HUBOpportunityComentario.Criar(command.OportunidadeId, texto, usuario.Email, nome, relogio.GetUtcNow().UtcDateTime);
        await comentarios.AdicionarAsync(comentario, cancellationToken);
        return Resposta(comentario);
    }

    private async Task ConferirAcessoAsync(long oportunidadeId, CancellationToken cancellationToken)
    {
        _ = await oportunidades.ObterComAcessoAsync(oportunidadeId, usuario.Email, cancellationToken)
            ?? throw new NotFoundException("Solicitação não encontrada.");
    }

    private static ComentarioResponse Resposta(HUBOpportunityComentario c)
        => new(c.Id, c.Comentario, c.CriadoPorEmail, c.CriadoPorNome, c.DataCriacao);
}
