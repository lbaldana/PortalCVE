using System;
using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataEntry.Client.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Application.Interfaces
{
    public interface ILogFaixaCEPService : IGenericApplicationService<LogFaixaCEPDto>
    {
    }
}
