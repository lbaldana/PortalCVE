using System.Security.Claims;

namespace DataEntry.Presentation.API.Extensions
{

    public static class ClaimsPrincipalExtensions
    {
        public static string? GetClaim(this ClaimsPrincipal user, string param)
        {
            return user.FindFirst(param)?.Value;
        }

        /// <summary>
        /// Atualiza ou adiciona uma claim no ClaimsIdentity.
        /// </summary>
        public static void SetClaim(this ClaimsIdentity identity, string claimType, string value)
        {
            if (identity == null) return;

            var existingClaim = identity.FindFirst(claimType);
            if (existingClaim != null)
            {
                identity.RemoveClaim(existingClaim);
            }

            identity.AddClaim(new Claim(claimType, value));
        }

        // Adicione outros métodos conforme necessário
    }

}
