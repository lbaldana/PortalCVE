using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Client.Domain.Enums;

namespace DataEntry.Infrastructure.Repositories
{
    public class ClientResponsiblePersonnelRepository(DataEntryDbContext context) : GenericRepository<ClientResponsiblePersonnel>(context), IClientResponsiblePersonnelRepository
    {
        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetActiveAsync()
        {
            return await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetByClientAsync(int clientId)
        {
            return await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ClientID == clientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetByUserAsync(int userId)
        {
            return await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.UserID == userId)
                .ToListAsync();
        }

        public async Task<ClientResponsiblePersonnel?> GetByClientAndUserAsync(int clientId, int userId)
        {
            return await _context.Set<ClientResponsiblePersonnel>()
                .FirstOrDefaultAsync(crp => crp.ClientID == clientId && crp.UserID == userId);
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetByResponsibilityTypeAsync(int responsibilityTypeId)
        {
            return await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ResponsibilityTypeID == responsibilityTypeId && crp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetActiveByClientAsync(int clientId)
        {
            return await _context.Set<ClientResponsiblePersonnel>()
                .Where(crp => crp.ClientID == clientId && crp.IsActive)
                .ToListAsync();
        }

        /// <summary>
        /// Busca pessoas responsáveis por cliente com informações completas do usuário e tipo de responsabilidade
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        public async Task<IEnumerable<ClientResponsiblePersonnelWithUserDto>> GetByClientWithUserInfoAsync(int clientId)
        {
            var query = from crp in _context.Set<ClientResponsiblePersonnel>()
                       join rt in _context.Set<ResponsibilityType>() on crp.ResponsibilityTypeID equals rt.ResponsibilityTypeID
                       join u in _context.Set<User>() on crp.UserID equals u.UserID
                       join a in _context.Set<Area>() on u.AreaID equals a.AreaID into areaJoin
                       from area in areaJoin.DefaultIfEmpty()
                       where crp.ClientID == clientId
                       select new ClientResponsiblePersonnelWithUserDto
                       {
                           ClientResponsiblePersonnelID = crp.ClientResponsiblePersonnelID,
                           ClientID = crp.ClientID,
                           UserID = crp.UserID,
                           ResponsibilityTypeID = crp.ResponsibilityTypeID,
                           ResponsibilityTypeName = rt.Name,
                           ResponsibilityTypeCode = rt.Code,
                           IsActive = crp.IsActive,
                           ChangedByUserID = crp.ChangedByUserID ?? 0,
                           CreatedDate = crp.CreatedDate,
                           ModifiedDate = crp.ModifiedDate,
                           UserName = u.Name,
                           UserEmail = u.Email,
                           UserFunction = u.Function,
                           UserArea = area != null ? area.Name : null,
                           UserIsActive = u.IsActive
                       };

            return await query.ToListAsync();
        }

        /// <summary>
        /// Busca todos os tipos de responsabilidade ativos
        /// </summary>
        /// <returns>Lista de tipos de responsabilidade ativos</returns>
        public async Task<IEnumerable<ResponsibilityTypeDto>> GetActiveResponsibilityTypesAsync()
        {
            return await _context.Set<ResponsibilityType>()
                .Where(rt => rt.IsActive)
                .Select(rt => new ResponsibilityTypeDto
                {
                    ResponsibilityTypeID = rt.ResponsibilityTypeID,
                    Name = rt.Name,
                    Code = rt.Code,
                    Description = rt.Description,
                    IsActive = rt.IsActive
                })
                .ToListAsync();
        }

        /// <summary>
        /// Busca usuários ativos para dropdown
        /// </summary>
        /// <returns>Lista de usuários ativos</returns>
        public async Task<IEnumerable<ActiveUserDto>> GetActiveUsersAsync()
        {
            return await _context.Set<User>()
                .Where(u => u.IsActive)
                .Select(u => new ActiveUserDto
                {
                    UserID = u.UserID,
                    Name = u.Name,
                    Email = u.Email,
                    Function = u.Function,
                    Area = u.Area != null ? u.Area.Name : null,
                    IsActive = u.IsActive
                })
                .ToListAsync();
        }

        /// <summary>
        /// Retorna o responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        public async Task<ClientResponsiblePersonnelWithUserDto?> GetRegistrationCenterUserAsync(int clientId)
        {
            var query = from crp in _context.Set<ClientResponsiblePersonnel>()
                        join rt in _context.Set<ResponsibilityType>() on crp.ResponsibilityTypeID equals rt.ResponsibilityTypeID
                        join u in _context.Set<User>() on crp.UserID equals u.UserID
                        join a in _context.Set<Area>() on u.AreaID equals a.AreaID into areaJoin
                        from area in areaJoin.DefaultIfEmpty()
                        where crp.ClientID == clientId && crp.ResponsibilityTypeID == (int)ResponsibleTypeEnum.RegistrationCentral 
                        orderby crp.ModifiedDate descending // ordena do mais recente para o mais antigo
                        select new ClientResponsiblePersonnelWithUserDto
                        {
                            ClientResponsiblePersonnelID = crp.ClientResponsiblePersonnelID,
                            ClientID = crp.ClientID,
                            UserID = crp.UserID,
                            ResponsibilityTypeID = crp.ResponsibilityTypeID,
                            ResponsibilityTypeName = rt.Name,
                            ResponsibilityTypeCode = rt.Code,
                            IsActive = crp.IsActive,
                            ChangedByUserID = crp.ChangedByUserID ?? 0,
                            CreatedDate = crp.CreatedDate,
                            ModifiedDate = crp.ModifiedDate,
                            UserName = u.Name,
                            UserEmail = u.Email,
                            UserFunction = u.Function,
                            UserArea = area != null ? area.Name : null,
                            UserIsActive = u.IsActive
                        };

            // Retorna apenas o último registro
            return await query.FirstOrDefaultAsync();
        }

    }
}
