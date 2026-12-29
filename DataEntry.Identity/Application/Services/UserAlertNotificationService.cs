using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;
using System.Collections.Generic;

namespace DataEntry.Identity.Application.Services
{
    public class UserAlertNotificationService : GenericApplicationService<UserAlertNotification, UserAlertNotificationDto, IUserAlertNotificationDomainService>, IUserAlertNotificationService
    {

        protected readonly IUserAlertNotificationDomainService _UserAlertNotificationDomainService;

        public UserAlertNotificationService(
        IUserAlertNotificationDomainService UserAlertNotificationDomainService,
        IMapper mapper) : base(UserAlertNotificationDomainService, mapper)
        {
            _UserAlertNotificationDomainService = UserAlertNotificationDomainService;
        }

        public async Task<IEnumerable<UserAlertNotificationDto>> GetAllByUser(int userId, int limit)
        {

            var entities = await _domainService.GetAllByUser(userId,limit);
            return _mapper.Map<IEnumerable<UserAlertNotificationDto>>(entities);

            
        }

        public async Task<UserAlertNotificationDto> GetByIdWithInfoAsync(int id)
        {
            var entity = await _domainService.GetByIdWithInfoAsync(id);
            return _mapper.Map<UserAlertNotificationDto>(entity);
        }

        public async Task<IEnumerable<UserAlertNotificationDto>> GetAllWithInfoAsync()
        {
            var entities = await _domainService.GetAllWithInfoAsync();
            return _mapper.Map<IEnumerable<UserAlertNotificationDto>>(entities);

        }

        public async Task MarkAsRead(UserAlertNotificationDto dto)
        {
            var entity = _mapper.Map<UserAlertNotification>(dto);
            await _domainService.MarkAsRead(entity);
        }
    }
}


