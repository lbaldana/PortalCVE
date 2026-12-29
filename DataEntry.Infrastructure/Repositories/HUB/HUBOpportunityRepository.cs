using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Enums.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataEntry.Infrastructure.Repositories.HUB;

public class HUBOpportunityRepository(DataEntryDbContext context, IHUBVisaoTotal visaoTotal) : IHUBOpportunityRepository
{
    public void Adicionar(HUBOpportunity oportunidade) => context.HUBOpportunities.Add(oportunidade);

    public async Task<HUBOpportunity?> ObterComAcessoAsync(long id, string usuarioEmail, CancellationToken cancellationToken)
        => await (await ComAcessoAsync(usuarioEmail, cancellationToken)).Include(o => o.Splits).Include(o => o.TeamMembers).Include(o => o.PesquisasQsa).Include(o => o.AnexosNaoAplicaveis).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<(IReadOnlyList<OpportunityListItem> Itens, int Total)> ListarComAcessoAsync(
        string usuarioEmail, HUBOpportunityFiltro filtro, int pagina, int tamanhoPagina, CancellationToken cancellationToken)
    {
        var consulta = Filtrar((await ComAcessoAsync(usuarioEmail, cancellationToken)).AsNoTracking(), filtro);
        if (filtro.Status.HasValue)
            consulta = consulta.Where(o => o.StatusSolicitacao == filtro.Status.Value);
        if (!string.IsNullOrWhiteSpace(filtro.Tipo))
            consulta = consulta.Where(o => o.TipoRequisicao == filtro.Tipo);
        // Analista: "-" = sem responsável; "eu" = o próprio usuário; outro valor = e-mail do analista
        if (filtro.Analista == "-")
            consulta = consulta.Where(o => o.AnalistaAtendimentoEmail == null || o.AnalistaAtendimentoEmail == "");
        else if (!string.IsNullOrWhiteSpace(filtro.Analista))
        {
            var analista = filtro.Analista == "eu" ? usuarioEmail : filtro.Analista.Trim();
            consulta = consulta.Where(o => o.AnalistaAtendimentoEmail == analista);
        }
        if (!string.IsNullOrWhiteSpace(filtro.Atendimento))
            consulta = consulta.Where(o => o.StatusAtendimento == filtro.Atendimento);
        if (!string.IsNullOrWhiteSpace(filtro.StatusCriacao))
            consulta = consulta.Where(o => o.StatusCriacaoOportunidade == filtro.StatusCriacao);

        const int rascunho = (int)HUBOpportunityStatusEnum.Rascunho;

        // Etapa calculada no SQL pela mesma expressão do filtro (HUBEtapas.MontarCodigo)
        var comEtapa = consulta.Select(ComEtapa);
        if (filtro.Etapa.HasValue)
            comEtapa = comEtapa.Where(x => x.Etapa == filtro.Etapa.Value);

        var total = await comEtapa.CountAsync(cancellationToken);
        var linhas = await comEtapa
            .OrderByDescending(x => x.O.ModifiedDate ?? x.O.CreatedDate)
            .ThenByDescending(x => x.O.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .Select(x => new
            {
                x.O.Id, x.O.TituloOportunidade, x.O.Cliente, x.O.OpportunityLeaderNome, x.O.ExpectedAmountBRL, x.O.ContractingCurrency,
                x.O.StatusSolicitacao, x.O.CriadoPorEmail, x.O.CreatedDate, x.O.ModifiedDate, x.O.DataSubmissao, x.O.JupiterOpportunityId,
                x.Etapa, x.O.StatusBck, x.O.StatusDesc, x.O.StatusSrm, x.O.StatusDccs, x.O.StatusPmr, x.O.StatusDrms,
                x.O.StatusProposta, x.O.StatusPaf, x.O.StatusEngagement, x.O.UtilizarDrmsExistente, x.O.TipoRequisicao, x.O.StatusCriacaoOportunidade, x.O.ValidacaoDrmsHub, x.O.AberturaNovoEngagement, x.O.StatusAtendimento, x.O.AnalistaAtendimentoNome, x.O.AnalistaAtendimentoEmail, x.O.Documento, x.O.ModificadoPorEmail
            })
            .ToListAsync(cancellationToken);

        var somenteLeitura = await SomenteLeituraAsync(linhas.Select(l => l.Id).ToList(), usuarioEmail, cancellationToken);
        var itens = linhas.Select(l =>
        {
            var status = new Dictionary<string, string?>
            {
                [nameof(HUBOpportunity.StatusBck)] = l.StatusBck, [nameof(HUBOpportunity.StatusDesc)] = l.StatusDesc,
                [nameof(HUBOpportunity.StatusSrm)] = l.StatusSrm, [nameof(HUBOpportunity.StatusDccs)] = l.StatusDccs,
                [nameof(HUBOpportunity.StatusPmr)] = l.StatusPmr, [nameof(HUBOpportunity.StatusDrms)] = l.StatusDrms,
                [nameof(HUBOpportunity.StatusProposta)] = l.StatusProposta, [nameof(HUBOpportunity.StatusPaf)] = l.StatusPaf,
                [nameof(HUBOpportunity.StatusEngagement)] = l.StatusEngagement
            };
            return new OpportunityListItem(
                l.Id, l.TituloOportunidade, l.Cliente, l.OpportunityLeaderNome, l.ExpectedAmountBRL, l.ContractingCurrency, l.StatusSolicitacao,
                Descricao(l.StatusSolicitacao), l.CriadoPorEmail, l.CreatedDate, l.ModifiedDate, l.DataSubmissao, l.StatusSolicitacao == rascunho,
                l.JupiterOpportunityId, l.Etapa, HUBEtapas.Descricao(l.Etapa, status, l.TipoRequisicao, l.UtilizarDrmsExistente, l.ValidacaoDrmsHub, l.AberturaNovoEngagement),
                HUBEtapas.Status(l.Etapa, l.StatusSolicitacao != rascunho, l.TipoRequisicao, l.UtilizarDrmsExistente, l.ValidacaoDrmsHub, status, l.AberturaNovoEngagement),
                l.StatusSolicitacao == (int)HUBOpportunityStatusEnum.Submetida, l.TipoRequisicao, l.StatusCriacaoOportunidade, l.StatusAtendimento,
                l.AnalistaAtendimentoNome, l.AnalistaAtendimentoEmail, l.Documento, l.ValidacaoDrmsHub, l.ModificadoPorEmail);
        }).Select(i => somenteLeitura.Contains(i.Id) ? i with { PodeEditar = false, PodeEditarAbas = false } : i).ToList();

        return (itens, total);
    }

    public async Task<bool> SomenteLeituraAsync(long id, string usuarioEmail, CancellationToken cancellationToken)
        => (await SomenteLeituraAsync([id], usuarioEmail, cancellationToken)).Count > 0;

    private async Task<HashSet<long>> SomenteLeituraAsync(List<long> ids, string usuarioEmail, CancellationToken cancellationToken)
    {
        // Central de Cadastro e Administrador: a visão total é outra regra de acesso, então não ficam somente leitura
        if (ids.Count == 0 || await visaoTotal.VeTodasAsync(cancellationToken))
            return [];
        var emails = await EmailsVisiveisAsync(usuarioEmail, cancellationToken);
        var resultado = new HashSet<long>();
        // Em blocos: a exportação pode trazer milhares de Ids e o IN fica grande demais para o SQL Server
        foreach (var bloco in ids.Chunk(500))
        {
            var parte = bloco.ToList();
            resultado.UnionWith(await context.HUBOpportunities.AsNoTracking()
                // Somente leitura: só o Team Member Read-Only sem outra regra (criador, projeto em comum ou Responsável Hub, que é leitura e escrita)
                .Where(o => EF.Constant(parte).Contains(o.Id)
                            && !(o.CriadoPorEmail == usuarioEmail || EF.Constant(emails).Contains(o.CriadoPorEmail!))
                            && !(o.AnalistaAtendimentoEmail == usuarioEmail)
                            && o.TeamMembers.Any(m => m.Ativo && m.UsuarioEmail == usuarioEmail && m.AcessoOportunidade != HUBOpportunityTeamMember.AcessoLeituraEscrita))
                .Select(o => o.Id)
                .ToListAsync(cancellationToken));
        }
        return resultado;
    }

    public async Task<IReadOnlyList<AnalistaResumo>> AnalistasComAcessoAsync(string usuarioEmail, CancellationToken cancellationToken)
    {
        var linhas = await (await ComAcessoAsync(usuarioEmail, cancellationToken)).AsNoTracking()
            .Where(o => o.AnalistaAtendimentoEmail != null && o.AnalistaAtendimentoEmail != "")
            .Select(o => new { o.AnalistaAtendimentoNome, o.AnalistaAtendimentoEmail })
            .Distinct()
            .ToListAsync(cancellationToken);
        return linhas.GroupBy(l => l.AnalistaAtendimentoEmail!, StringComparer.OrdinalIgnoreCase)
            .Select(g => new AnalistaResumo(g.Select(x => x.AnalistaAtendimentoNome).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)), g.Key))
            .OrderBy(a => a.Nome ?? a.Email)
            .ToList();
    }

    public async Task<OpportunityResumo> ResumirComAcessoAsync(string usuarioEmail, HUBOpportunityFiltro filtro, CancellationToken cancellationToken)
    {
        var porStatus = await Filtrar((await ComAcessoAsync(usuarioEmail, cancellationToken)).AsNoTracking(), filtro)
            .GroupBy(o => o.StatusSolicitacao)
            .Select(g => new { Status = g.Key, Quantidade = g.Count() })
            .ToListAsync(cancellationToken);

        return new OpportunityResumo(
            porStatus.Sum(x => x.Quantidade),
            porStatus.Where(x => x.Status == (int)HUBOpportunityStatusEnum.Rascunho).Sum(x => x.Quantidade),
            porStatus.Where(x => x.Status == (int)HUBOpportunityStatusEnum.Submetida).Sum(x => x.Quantidade));
    }

    public Task<long?> ObterIdComIdIntegracaoAsync(string idIntegracao, long idAtual, CancellationToken cancellationToken)
    {
        var valor = idIntegracao.Trim();
        return context.HUBOpportunities.AsNoTracking()
            .Where(o => !o.ExclusaoLogica && o.Id != idAtual && o.JupiterOpportunityId == valor)
            .OrderBy(o => o.Id)
            .Select(o => (long?)o.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task SalvarAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);

    private sealed class OportunidadeComEtapa
    {
        public HUBOpportunity O { get; init; } = null!;
        public int Etapa { get; init; }
    }

    // o => new OportunidadeComEtapa { O = o, Etapa = <HUBEtapas.MontarCodigo> }: o EF traduz a etapa para CASE no SQL
    private static readonly Expression<Func<HUBOpportunity, OportunidadeComEtapa>> ComEtapa = MontarComEtapa();

    private static Expression<Func<HUBOpportunity, OportunidadeComEtapa>> MontarComEtapa()
    {
        var collate = typeof(RelationalDbFunctionsExtensions).GetMethod(nameof(RelationalDbFunctionsExtensions.Collate))!.MakeGenericMethod(typeof(string));
        var funcoes = Expression.Property(null, typeof(EF).GetProperty(nameof(EF.Functions))!);
        var codigo = HUBEtapas.MontarCodigo(tipo => Expression.Call(collate, funcoes, tipo, Expression.Constant("Latin1_General_CS_AS")));
        var o = codigo.Parameters[0];
        var corpo = Expression.MemberInit(Expression.New(typeof(OportunidadeComEtapa)),
            Expression.Bind(typeof(OportunidadeComEtapa).GetProperty(nameof(OportunidadeComEtapa.O))!, o),
            Expression.Bind(typeof(OportunidadeComEtapa).GetProperty(nameof(OportunidadeComEtapa.Etapa))!, codigo.Body));
        return Expression.Lambda<Func<HUBOpportunity, OportunidadeComEtapa>>(corpo, o);
    }

    private static string Descricao(int status)
        => Enum.IsDefined(typeof(HUBOpportunityStatusEnum), status) ? ((HUBOpportunityStatusEnum)status).ToString() : status.ToString();

    // Termo numérico procura pelo Id e também no documento (CNPJ/CPF digitado sem máscara); os dois procuram no ID Oportunidade
    private static IQueryable<HUBOpportunity> Filtrar(IQueryable<HUBOpportunity> consulta, HUBOpportunityFiltro filtro)
    {
        if (string.IsNullOrWhiteSpace(filtro.Termo))
            return consulta;

        var termo = filtro.Termo.Trim();
        return long.TryParse(termo, out var id)
            ? consulta.Where(o => o.Id == id || o.Documento!.Contains(termo) || o.JupiterOpportunityId!.Contains(termo))
            : consulta.Where(o => o.TituloOportunidade!.Contains(termo) || o.Cliente!.Contains(termo) || o.Documento!.Contains(termo)
                                  || o.JupiterOpportunityId!.Contains(termo));
    }

    // Central de Cadastro e Administrador (IHUBVisaoTotal): todas as solicitações não excluídas.
    // Demais perfis: criador + usuários do mesmo projeto + Team Member + Responsável Hub, mesma regra de HUB.fn_GetOpportunitiesByUserAccess
    // (MUD-125), com os e-mails lidos uma vez por requisição (a função cruzava a tabela de acesso a cada consulta)
    private async Task<IQueryable<HUBOpportunity>> ComAcessoAsync(string usuarioEmail, CancellationToken cancellationToken)
    {
        if (await visaoTotal.VeTodasAsync(cancellationToken))
            return context.HUBOpportunities.Where(o => !o.ExclusaoLogica);

        var emails = await EmailsVisiveisAsync(usuarioEmail, cancellationToken);
        // EF.Constant gera IN ('a', 'b'): a lista como parâmetro usaria OPENJSON, que depende do nível de compatibilidade do banco
        // Membro ativo do Team Member também vê (acréscimo à regra do criador e do projeto); o Responsável Hub da solicitação também (17/11),
        // com leitura e escrita como um Team Member Read/Write (o que edita continua pelo perfil, HUBCamposRestritos)
        return context.HUBOpportunities
            .Where(o => !o.ExclusaoLogica
                        && (o.CriadoPorEmail == usuarioEmail || EF.Constant(emails).Contains(o.CriadoPorEmail!)
                            || o.AnalistaAtendimentoEmail == usuarioEmail
                            || o.TeamMembers.Any(m => m.Ativo && m.UsuarioEmail == usuarioEmail)));
    }

    private (string Usuario, List<string> Emails)? emailsCache;

    private async Task<List<string>> EmailsVisiveisAsync(string usuarioEmail, CancellationToken cancellationToken)
    {
        if (emailsCache is { } c && c.Usuario == usuarioEmail)
            return c.Emails;

        // Vira "ServiceProjectName IN (subconsulta)" no SQL: projeto nulo não casa, como na função
        var projetos = context.OpportunitiesSecurityAccess.AsNoTracking()
            .Where(a => a.UserName == usuarioEmail || a.UserEmail == usuarioEmail)
            .Select(a => a.ServiceProjectName);

        var emails = await context.OpportunitiesSecurityAccess.AsNoTracking()
            .Where(a => projetos.Contains(a.ServiceProjectName))
            .Select(a => a.UserEmail)
            .Distinct()
            .ToListAsync(cancellationToken);
        emails.RemoveAll(e => e is null);

        emailsCache = (usuarioEmail, emails);
        return emails;
    }
}
