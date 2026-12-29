using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Client.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace DataEntry.Client.Application.Services
{
    /// <summary>
    /// Serviço de aplicação para pessoas BCK (Background Check)
    /// </summary>
    public class BCKPersonService : IBCKPersonService
    {
        private readonly ILogger<BCKPersonService> _logger;
        private readonly IBCKDomainService _bckDomainService;
        private readonly IPersonRepository _personRepository;
        private readonly IPersonContactRepository _personContactRepository;

        public BCKPersonService(
            ILogger<BCKPersonService> logger,
            IBCKDomainService bckDomainService,
            IPersonRepository personRepository,
            IPersonContactRepository personContactRepository)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _bckDomainService = bckDomainService ?? throw new ArgumentNullException(nameof(bckDomainService));
            _personRepository = personRepository ?? throw new ArgumentNullException(nameof(personRepository));
            _personContactRepository = personContactRepository ?? throw new ArgumentNullException(nameof(personContactRepository));
        }

        /// <summary>
        /// Busca pessoa por número de documento
        /// </summary>
        /// <param name="documentNumber">Número do documento</param>
        /// <param name="documentTypeId">Tipo do documento (opcional)</param>
        /// <returns>Dados da pessoa se encontrada</returns>
        public async Task<PersonDto?> SearchPersonByDocumentAsync(string documentNumber, int? documentTypeId = null)
        {
            try
            {
                _logger.LogInformation("Buscando pessoa por documento: {DocumentNumber}", documentNumber);

                // Buscar pessoa por documento usando o repositório
                var person = await _personRepository.GetByDocumentNumberAsync(documentNumber);

                if (person == null)
                {
                    _logger.LogInformation("Pessoa não encontrada com documento: {DocumentNumber}", documentNumber);
                    return null;
                }

                // Verificar se a pessoa está ativa
                if (!person.IsActive)
                {
                    _logger.LogInformation("Pessoa encontrada mas está inativa: {DocumentNumber}", documentNumber);
                    return null;
                }

                // Verificar se o tipo de documento corresponde (se especificado)
                if (documentTypeId.HasValue && person.DocumentTypeID != documentTypeId.Value)
                {
                    _logger.LogInformation("Pessoa encontrada mas tipo de documento não corresponde: {DocumentNumber}, Esperado: {ExpectedType}, Encontrado: {FoundType}", 
                        documentNumber, documentTypeId.Value, person.DocumentTypeID);
                    return null;
                }

                // Buscar contatos da pessoa com tipos de contato
                var contacts = await _personContactRepository.GetActiveByPersonIdWithContactTypesAsync(person.PersonID);
                
                // Mapear contatos para DTOs
                var contactDtos = contacts.Select(c => new PersonContactDto
                {
                    PersonContactID = c.PersonContactID,
                    PersonID = c.PersonID,
                    ContactsTypeID = c.ContactsTypeID,
                    ContactValue = c.ContactValue,
                    Description = c.Description,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    ModifiedDate = c.ModifiedDate,
                    // Usar os nomes reais dos tipos de contato
                    ContactTypeName = c.ContactTypeName,
                    ContactTypeCode = c.ContactTypeCode
                }).ToList();

                // Mapear para DTO e retornar
                var personDto = new PersonDto
                {
                    PersonID = person.PersonID,
                    FirstName = person.FirstName,
                    MiddleName = person.MiddleName,
                    LastName = person.LastName,
                    DocumentNumber = person.DocumentNumber,
                    DocumentTypeID = person.DocumentTypeID,
                    IsActive = person.IsActive,
                    CreatedDate = person.CreatedDate,
                    ModifiedDate = person.ModifiedDate,
                    Contacts = contactDtos
                };

                _logger.LogInformation("Pessoa encontrada com sucesso: {PersonId}, Nome: {FullName}, Contatos: {ContactCount}", 
                    person.PersonID, personDto.FullName, contactDtos.Count);
                
                return personDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                                 "Erro ao buscar pessoa por documento: {DocumentNumber}",
                                 documentNumber);
                return null;
            }
        }

        /// <summary>
        /// Cria uma nova pessoa no sistema
        /// </summary>
        /// <param name="personDto">Dados da pessoa a ser criada</param>
        /// <returns>Pessoa criada com sucesso</returns>
        public async Task<BCKPersonDto> CreatePersonAsync(CreateBCKPersonDto personDto)
        {
            try
            {
                _logger.LogInformation("Criando nova pessoa...");

                // TODO: Implementar criação de pessoa usando o domain service
                // Por enquanto, retorna um mock para desenvolvimento
                _logger.LogWarning("Método CreatePersonAsync ainda não implementado");
                
                var mockPerson = new BCKPersonDto
                {
                    BCKPersonID = 0,
                    PersonID = 0,
                    ClientID = 0,
                    BCKPersonnelTypeId = personDto.BCKPersonnelTypeId,
                    Description = personDto.Description,
                    BCKId = 0,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    FirstName = personDto.FirstName,
                    LastName = personDto.LastName,
                    MiddleName = personDto.MiddleName,
                    DocumentNumber = personDto.DocumentNumber,
                    DocumentTypeID = personDto.DocumentTypeID,
                    PersonnelTypeName = string.Empty,
                    PersonnelTypeCode = string.Empty,
                    Contacts = new List<PersonContactDto>()
                };

                return mockPerson;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                                 "Erro ao criar pessoa");

                throw;
            }
        }

        /// <summary>
        /// Cria novos contatos para uma pessoa
        /// </summary>
        /// <param name="personId">ID da pessoa</param>
        /// <param name="contacts">Lista de contatos a serem criados</param>
        /// <returns>Lista de contatos criados</returns>
        public async Task<IEnumerable<PersonContactDto>> CreatePersonContactsAsync(int personId, IEnumerable<CreatePersonContactDto> contacts)
        {
            try
            {
                _logger.LogInformation("Criando {ContactCount} novos contatos para pessoa {PersonId}...", contacts.Count(), personId);

                if (!contacts.Any())
                {
                    _logger.LogInformation("Nenhum contato para criar");
                    return new List<PersonContactDto>();
                }

                var createdContacts = new List<PersonContactDto>();

                foreach (var contact in contacts)
                {
                    // TODO: Implementar criação de contato usando o domain service
                    // Por enquanto, simula a criação
                    var createdContact = new PersonContactDto
                    {
                        PersonContactID = DateTime.Now.Millisecond, // ID temporário
                        PersonID = personId,
                        ContactsTypeID = contact.ContactsTypeID,
                        ContactValue = contact.ContactValue,
                        Description = contact.Description,
                        IsActive = true,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow,
                        ContactTypeName = string.Empty, // Será preenchido pelo relacionamento
                        ContactTypeCode = string.Empty, // Será preenchido pelo relacionamento
                        isFromBackend = false // Contato criado pelo usuário
                    };

                    createdContacts.Add(createdContact);
                    _logger.LogInformation("Contato criado: Tipo {ContactTypeId} - {ContactValue}", contact.ContactsTypeID, contact.ContactValue);
                }

                _logger.LogInformation("Criados {CreatedCount} contatos com sucesso para pessoa {PersonId}", createdContacts.Count, personId);
                return createdContacts;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar contatos para pessoa {PersonId}", personId);

                throw;
            }
        }

        /// <summary>
        /// Cria uma nova pessoa BCK associada a um cliente
        /// </summary>
        /// <param name="bckPersonDto">Dados da pessoa BCK a ser criada</param>
        /// <returns>Pessoa BCK criada com sucesso</returns>
        public async Task<BCKPersonDto> CreateBCKPersonAsync(CreateBCKPersonDto bckPersonDto)
        {
            try
            {
                _logger.LogInformation("Criando nova pessoa BCK para cliente {ClientId}...", bckPersonDto.ClientID);

                // TODO: Implementar criação de pessoa BCK usando o domain service
                // Por enquanto, retorna um mock para desenvolvimento
                _logger.LogWarning("Método CreateBCKPersonAsync ainda não implementado");
                
                var mockBCKPerson = new BCKPersonDto
                {
                    BCKPersonID = 0,
                    PersonID = 0,
                    ClientID = bckPersonDto.ClientID,
                    BCKPersonnelTypeId = bckPersonDto.BCKPersonnelTypeId,
                    Description = bckPersonDto.Description,
                    BCKId = 0,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    FirstName = bckPersonDto.FirstName,
                    LastName = bckPersonDto.LastName,
                    MiddleName = bckPersonDto.MiddleName,
                    DocumentNumber = bckPersonDto.DocumentNumber,
                    DocumentTypeID = bckPersonDto.DocumentTypeID,
                    Date_Expiration_BCK_Normal = bckPersonDto.Date_Expiration_BCK_Normal,
                    Date_Expiration_BCK_Adicional = bckPersonDto.Date_Expiration_BCK_Adicional,
                    Date_Expiration_BCK_Sancoes = bckPersonDto.Date_Expiration_BCK_Sancoes,
                    PersonnelTypeName = string.Empty,
                    PersonnelTypeCode = string.Empty,
                    Contacts = new List<PersonContactDto>()
                };

                // Se houver contatos, criar os novos no PersonContacts
                if (bckPersonDto.Contacts != null && bckPersonDto.Contacts.Any())
                {
                    var newContacts = await CreatePersonContactsAsync(mockBCKPerson.PersonID, bckPersonDto.Contacts);
                    mockBCKPerson.Contacts = newContacts.ToList();
                }

                return mockBCKPerson;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar pessoa BCK para cliente {ClientId}", bckPersonDto.ClientID);

                throw;
            }
        }

        /// <summary>
        /// Desativa uma pessoa BCK
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK a ser desativada</param>
        /// <returns>Task</returns>
        public async Task DeactivateBCKPersonAsync(int bckPersonId)
        {
            try
            {
                _logger.LogInformation("Desativando pessoa BCK {BCKPersonId}...", bckPersonId);

                // Usar o Domain Service para desativar
                await _bckDomainService.DeactivateBCKPersonAsync(bckPersonId);
                
                _logger.LogInformation("Pessoa BCK {BCKPersonId} desativada com sucesso", bckPersonId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desativar pessoa BCK {BCKPersonId}", bckPersonId);

                throw;
            }
        }

        /// <summary>
        /// Remove uma pessoa BCK permanentemente
        /// </summary>
        /// <param name="bckPersonId">ID da pessoa BCK a ser removida</param>
        /// <returns>Task</returns>
        public async Task DeleteBCKPersonAsync(int bckPersonId)
        {
            try
            {
                _logger.LogInformation("Removendo pessoa BCK {BCKPersonId} permanentemente...", bckPersonId);

                // Usar o Domain Service para deletar
                await _bckDomainService.DeleteBCKPersonAsync(bckPersonId);
                
                _logger.LogInformation("Pessoa BCK {BCKPersonId} removida com sucesso", bckPersonId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover pessoa BCK {BCKPersonId}", bckPersonId);
                throw;
            }
        }

        /// <summary>
        /// Busca executivos de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos do cliente</returns>
        public async Task<IEnumerable<BCKPersonDto>> GetClientExecutivesAsync(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando executivos do cliente {ClientId}...", clientId);

                // TODO: Implementar busca de executivos usando o domain service
                _logger.LogWarning("Método GetClientExecutivesAsync ainda não implementado");
                
                return new List<BCKPersonDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar executivos do cliente {ClientId}", clientId);
                throw;
            }
        }

        /// <summary>
        /// Salva um executivo para um cliente
        /// </summary>
        /// <param name="executiveDto">Dados do executivo</param>
        /// <returns>Executivo salvo</returns>
        public async Task<BCKPersonDto> SaveClientExecutiveAsync(CreateBCKPersonDto executiveDto)
        {
            try
            {
                _logger.LogInformation("Salvando executivo para cliente {ClientId}...", executiveDto.ClientID);

                // Usar o Domain Service para salvar o executivo completo (Person + BCKPerson + PersonContacts)
                var savedBCKPerson = await _bckDomainService.SaveExecutiveWithPersonAsync(executiveDto);
                
                // Mapear de volta para DTO e retornar
                var savedExecutiveDto = new BCKPersonDto
                {
                    BCKPersonID = savedBCKPerson.BCKPersonID,
                    PersonID = savedBCKPerson.PersonID,
                    ClientID = savedBCKPerson.ClientID,
                    BCKPersonnelTypeId = savedBCKPerson.BCKPersonnelTypeId,
                    Description = savedBCKPerson.Description,
                    BCKId = savedBCKPerson.BCKId,
                    IsActive = savedBCKPerson.IsActive,
                    CreatedDate = savedBCKPerson.CreatedDate,
                    ModifiedDate = savedBCKPerson.ModifiedDate,
                    Date_Expiration_BCK_Normal = savedBCKPerson.Date_Expiration_BCK_Normal,
                    Date_Expiration_BCK_Adicional = savedBCKPerson.Date_Expiration_BCK_Adicional,
                    Date_Expiration_BCK_Sancoes = savedBCKPerson.Date_Expiration_BCK_Sancoes,
                    FirstName = savedBCKPerson.Person?.FirstName ?? string.Empty,
                    LastName = savedBCKPerson.Person?.LastName ?? string.Empty,
                    MiddleName = savedBCKPerson.Person?.MiddleName,
                    DocumentNumber = savedBCKPerson.Person?.DocumentNumber ?? string.Empty,
                    DocumentTypeID = savedBCKPerson.Person?.DocumentTypeID,
                    PersonnelTypeName = savedBCKPerson.BCKPersonnelType?.Name ?? string.Empty,
                    PersonnelTypeCode = savedBCKPerson.BCKPersonnelType?.Code ?? string.Empty,
                    Contacts = new List<PersonContactDto>() // Será preenchido se necessário
                };

                _logger.LogInformation("Executivo salvo com sucesso: BCKPersonID={BCKPersonID}, PersonID={PersonID}", 
                    savedExecutiveDto.BCKPersonID, savedExecutiveDto.PersonID);

                return savedExecutiveDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar executivo para cliente {ClientId}", executiveDto.ClientID);
                throw;
            }
        }

        /// <summary>
        /// Atualiza um executivo existente de um cliente
        /// </summary>
        /// <param name="executiveDto">Dados atualizados do executivo</param>
        /// <returns>Executivo atualizado</returns>
        public async Task<BCKPersonDto> UpdateClientExecutiveAsync(BCKPersonDto executiveDto)
        {
            try
            {
                _logger.LogInformation("Atualizando executivo {BCKPersonId} do cliente {ClientId}...", 
                    executiveDto.BCKPersonID, executiveDto.ClientID);

                // Usar o Domain Service para atualizar o executivo completo (Person + BCKPerson + PersonContacts)
                var updatedBCKPerson = await _bckDomainService.UpdateExecutiveWithPersonAsync(executiveDto);
                
                // Mapear de volta para DTO e retornar
                var updatedExecutiveDto = new BCKPersonDto
                {
                    BCKPersonID = updatedBCKPerson.BCKPersonID,
                    PersonID = updatedBCKPerson.PersonID,
                    ClientID = updatedBCKPerson.ClientID,
                    BCKPersonnelTypeId = updatedBCKPerson.BCKPersonnelTypeId,
                    Description = updatedBCKPerson.Description,
                    BCKId = updatedBCKPerson.BCKId,
                    IsActive = updatedBCKPerson.IsActive,
                    CreatedDate = updatedBCKPerson.CreatedDate,
                    ModifiedDate = updatedBCKPerson.ModifiedDate,
                    Date_Expiration_BCK_Normal = updatedBCKPerson.Date_Expiration_BCK_Normal,
                    Date_Expiration_BCK_Adicional = updatedBCKPerson.Date_Expiration_BCK_Adicional,
                    Date_Expiration_BCK_Sancoes = updatedBCKPerson.Date_Expiration_BCK_Sancoes,
                    FirstName = updatedBCKPerson.Person?.FirstName ?? string.Empty,
                    LastName = updatedBCKPerson.Person?.LastName ?? string.Empty,
                    MiddleName = updatedBCKPerson.Person?.MiddleName,
                    DocumentNumber = updatedBCKPerson.Person?.DocumentNumber ?? string.Empty,
                    DocumentTypeID = updatedBCKPerson.Person?.DocumentTypeID,
                    PersonnelTypeName = updatedBCKPerson.BCKPersonnelType?.Name ?? string.Empty,
                    PersonnelTypeCode = updatedBCKPerson.BCKPersonnelType?.Code ?? string.Empty,
                    Contacts = new List<PersonContactDto>() // Será preenchido se necessário
                };
                
                _logger.LogInformation("Executivo {BCKPersonId} atualizado com sucesso para o cliente {ClientId}", 
                    executiveDto.BCKPersonID, executiveDto.ClientID);
                
                return updatedExecutiveDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar executivo {BCKPersonId} do cliente {ClientId}", 
                    executiveDto.BCKPersonID, executiveDto.ClientID);
                throw;
            }
        }
    }
}
