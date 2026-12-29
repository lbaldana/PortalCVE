using System.Runtime.InteropServices.Marshalling;
using System.Security.Claims;
namespace DataEntry.Presentation.MVC.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static string GetUserIdentifier(this ClaimsPrincipal user)
        {
            if (user == null)
                return null;

            // Tenta pegar o email primeiro
            var email = user.FindFirst("preferred_username")?.Value
                        ?? user.FindFirst("email")?.Value;

            

            if (!string.IsNullOrEmpty(email))
                return email;

            // Se não achou email, pega o nome
            var name = user.FindFirst(ClaimTypes.Name)?.Value
                        ?? user.FindFirst("name")?.Value;

            return !string.IsNullOrEmpty(name) ? name : "Usuário não autenticado";
        }


        public static int GetUserId(this ClaimsPrincipal user)
        {
            if (user == null)
                return 0;

            // Tenta pegar o email primeiro
            var id = Convert.ToInt32(user.FindFirst("UserId")?.Value);
            return id;              



          
        }
    }

}
