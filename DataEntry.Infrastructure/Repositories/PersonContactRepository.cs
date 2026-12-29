using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Application.DTOs;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Infrastructure.Repositories
{
    public class PersonContactRepository(DataEntryDbContext context) : GenericRepository<PersonContacts>(context), IPersonContactRepository
    {
        public async Task<IEnumerable<PersonContacts>> GetByPersonIdAsync(int personId)
        {
            return await _context.Set<PersonContacts>()
                .Where(pc => pc.PersonID == personId)
                .ToListAsync();
        }

        public async Task<IEnumerable<PersonContacts>> GetActiveByPersonIdAsync(int personId)
        {
            return await _context.Set<PersonContacts>()
                .Where(pc => pc.PersonID == personId && pc.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<PersonContactWithTypeDto>> GetActiveByPersonIdWithContactTypesAsync(int personId)
        {
            // Fazer join com ContactsTypes para obter os nomes dos tipos de contato
            var contactsWithTypes = await _context.Set<PersonContacts>()
                .Join(
                    _context.Set<ContactsType>(),
                    pc => pc.ContactsTypeID,
                    ct => ct.ContactsTypeID,
                    (pc, ct) => new PersonContactWithTypeDto
                    {
                        PersonContactID = pc.PersonContactID,
                        PersonID = pc.PersonID,
                        ContactsTypeID = pc.ContactsTypeID,
                        ContactTypeName = ct.Name,
                        ContactTypeCode = ct.Code,
                        ContactValue = pc.ContactValue,
                        Description = pc.Description,
                        IsActive = pc.IsActive,
                        CreatedDate = pc.CreatedDate,
                        ModifiedDate = pc.ModifiedDate
                    }
                )
                .Where(x => x.PersonID == personId && x.IsActive)
                .ToListAsync();

            return contactsWithTypes;
        }

        public async Task<PersonContacts?> GetByPersonAndValueAndTypeAsync(int personId, string contactValue, int contactTypeId)
        {
            return await _context.Set<PersonContacts>()
                .FirstOrDefaultAsync(pc => pc.PersonID == personId &&
                                         pc.ContactValue == contactValue &&
                                         pc.ContactsTypeID == contactTypeId);
        }

        public async Task<IEnumerable<PersonContacts>> GetByContactTypeAsync(int contactTypeId)
        {
            return await _context.Set<PersonContacts>()
                .Where(pc => pc.ContactsTypeID == contactTypeId && pc.IsActive)
                .ToListAsync();
        }
    }
}
