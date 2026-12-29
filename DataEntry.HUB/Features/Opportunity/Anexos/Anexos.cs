using System.Security.Cryptography;
using DataEntry.HUB.Application;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Exceptions;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using MediatR;
using Microsoft.Extensions.Logging;

namespace DataEntry.HUB.Features.Opportunity.Anexos;

// Anexos da aba KYC-BCK (tipos ativos: BCK e QSA). Acesso: mesma regra da solicitação (criador, projeto em comum, Team Member ou
// Responsável Hub); solicitação excluída ou fora do acesso = 404. Arquivo: PDF, JPG, PNG, Word, PowerPoint ou Excel até 15 MB (HUBAnexoRegras), conferido pela extensão e
// pelo conteúdo. Remoção lógica.
public sealed record AnexoCategoriaResponse(int Id, string Codigo, string Nome, int Ordem);

public sealed record AnexoCategoriaAbaResponse(int Id, string Codigo, string Nome, int Ordem, string Aba, IReadOnlyCollection<string> Extensoes, string MensagemFormato);

// Tipos: KYC-BCK. TiposDasAbas: Independência, Riscos e Orçamento.
public sealed record AnexosConfiguracaoResponse(IReadOnlyList<AnexoCategoriaResponse> Tipos, long TamanhoMaximoBytes, IReadOnlyCollection<string> Extensoes,
    IReadOnlyList<AnexoCategoriaAbaResponse> TiposDasAbas);

public sealed record AnexoResponse(long Id, long HUBOpportunityId, int? CategoriaId, string NomeArquivo, string? ContentType, long? TamanhoBytes,
    string CriadoPorEmail, DateTime CreatedDate);

public sealed record AnexoArquivo(string NomeArquivo, string ContentType, byte[] Conteudo);

public sealed record AnexosConfiguracaoQuery : IRequest<AnexosConfiguracaoResponse>;
public sealed record ListarAnexosQuery(long OportunidadeId) : IRequest<IReadOnlyList<AnexoResponse>>;
public sealed record EnviarAnexoCommand(long OportunidadeId, int CategoriaId, string NomeArquivo, byte[] Conteudo) : IRequest<AnexoResponse>;
public sealed record BaixarAnexoQuery(long AnexoId) : IRequest<AnexoArquivo>;
public sealed record RemoverAnexoCommand(long AnexoId) : IRequest<AnexoResponse>;

public sealed class AnexosHandler(
    IHUBAnexoRepository anexos,
    IHUBOpportunityRepository oportunidades,
    ICurrentUser usuario,
    IPerfilUsuario perfil,
    TimeProvider relogio,
    ILogger<AnexosHandler> logger)
    : IRequestHandler<AnexosConfiguracaoQuery, AnexosConfiguracaoResponse>,
      IRequestHandler<ListarAnexosQuery, IReadOnlyList<AnexoResponse>>,
      IRequestHandler<EnviarAnexoCommand, AnexoResponse>,
      IRequestHandler<BaixarAnexoQuery, AnexoArquivo>,
      IRequestHandler<RemoverAnexoCommand, AnexoResponse>
{
    public async Task<AnexosConfiguracaoResponse> Handle(AnexosConfiguracaoQuery query, CancellationToken cancellationToken)
    {
        var tipos = await anexos.CategoriasAtivasAsync(cancellationToken);
        bool DoKyc(HUBOpportunityAnexoCategoria t) => t.Aba is null or "KYC";
        return new AnexosConfiguracaoResponse(tipos.Where(DoKyc).Select(t => new AnexoCategoriaResponse(t.Id, t.Codigo, t.Nome, t.Ordem)).ToList(),
            HUBAnexoRegras.TamanhoMaximo, HUBAnexoRegras.Extensoes,
            tipos.Where(t => !DoKyc(t)).Select(t => new AnexoCategoriaAbaResponse(t.Id, t.Codigo, t.Nome, t.Ordem, t.Aba!,
                HUBAnexoRegras.ExtensoesDe(t.Codigo), HUBAnexoRegras.MensagemFormatoDe(t.Codigo))).ToList());
    }

    public async Task<IReadOnlyList<AnexoResponse>> Handle(ListarAnexosQuery query, CancellationToken cancellationToken)
    {
        await ConferirAcessoAsync(query.OportunidadeId, cancellationToken);
        return (await anexos.ListarAsync(query.OportunidadeId, cancellationToken)).Select(Resposta).ToList();
    }

    public async Task<AnexoResponse> Handle(EnviarAnexoCommand command, CancellationToken cancellationToken)
    {
        await ConferirAcessoAsync(command.OportunidadeId, cancellationToken);
        await AcessoSomenteLeitura.ConferirAsync(oportunidades, command.OportunidadeId, usuario.Email, cancellationToken);

        var erros = new List<CampoErro>();
        var tipos = await anexos.CategoriasAtivasAsync(cancellationToken);
        if (tipos.All(t => t.Id != command.CategoriaId))
            erros.Add(new CampoErro("CategoriaId", "Tipo de anexo inválido ou inativo."));
        else
        {
            await ConferirKycSoHubAsync(tipos.First(t => t.Id == command.CategoriaId), cancellationToken);
            await ConferirAbaAplicavelAsync(tipos.First(t => t.Id == command.CategoriaId), command.OportunidadeId, cancellationToken);
        }
        var nome = HUBAnexoRegras.NomeSeguro(command.NomeArquivo);
        if (nome.Length is 0 or > 255)
            erros.Add(new CampoErro("Arquivo", "Nome do arquivo vazio ou com mais de 255 caracteres."));
        if (command.Conteudo is null || command.Conteudo.Length == 0)
            erros.Add(new CampoErro("Arquivo", "Arquivo vazio."));
        else if (command.Conteudo.Length > HUBAnexoRegras.TamanhoMaximo)
            erros.Add(new CampoErro("Arquivo", HUBAnexoRegras.MensagemTamanho));
        var codigoTipo = tipos.FirstOrDefault(t => t.Id == command.CategoriaId)?.Codigo;
        var tipo = command.Conteudo is { Length: > 0 } ? HUBAnexoRegras.TipoAceito(nome, command.Conteudo, codigoTipo) : null;
        if (command.Conteudo is { Length: > 0 } && tipo is null)
            erros.Add(new CampoErro("Arquivo", HUBAnexoRegras.MensagemFormatoDe(codigoTipo)));
        if (erros.Count > 0)
            throw new RequestValidationException(erros);

        var agora = relogio.GetUtcNow().UtcDateTime;
        var anexo = new HUBOpportunityAnexo
        {
            HUBOpportunityId = command.OportunidadeId,
            CategoriaId = command.CategoriaId,
            Situacao = HUBOpportunityAnexo.Disponivel,
            Provedor = HUBOpportunityAnexo.ProvedorBanco,
            NomeArquivoOriginal = nome,
            ContentType = tipo,
            TamanhoBytes = command.Conteudo!.Length,
            HashSha256 = SHA256.HashData(command.Conteudo),
            IdArquivoExterno = Guid.NewGuid().ToString("N"),
            CriadoPorEmail = usuario.Email,
            CreatedDate = agora
        };
        await anexos.AdicionarAsync(anexo, command.Conteudo, cancellationToken);
        logger.LogInformation("Solicitação HUB {Id}: anexo {AnexoId} enviado", command.OportunidadeId, anexo.Id);
        return Resposta(anexo);
    }

    public async Task<AnexoArquivo> Handle(BaixarAnexoQuery query, CancellationToken cancellationToken)
    {
        var anexo = await anexos.ObterAsync(query.AnexoId, cancellationToken) ?? throw new NotFoundException("Anexo não encontrado.");
        await ConferirAcessoAsync(anexo.HUBOpportunityId, cancellationToken);
        var conteudo = await anexos.ConteudoAsync(anexo.Id, cancellationToken) ?? throw new NotFoundException("Arquivo do anexo não encontrado.");
        return new AnexoArquivo(anexo.NomeArquivoOriginal, anexo.ContentType ?? "application/octet-stream", conteudo);
    }

    public async Task<AnexoResponse> Handle(RemoverAnexoCommand command, CancellationToken cancellationToken)
    {
        var anexo = await anexos.ObterAsync(command.AnexoId, cancellationToken) ?? throw new NotFoundException("Anexo não encontrado.");
        await ConferirAcessoAsync(anexo.HUBOpportunityId, cancellationToken);
        await AcessoSomenteLeitura.ConferirAsync(oportunidades, anexo.HUBOpportunityId, usuario.Email, cancellationToken);
        var tipo = (await anexos.CategoriasAtivasAsync(cancellationToken)).FirstOrDefault(t => t.Id == anexo.CategoriaId);
        if (tipo is not null)
        {
            await ConferirKycSoHubAsync(tipo, cancellationToken);
            await ConferirAbaAplicavelAsync(tipo, anexo.HUBOpportunityId, cancellationToken);
        }
        anexo.Remover(usuario.Email, relogio.GetUtcNow().UtcDateTime);
        await anexos.SalvarAsync(cancellationToken);
        logger.LogInformation("Solicitação HUB {Id}: anexo {AnexoId} removido", anexo.HUBOpportunityId, anexo.Id);
        return Resposta(anexo);
    }

    // BCK e QSA (anexos do KYC-BCK): só o HUB envia e remove; os demais veem e baixam
    private async Task ConferirKycSoHubAsync(HUBOpportunityAnexoCategoria tipo, CancellationToken cancellationToken)
    {
        if (tipo.Aba is null or "KYC" && !await perfil.EhHubAsync(cancellationToken))
            throw new AcessoNegadoException("Somente a Central de Cadastro e o Administrador enviam e removem os anexos do KYC-BCK.");
    }

    // Aba não aplicável: quem não é HUB não envia nem remove anexo dela
    private async Task ConferirAbaAplicavelAsync(HUBOpportunityAnexoCategoria tipo, long oportunidadeId, CancellationToken cancellationToken)
    {
        if (await perfil.EhHubAsync(cancellationToken))
            return;
        var o = await oportunidades.ObterComAcessoAsync(oportunidadeId, usuario.Email, cancellationToken) ?? throw new NotFoundException("Solicitação não encontrada.");
        var etapa = HUBAbaNaoAplicavel.Etapa(tipo.Aba);
        if (!HUBEtapas.Aplicavel(etapa, o))
            throw new RequestValidationException([new CampoErro("CategoriaId", $"A aba {HUBEtapas.Nomes[etapa]} não se aplica a esta solicitação: não recebe anexos.")]);
    }

    private async Task ConferirAcessoAsync(long oportunidadeId, CancellationToken cancellationToken)
    {
        _ = await oportunidades.ObterComAcessoAsync(oportunidadeId, usuario.Email, cancellationToken)
            ?? throw new NotFoundException("Solicitação não encontrada.");
    }

    private static AnexoResponse Resposta(HUBOpportunityAnexo a)
        => new(a.Id, a.HUBOpportunityId, a.CategoriaId, a.NomeArquivoOriginal, a.ContentType, a.TamanhoBytes, a.CriadoPorEmail, a.CreatedDate);
}
