using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Entities.HUB;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories.HUB;

public class HUBAnexoRepository(DataEntryDbContext context) : IHUBAnexoRepository
{
    public async Task<IReadOnlyList<HUBOpportunityAnexoCategoria>> CategoriasAtivasAsync(CancellationToken cancellationToken)
        => await context.Set<HUBOpportunityAnexoCategoria>().AsNoTracking()
            .Where(c => c.Ativa).OrderBy(c => c.Ordem).ThenBy(c => c.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<HUBOpportunityAnexo>> ListarAsync(long oportunidadeId, CancellationToken cancellationToken)
        => await context.Set<HUBOpportunityAnexo>().AsNoTracking()
            .Where(a => a.HUBOpportunityId == oportunidadeId && !a.ExclusaoLogica && a.Situacao == HUBOpportunityAnexo.Disponivel)
            .OrderBy(a => a.CreatedDate).ThenBy(a => a.Id).ToListAsync(cancellationToken);

    public Task<HUBOpportunityAnexo?> ObterAsync(long anexoId, CancellationToken cancellationToken)
        => context.Set<HUBOpportunityAnexo>().FirstOrDefaultAsync(a => a.Id == anexoId && !a.ExclusaoLogica, cancellationToken);

    public Task<byte[]?> ConteudoAsync(long anexoId, CancellationToken cancellationToken)
        => context.Set<HUBOpportunityAnexoConteudo>().AsNoTracking()
            .Where(c => c.AnexoId == anexoId).Select(c => (byte[]?)c.Conteudo).FirstOrDefaultAsync(cancellationToken);

    // Metadados e conteúdo na mesma transação (o conteúdo usa o Id gerado do anexo)
    public async Task AdicionarAsync(HUBOpportunityAnexo anexo, byte[] conteudo, CancellationToken cancellationToken)
    {
        await using var transacao = await context.Database.BeginTransactionAsync(cancellationToken);
        context.Set<HUBOpportunityAnexo>().Add(anexo);
        await context.SaveChangesAsync(cancellationToken);
        context.Set<HUBOpportunityAnexoConteudo>().Add(new HUBOpportunityAnexoConteudo { AnexoId = anexo.Id, Conteudo = conteudo, CreatedDate = anexo.CreatedDate });
        await context.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);
    }

    public Task SalvarAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
