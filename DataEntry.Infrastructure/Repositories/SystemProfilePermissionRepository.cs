using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;

namespace DataEntry.Infrastructure.Repositories
{
    public class SystemProfilePermissionRepository : GenericRepository<SystemProfilePermission>, ISystemProfilePermissionRepository
    {
        public SystemProfilePermissionRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<SystemProfilePermission>> GetAllWithInfoAsync()
        {
            return await _dbSet
                .Include(spp => spp.SystemProfile)
                .Include(spp => spp.Permission)
                .ToListAsync();
        }

        public async Task<IEnumerable<SystemProfilePermission>> GetBySystemProfileIdWithInfoAsync(int id)
        {
            return await _dbSet
              .Where(spp => spp.SystemProfileId == id)
              .Include(spp => spp.SystemProfile)
              .Include(spp => spp.Permission)
              .ToListAsync();
        }

        public ICollection<Permission> GetBySystemProfilesId(List<int> guids, string type)
        {
            if (string.IsNullOrEmpty(type) == false)
            {
                return _dbSet.Where(w => guids.Contains(w.SystemProfileId) && w.Permission.Type.ToLower().Equals(type.ToLower())).Select(s => s.Permission).Distinct().ToList();
            }
            else
            {
                return _dbSet.Where(w => guids.Contains(w.SystemProfileId)).Select(s => s.Permission).Distinct().ToList();
            }
        }

        // Aqui você pode adicionar métodos específicos para SystemProfilePermission, se necessário
    }
}


