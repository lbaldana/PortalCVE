using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Interfaces.Services;
using AutoMapper;
using DataEntry.Shared.Common.Services;
using DataEntry.Client.Domain.Entities;

namespace DataEntry.Client.Application.Services
{
    /// <summary>
    /// Application Service para operações de pessoal responsável pelo cliente
    /// </summary>
    public class ResponsiblePersonnelService : GenericApplicationService<ClientResponsiblePersonnel, ClientResponsiblePersonnelDto, IResponsiblePersonnelDomainService>, IResponsiblePersonnelService
    {
        private readonly IResponsiblePersonnelDomainService _domainService;
        private readonly IMapper _mapper;

        public ResponsiblePersonnelService(
            IResponsiblePersonnelDomainService domainService,
            IMapper mapper) : base(domainService, mapper)
        {
            _domainService = domainService;
            _mapper = mapper;
        }

        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        public async Task<ClientResponsiblePersonnelDto> AddResponsiblePersonnelAsync(CreateClientResponsiblePersonnelDto createDto)
        {
            // Mapear para entidade
            var entity = _mapper.Map<ClientResponsiblePersonnel>(createDto);
            
            // Adicionar via domain service
            var result = await _domainService.AddResponsiblePersonnelAsync(entity);
            
            // Mapear resultado de volta para DTO
            return _mapper.Map<ClientResponsiblePersonnelDto>(result);
        }

        /// <summary>
        /// Busca pessoas responsáveis por cliente
        /// </summary>
        public async Task<IEnumerable<ClientResponsiblePersonnelDto>> GetByClientAsync(int clientId)
        {
            var entities = await _domainService.GetByClientAsync(clientId);
            return _mapper.Map<IEnumerable<ClientResponsiblePersonnelDto>>(entities);
        }

        /// <summary>
        /// Remove uma pessoa responsável
        /// </summary>
        public async Task<bool> RemoveResponsiblePersonnelAsync(int responsiblePersonnelId)
        {
            return await _domainService.RemoveResponsiblePersonnelAsync(responsiblePersonnelId);
        }
    }
}
