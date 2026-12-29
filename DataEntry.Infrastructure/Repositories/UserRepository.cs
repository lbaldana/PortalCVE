using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Repositories;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Client.Domain.Enums;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do UserRepository usando banco de dados real
    /// - IUserRepository (específico do domínio)
    /// - IRepository<User> (genérico do Shared)
    /// Conecta diretamente ao banco via Entity Framework
    /// </summary>
    public class UserRepository(DataEntryDbContext context, IDataEntryLogger<UserRepository> logger) : GenericRepository<User>(context), IUserRepository
    {
        private readonly IDataEntryLogger<UserRepository> _logger = logger;

        #region Implementação IRepository<User> (métodos genéricos)

        public new async Task<User> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogDebug("UserRepository: Buscando usuário por ID: {UserId}", id);

                var user = await _context.Users
                    .Include(u => u.Area) // Inclui área se necessário
                    .FirstOrDefaultAsync(u => u.UserID == id);

                if (user != null)
                {
                    _logger.LogDebug("UserRepository: Usuário encontrado - {UserName} ({Email})",
                        new { UserName = user.Name, Email = user.Email });
                }
                else
                {
                    _logger.LogDebug("UserRepository: Usuário não encontrado para ID: {UserId}", id);
                }

                return user!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao buscar usuário por ID: {UserId}", id);
                throw;
            }
        }

        public new async Task<IEnumerable<User>> GetAllAsync()
        {
            try
            {
                _logger.LogDebug("UserRepository: Buscando todos os usuários");

                var users = await _context.Users
                    .Include(u => u.Area)
                    .ToListAsync();

                _logger.LogDebug("UserRepository: {Count} usuários encontrados", users.Count);
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao buscar todos os usuários");
                throw;
            }
        }

        public new async Task<User> AddAsync(User entity)
        {
            try
            {
                _logger.LogDebug("UserRepository: Adicionando usuário: {Email}", entity.Email);

                var result = await base.AddAsync(entity);

                _logger.LogDebug("UserRepository: Usuário adicionado com ID: {UserId}", result.UserID);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao adicionar usuário: {Email}", entity.Email);
                throw;
            }
        }

        public new async Task UpdateAsync(User entity)
        {
            try
            {
                _logger.LogDebug("UserRepository: Atualizando usuário: {UserId} - {Email}",
                    new { UserId = entity.UserID, Email = entity.Email });

                await base.UpdateAsync(entity);

                _logger.LogDebug("UserRepository: Usuário atualizado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao atualizar usuário: {UserId}", entity.UserID);
                throw;
            }
        }

        public new async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogDebug("UserRepository: Deletando usuário: {UserId}", id);

                await base.DeleteAsync(id);

                _logger.LogDebug("UserRepository: Usuário deletado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao deletar usuário: {UserId}", id);
                throw;
            }
        }

        public new async Task<bool> ExistsAsync(int id)
        {
            try
            {
                var exists = await _context.Users.AnyAsync(u => u.UserID == id);
                _logger.LogDebug("UserRepository: Usuário {UserId} existe: {Exists}",
                    new { UserId = id, Exists = exists });
                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao verificar existência do usuário: {UserId}", id);
                throw;
            }
        }

        #endregion

        #region Métodos específicos do domínio Identity

        public async Task<User?> GetByEmailAsync(Email email)
        {
            try
            {
                _logger.LogDebug("UserRepository: Buscando usuário por email: {Email}", email.Value);

                var user = await _context.Users
                    .Include(u => u.Area)
                    .FirstOrDefaultAsync(u => u.Email == email.Value);

                if (user != null)
                {
                    _logger.LogDebug("UserRepository: Usuário encontrado - {UserName} (Ativo: {IsActive})",
                        new { UserName = user.Name, IsActive = user.IsActive });
                }
                else
                {
                    _logger.LogDebug("UserRepository: Usuário não encontrado para email: {Email}", email.Value);
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao buscar usuário por email: {Email}", email.Value);
                throw;
            }
        }

        public async Task<bool> ExistsByEmailAsync(Email email)
        {
            try
            {
                var exists = await _context.Users.AnyAsync(u => u.Email == email.Value);
                _logger.LogDebug("UserRepository: Email {Email} existe: {Exists}",
                    new { Email = email.Value, Exists = exists });
                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao verificar existência por email: {Email}", email.Value);
                throw;
            }
        }

        public async Task<List<User>> GetByRoleAsync(string role)
        {
            try
            {
                _logger.LogDebug("UserRepository: Buscando usuários por função: {Role}", role);

                var users = await _context.Users
                    .Include(u => u.Area)
                    .Where(u => u.Function == role)
                    .ToListAsync();

                _logger.LogDebug("UserRepository: {Count} usuários encontrados para função: {Role}",
                    new { Count = users.Count, Role = role });
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao buscar usuários por função: {Role}", role);
                throw;
            }
        }

        public async Task<List<User>> GetActiveUsersAsync()
        {
            try
            {
                _logger.LogDebug("UserRepository: Buscando usuários ativos");

                var users = await _context.Users
                    .Include(u => u.Area)
                    .Where(u => u.IsActive == true)
                    .ToListAsync();

                _logger.LogDebug("UserRepository: {Count} usuários ativos encontrados", users.Count);
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao buscar usuários ativos");
                throw;
            }
        }

        public async Task<User?> GetByEmailWithRolesAsync(Email email)
        {
            try
            {
                _logger.LogDebug("UserRepository: Buscando usuário com roles por email: {Email}", email.Value);

                var user = await _context.Users
                    .Include(u => u.Area) // Inclui área que pode ter informações de role
                    .FirstOrDefaultAsync(u => u.Email == email.Value);

                if (user != null)
                {
                    _logger.LogDebug("UserRepository: Usuário com roles encontrado - {UserName}", user.Name);
                }

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao buscar usuário com roles por email: {Email}", email.Value);
                throw;
            }
        }

        public async Task UpdateLastLoginAsync(User user)
        {
            try
            {
                _logger.LogDebug("UserRepository: Atualizando último login para usuário: {UserId}", user.UserID);

                user.LastLoginAt = DateTime.UtcNow;

                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                _logger.LogDebug("UserRepository: Último login atualizado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UserRepository: Erro ao atualizar último login do usuário: {UserId}", user.UserID);
                throw;
            }
        }
        #endregion

        public async Task<IEnumerable<User>> GetAllByProfileAsync(int systemProfileID)
        {
            return await _context.Users
                .Where(u => u.UserSystemProfiles.Any(usp => usp.SystemProfileId == systemProfileID))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
