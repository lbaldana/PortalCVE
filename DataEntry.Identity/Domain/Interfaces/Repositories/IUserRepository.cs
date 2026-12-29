using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Repositories
{
    /// <summary>
    /// Repository específico para User que herda do genérico
    /// e adiciona métodos específicos do domínio Identity
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        // Métodos específicos do domínio Identity
        Task<User?> GetByEmailAsync(Email email);
        Task<bool> ExistsByEmailAsync(Email email);
        Task<List<User>> GetByRoleAsync(string role);
        Task<List<User>> GetActiveUsersAsync();
        Task<User?> GetByEmailWithRolesAsync(Email email);
        Task UpdateLastLoginAsync(User user);
        Task<IEnumerable<User>> GetAllByProfileAsync(int systemProfileID);
    }
}