using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Application.Services
{
    public class ContactsTypeService(
        IContactsTypeDomainService contactsTypeDomainService, 
        IMapper mapper) : GenericApplicationService<ContactsType, ContactsTypeDto, IContactsTypeDomainService>(contactsTypeDomainService, mapper), IContactsTypeService
    {
        private readonly IContactsTypeDomainService _contactsTypeDomainService = contactsTypeDomainService ?? throw new ArgumentNullException(nameof(contactsTypeDomainService));
        private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

        public async Task<IEnumerable<ContactsTypeDto>> GetActiveContactsTypesAsync()
        {
            var activeContactsTypes = await _contactsTypeDomainService.GetActiveContactsTypesAsync();
            return _mapper.Map<IEnumerable<ContactsTypeDto>>(activeContactsTypes);
        }

        public async Task<ContactsTypeDto?> GetByCodeAsync(string code)
        {
            var contactsType = await _contactsTypeDomainService.GetByCodeAsync(code);
            return _mapper.Map<ContactsTypeDto?>(contactsType);
        }
    }
}
