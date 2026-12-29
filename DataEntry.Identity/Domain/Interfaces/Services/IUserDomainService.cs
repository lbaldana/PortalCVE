using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Enums;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Services
{
    public interface IUserDomainService : IGenericDomainService<User>
    {
        /// <summary>
        /// Valida se as credenciais são válidas para autenticação
        /// </summary>
        Task<bool> ValidateCredentialsAsync(Email email, string plainTextPassword);

        /// <summary>
        /// Verifica se um email já está em uso
        /// </summary>
        Task<bool> IsEmailAlreadyInUseAsync(Email email);

        /// <summary>
        /// Cria um novo usuário com validações de domínio
        /// </summary>
        Task<User> CreateUserAsync(Email email, string plainTextPassword, string name, UserRole role);

        /// <summary>
        /// Valida se a senha atende às políticas de segurança
        /// </summary>
        bool ValidatePasswordPolicy(string plainTextPassword);

        /// <summary>
        /// Atualiza a data do último login do usuário
        /// </summary>
        Task UpdateLastLoginAsync(User user);

        /// <summary>
        /// Verifica se o usuário está ativo
        /// </summary>
        bool IsUserActive(User user);

        /// <summary>
        /// Busca usuário por email
        /// </summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Busca todos os usuários ativos (isActive = true)
        /// </summary>
        Task<IEnumerable<User>> GetActiveUsersAsync();

        Task<IEnumerable<User>> GetAllByProfileAsync(int systemProfileID);
    }
}