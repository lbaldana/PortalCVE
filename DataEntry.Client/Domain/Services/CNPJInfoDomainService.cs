using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Shared.Common.Extensions;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using System.Collections.Generic;
using System.Linq;

namespace DataEntry.Client.Domain.Services
{
    public class CNPJInfoDomainService(
       ICNPJInfoRepository cNPJInfoRepository,
       IUnitOfWork unitOfWork) : GenericDomainService<CNPJInfo>(cNPJInfoRepository, unitOfWork), ICNPJInfoDomainService
    {
        private ICNPJInfoRepository _CNPJInfoRepository = cNPJInfoRepository ?? throw new ArgumentNullException(nameof(cNPJInfoRepository));



    }
}

