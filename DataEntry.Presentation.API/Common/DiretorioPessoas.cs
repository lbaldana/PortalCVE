using DataEntry.HUB.Application;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Presentation.Common;

// Mesma tabela da pesquisa de pessoas da tela (api/User/Search)
public sealed class DiretorioPessoas(DataEntryDbContext context) : IDiretorioPessoas
{
    public async Task<IReadOnlySet<string>> ExistentesAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken)
    {
        if (emails.Count == 0)
            return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // EF.Constant gera IN ('a', 'b'): a lista como parâmetro usaria OPENJSON, que depende do nível de compatibilidade do banco
        var existentes = await context.Users.AsNoTracking()
            .Where(u => EF.Constant(emails.ToList()).Contains(u.Email))
            .Select(u => u.Email)
            .ToListAsync(cancellationToken);
        return new HashSet<string>(existentes, StringComparer.OrdinalIgnoreCase);
    }

    public Task<string?> NomeAsync(string email, CancellationToken cancellationToken)
        => context.Users.AsNoTracking().Where(u => u.Email == email).Select(u => (string?)u.Name).FirstOrDefaultAsync(cancellationToken);
}
