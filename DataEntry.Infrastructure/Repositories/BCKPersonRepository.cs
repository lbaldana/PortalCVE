using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using DataEntry.Client.Application.DTOs;
using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKPersonRepository(DataEntryDbContext context) : GenericRepository<BCKPerson>(context), IBCKPersonRepository
    {
        public async Task<IEnumerable<BCKPerson>> GetActiveAsync()
        {
            return await _context.Set<BCKPerson>()
                .Where(bp => bp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<BCKPerson>> GetByClientAsync(int clientId)
        {
            return await _context.Set<BCKPerson>()
                .Where(bp => bp.ClientID == clientId && bp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<BCKPerson>> GetByBCKAsync(int bckId)
        {
            return await _context.Set<BCKPerson>()
                .Where(bp => bp.BCKId == bckId && bp.IsActive)
                .ToListAsync();
        }

        public async Task<BCKPerson?> GetByClientAndPersonAsync(int clientId, int personId)
        {
            return await _context.Set<BCKPerson>()
                .FirstOrDefaultAsync(bp => bp.ClientID == clientId && bp.PersonID == personId && bp.IsActive);
        }

        public async Task<BCKPerson?> GetByBCKAndPersonAsync(int bckId, int personId)
        {
            return await _context.Set<BCKPerson>()
                .FirstOrDefaultAsync(bp => bp.BCKId == bckId && bp.PersonID == personId && bp.IsActive);
        }

        public async Task<IEnumerable<BCKPerson>> GetByPersonnelTypeAsync(int personnelTypeId)
        {
            return await _context.Set<BCKPerson>()
                .Where(bp => bp.BCKPersonnelTypeId == personnelTypeId && bp.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<BCKPerson>> GetByClientWithRelationsAsync(int clientId)
        {
            try
            {
                return await _context.Set<BCKPerson>()
                    .Include(bp => bp.Person)
                        .ThenInclude(p => p.PersonContacts)
                    .Include(bp => bp.BCKPersonnelType)
                    .Where(bp => bp.ClientID == clientId && bp.IsActive)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                string a = "b";
                return null;
            }
        }

        public async Task<IEnumerable<ExecutivesStepDataDto>> GetByClientWithContactTypesAsync(int clientId)
        {
            // Fazer join direto com ContactsType para trazer os nomes dos tipos de contato
            var executives = await _context.Set<BCKPerson>()
                .Include(bp => bp.Person)
                .Include(bp => bp.BCKPersonnelType)
                .Where(bp => bp.ClientID == clientId && bp.IsActive)
                .ToListAsync();

            var result = new List<ExecutivesStepDataDto>();

            foreach (var executive in executives)
            {
                if (executive.Person != null)
                {
                    // Fazer join direto com ContactsTypes para obter os nomes dos tipos de contato
                    var contactsWithTypes = await _context.Set<PersonContacts>()
                        .Join(
                            _context.Set<ContactsType>(),
                            pc => pc.ContactsTypeID,
                            ct => ct.ContactsTypeID,
                            (pc, ct) => new
                            {
                                PersonContact = pc,
                                ContactTypeName = ct.Name,
                                ContactTypeCode = ct.Code
                            }
                        )
                        .Where(x => x.PersonContact.PersonID == executive.Person.PersonID && x.PersonContact.IsActive)
                        .ToListAsync();

                    var executiveDto = new ExecutivesStepDataDto
                    {
                        BCKPersonID = executive.BCKPersonID,
                        PersonID = executive.PersonID,
                        ClientID = executive.ClientID,
                        BCKPersonnelTypeId = executive.BCKPersonnelTypeId,
                        Description = executive.Description,
                        BCKId = executive.BCKId,
                        FirstName = executive.Person.FirstName ?? string.Empty,
                        LastName = executive.Person.LastName ?? string.Empty,
                        MiddleName = executive.Person.MiddleName,
                        DocumentNumber = executive.Person.DocumentNumber ?? string.Empty,
                        DocumentTypeID = executive.Person.DocumentTypeID,
                        PersonnelTypeName = executive.BCKPersonnelType?.Name ?? string.Empty,
                        PersonnelTypeCode = executive.BCKPersonnelType?.Code ?? string.Empty,
                        IsActive = executive.IsActive,
                        CreatedDate = executive.CreatedDate,
                        ModifiedDate = executive.ModifiedDate,
                        Date_Expiration_BCK_Normal = executive.Date_Expiration_BCK_Normal,
                        Date_Expiration_BCK_Adicional = executive.Date_Expiration_BCK_Adicional,
                        Date_Expiration_BCK_Sancoes = executive.Date_Expiration_BCK_Sancoes,
                        Contacts = contactsWithTypes.Select(ct => new PersonContactDto
                        {
                            PersonContactID = ct.PersonContact.PersonContactID,
                            PersonID = ct.PersonContact.PersonID,
                            ContactsTypeID = ct.PersonContact.ContactsTypeID,
                            ContactValue = ct.PersonContact.ContactValue ?? string.Empty,
                            Description = ct.PersonContact.Description,
                            IsActive = ct.PersonContact.IsActive,
                            CreatedDate = ct.PersonContact.CreatedDate,
                            ModifiedDate = ct.PersonContact.ModifiedDate,
                            ContactTypeName = ct.ContactTypeName,
                            ContactTypeCode = ct.ContactTypeCode,
                            isFromBackend = true
                        }).ToList()
                    };

                    result.Add(executiveDto);
                }
            }

            return result;
        }
    }
}