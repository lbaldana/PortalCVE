using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repositório para operações de status de cliente
    /// </summary>
    public class CNPJInfoRepository(DataEntryDbContext context) : GenericRepository<CNPJInfo>(context), ICNPJInfoRepository
    {

    }
}
