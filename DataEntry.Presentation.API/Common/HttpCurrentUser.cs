using DataEntry.HUB.Application;
using System.Security.Claims;

namespace DataEntry.Presentation.Common;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public const string DebugEmailHeader = "X-Debug-User-Email";

    // Mesma ordem do CurrentUserService (Identity.Name, e-mail, preferred_username), mais upn para tokens v1.
    private static readonly string[] ClaimsDeEmail =
        [ClaimTypes.Email, "email", "preferred_username", ClaimTypes.Upn, "upn", "unique_name"];

    public string Email
    {
        get
        {
            var contexto = accessor.HttpContext;
            var usuario = contexto?.User;

            string? email = null;
            if (usuario?.Identity?.IsAuthenticated == true)
            {
                email = new[] { usuario.Identity.Name }
                    .Concat(ClaimsDeEmail.Select(c => usuario.FindFirst(c)?.Value))
                    .FirstOrDefault(EhEmail);
            }

#if DEBUG
            // Só no build DEBUG e só sem token: permite testar a API direto (Swagger/Postman)
            if (email is null)
                email = contexto?.Request.Headers[DebugEmailHeader].FirstOrDefault()?.Trim();
#endif

            return EhEmail(email)
                ? email!.Trim()
                : throw new UnauthorizedAccessException("Usuário não identificado.");
        }
    }

    private static bool EhEmail(string? valor) =>
        !string.IsNullOrWhiteSpace(valor) && valor.Contains('@');
}
