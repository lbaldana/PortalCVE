using DataEntry.Audit.Application.DTOs;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Interfaces
{
    public interface IIntegrationControlService : IGenericApplicationService<IntegrationControlDto>
    {
      
    }

}
