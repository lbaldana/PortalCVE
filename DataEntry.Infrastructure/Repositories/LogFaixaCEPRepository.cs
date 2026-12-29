using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Infrastructure.Repositories
{
    public class LogFaixaCEPRepository(DataEntryDbContext context) : GenericRepository<LogFaixaCEP>(context), ILogFaixaCEPRepository
    {

    }
}
