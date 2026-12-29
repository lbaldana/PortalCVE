using AutoMapper;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Identity.Domain.Services;
using DataEntry.Shared.Common.Extensions;
using DataEntry.Shared.Common.Services;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;

namespace DataEntry.Client.Application.Services
{
    public class CNPJInfoService : GenericApplicationService<CNPJInfo, CNPJInfoDto, ICNPJInfoDomainService>, ICNPJInfoService
    {
        public CNPJInfoService(ICNPJInfoDomainService domainService, IMapper mapper) : base(domainService, mapper)
        {
        }
    }
}