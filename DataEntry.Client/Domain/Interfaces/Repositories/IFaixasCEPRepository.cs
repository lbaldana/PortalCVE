using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IFaixasCEPRepository : IRepository<FaixasCEP>
    {
        Task<IEnumerable<FaixasCEP>> GetByLocalidadeUFAsync(string localidade, string uf);
    }
}
