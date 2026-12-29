namespace DataEntry.HUB.Application;

// Pessoas da pesquisa da tela (mesma tabela de usuários do portal)
public interface IDiretorioPessoas
{
    Task<IReadOnlySet<string>> ExistentesAsync(IReadOnlyCollection<string> emails, CancellationToken cancellationToken);
    Task<string?> NomeAsync(string email, CancellationToken cancellationToken);
}
