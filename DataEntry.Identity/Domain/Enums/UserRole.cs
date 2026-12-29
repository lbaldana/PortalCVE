namespace DataEntry.Identity.Domain.Enums
{
    /// <summary>
    /// Roles/Funções dos usuários no sistema
    /// </summary>
    public enum UserRole
    {
        PMO = 1,
        Manager = 2,
        Partner = 3
    }

    /// <summary>
    /// Extensions para facilitar o uso do enum
    /// </summary>
    public static class UserRoleExtensions
    {
        public static string ToDisplayName(this UserRole role)
        {
            return role switch
            {
                UserRole.PMO => "PMO",
                UserRole.Manager => "Manager",
                UserRole.Partner => "Partner",
                _ => role.ToString()
            };
        }

        public static UserRole FromString(string role)
        {
            return role?.ToUpperInvariant() switch
            {
                "PMO" => UserRole.PMO,
                "MANAGER" => UserRole.Manager,
                "PARTNER" => UserRole.Partner,
                _ => throw new ArgumentException($"Role '{role}' não é válido")
            };
        }

        public static List<string> GetAllRoles()
        {
            return Enum.GetValues<UserRole>()
                       .Select(r => r.ToDisplayName())
                       .ToList();
        }
    }
} 