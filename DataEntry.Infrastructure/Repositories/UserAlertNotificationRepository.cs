using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class UserAlertNotificationRepository : GenericRepository<UserAlertNotification>, IUserAlertNotificationRepository
    {
        public UserAlertNotificationRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<UserAlertNotification>> GetAllByUser(int userId, int limit)
        {

            // Busca todas as não lidas
            var unreadNotifications = await _dbSet
                .Include(n => n.UserSender)
                .Include(n => n.UserRecipient)
                .Where(n => (n.UserRecipientId == userId || n.UserRecipientId == null) && n.ReadDate == null)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();

            // Se já tiver {limit} ou mais, retorna só as não lidas
            if (unreadNotifications.Count >= limit)
                return unreadNotifications.Take(limit).ToList();

            // Calcula quantas faltam
            int remaining = limit - unreadNotifications.Count;

            // Busca as lidas mais recentes
            var readNotifications = await _dbSet
                .Include(n => n.UserSender)
                .Include(n => n.UserRecipient)
                .Where(n => (n.UserRecipientId == userId || n.UserRecipientId == null) && n.ReadDate != null)
                .OrderByDescending(n => n.CreatedDate)
                .Take(remaining)
                .ToListAsync();

            // Junta as duas listas
            return unreadNotifications.Concat(readNotifications).ToList();

        }

        public async Task<IEnumerable<UserAlertNotification>> GetAllWithInfoAsync()
        {

            // Busca as lidas mais recentes
            var readNotifications = await _dbSet
                .Include(n => n.UserSender)
                .Include(n => n.UserRecipient)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();


            return readNotifications.ToList();
        }

        public async Task<UserAlertNotification> GetByIdWithInfoAsync(int id)
        {

            // Busca as lidas mais recentes
            var readNotifications = await _dbSet
                .Where(n => n.Id == id)
                .Include(n => n.UserSender)
                .Include(n => n.UserRecipient)
                .OrderByDescending(n => n.CreatedDate)
                .FirstOrDefaultAsync();


            return readNotifications;
        }


        // Aqui você pode adicionar métodos específicos para UserAlertNotification, se necessário
    }
}


