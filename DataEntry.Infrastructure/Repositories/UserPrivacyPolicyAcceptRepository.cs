using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;

namespace DataEntry.Infrastructure.Repositories
{
    public class UserPrivacyPolicyAcceptRepository : GenericRepository<UserPrivacyPolicyAccept>, IUserPrivacyPolicyAcceptRepository
    {
        public UserPrivacyPolicyAcceptRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<UserPrivacyPolicyAccept>> GetAllWithInfoAsync()
        {
            return await _dbSet
                .Include(spp => spp.PrivacyPolicy)
                .Include(spp => spp.User)
                .ToListAsync();
        }

        public async Task<bool> HasAcceptedLastPrivacyPolicy(int UserId, int PrivacyPolicyId)
        {

            return _dbSet.Any(w => w.UserId == UserId && w.PrivacyPolicyId == PrivacyPolicyId);
                 
        }




        // Aqui você pode adicionar métodos específicos para UserPrivacyPolicyAccept, se necessário
    }
}



