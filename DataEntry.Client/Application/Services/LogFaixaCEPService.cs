using AutoMapper;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Services
{
    public class LogFaixaCEPService : GenericApplicationService<LogFaixaCEP, LogFaixaCEPDto, ILogFaixaCEPDomainService>, ILogFaixaCEPService
    {
        private readonly ILogFaixaCEPDomainService _domainService;

        private readonly IMapper _mapper;
        private readonly ILogger<LogFaixaCEPService> _logger;

        public LogFaixaCEPService(
            ILogFaixaCEPDomainService domainService,
            IMapper mapper,
            ILogger<LogFaixaCEPService> logger) : base(domainService, mapper)
        {
            _domainService = domainService ?? throw new ArgumentNullException(nameof(domainService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        
    }
}
