using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class ContactsTypeDomainService(
        IContactsTypeRepository contactsTypeRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<ContactsType>(contactsTypeRepository, unitOfWork), IContactsTypeDomainService
    {
        private readonly IContactsTypeRepository _contactsTypeRepository = contactsTypeRepository ?? throw new ArgumentNullException(nameof(contactsTypeRepository));

        public async Task<IEnumerable<ContactsType>> GetActiveContactsTypesAsync()
        {
            return await _contactsTypeRepository.GetActiveContactsTypesAsync();
        }

        public async Task<ContactsType?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Código não pode ser nulo ou vazio", nameof(code));

            return await _contactsTypeRepository.GetByCodeAsync(code);
        }
    }
}
