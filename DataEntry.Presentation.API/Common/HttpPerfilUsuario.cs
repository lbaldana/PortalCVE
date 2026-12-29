using DataEntry.HUB.Application;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Interfaces.Repositories.HUB;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Presentation.Common;

// Perfil escolhido no login (X-User-ProfileId, enviado pelo portal) e confirmado no cadastro do usuário do e-mail.
// Só Central de Cadastro (3) e Administrador (1) contam como HUB; cabeçalho sem vínculo no cadastro conta como perfil comum.
// O perfil HUB também dá a visão de todas as solicitações (IHUBVisaoTotal, usada pela regra de acesso do repositório).
public sealed class HttpPerfilUsuario(IHttpContextAccessor accessor, ICurrentUser usuario, DataEntryDbContext context) : IPerfilUsuario, IHUBVisaoTotal
{
    public const string PerfilHeader = "X-User-ProfileId";
    private static readonly int[] PerfisHub = [1, 3];

    private bool? ehHub;

    public async Task<bool> EhHubAsync(CancellationToken cancellationToken)
    {
        if (ehHub.HasValue)
            return ehHub.Value;

        var cabecalho = accessor.HttpContext?.Request.Headers[PerfilHeader].FirstOrDefault();
        if (!int.TryParse(cabecalho, out var perfil) || !PerfisHub.Contains(perfil))
            return (ehHub = false).Value;

        var email = usuario.Email;
        ehHub = await context.UserSystemProfiles.AsNoTracking()
            .AnyAsync(p => p.SystemProfileId == perfil && p.User.Email == email, cancellationToken);
        return ehHub.Value;
    }

    public Task<bool> VeTodasAsync(CancellationToken cancellationToken) => EhHubAsync(cancellationToken);
}
