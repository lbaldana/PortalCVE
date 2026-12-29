using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.DTOs.DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Extensions;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace DataEntry.Client.Domain.Services
{
    public class BCKDomainService(
        IBCKRepository bckRepository,
        IBCKPersonRepository bckPersonRepository,
        IBCKTypesRepository bckTypesRepository,
        IPersonRepository personRepository,
        IPersonContactRepository personContactRepository,
        IClientRepository clientRepository,
        IBCKApprovalHistoryRepository bckApprovalHistoryRepository,
        IBCKBusinessTypesRepository bckBusinessTypesRepository,
        IBCKMigradosRepository bckMigradosRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<BCK>(bckRepository, unitOfWork), IBCKDomainService
    {
        private readonly IBCKRepository _bckRepository = bckRepository ?? throw new ArgumentNullException(nameof(bckRepository));
        private readonly IBCKPersonRepository _bckPersonRepository = bckPersonRepository ?? throw new ArgumentNullException(nameof(bckPersonRepository));
        private readonly IBCKTypesRepository _bckTypesRepository = bckTypesRepository ?? throw new ArgumentNullException(nameof(bckTypesRepository));
        private readonly IPersonRepository _personRepository = personRepository ?? throw new ArgumentNullException(nameof(personRepository));
        private readonly IPersonContactRepository _personContactRepository = personContactRepository ?? throw new ArgumentNullException(nameof(personContactRepository));
        private readonly IClientRepository _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));
        private readonly IBCKApprovalHistoryRepository _bckApprovalHistoryRepository = bckApprovalHistoryRepository ?? throw new ArgumentException(nameof(bckApprovalHistoryRepository));
        private readonly IBCKBusinessTypesRepository _bckBusinessTypesRepository = bckBusinessTypesRepository ?? throw new ArgumentNullException(nameof(bckBusinessTypesRepository));
        private readonly IBCKMigradosRepository _bckMigradosRepository = bckMigradosRepository ?? throw new ArgumentNullException(nameof(bckMigradosRepository));

        public async Task<BCKPerson> AddBCKPersonAsync(BCKPerson bckPerson)
        {
            // Validar se a pessoa já existe para este cliente
            var existingPerson = await _bckPersonRepository.GetByClientAndPersonAsync(bckPerson.ClientID, bckPerson.PersonID);
            if (existingPerson != null)
            {
                throw new InvalidOperationException($"Pessoa já existe no BCK para este cliente");
            }

            // Adicionar a pessoa BCK
            await _bckPersonRepository.AddAsync(bckPerson);
            await _unitOfWork.SaveChangesAsync();

            return bckPerson;
        }

        public async Task<IEnumerable<BCKPerson>> GetBCKPeopleByClientAsync(int clientId)
        {
            // Buscar pessoas BCK do cliente
            return await _bckPersonRepository.GetByClientAsync(clientId);
        }

        public async Task<BCKPerson?> GetBCKPersonByIdAsync(int bckPersonId)
        {
            // Buscar pessoa BCK por ID
            return await _bckPersonRepository.GetByIdAsync(bckPersonId);
        }

        public async Task<BCKPerson> UpdateBCKPersonAsync(BCKPerson bckPerson)
        {
            // Atualizar a pessoa BCK
            await _bckPersonRepository.UpdateAsync(bckPerson);
            await _unitOfWork.SaveChangesAsync();

            return bckPerson;
        }

      public async Task<int> DeactivateBCKPersonAsync(int bckPersonId)
        {
            // Buscar a pessoa BCK
            var bckPerson = await _bckPersonRepository.GetByIdAsync(bckPersonId);
            if (bckPerson == null)
            {
                throw new ArgumentException($"Pessoa BCK com ID {bckPersonId} não encontrada");
            }

            // Marcar como inativo ao invés de deletar
            bckPerson.IsActive = false;
            bckPerson.ModifiedDate = DateTime.UtcNow;
            
            await _bckPersonRepository.UpdateAsync(bckPerson);
            await _unitOfWork.SaveChangesAsync();

            return bckPersonId;
        }

        public async Task<int> DeleteBCKPersonAsync(int bckPersonId)
        {
            // Buscar a pessoa BCK
            var bckPerson = await _bckPersonRepository.GetByIdAsync(bckPersonId);
            if (bckPerson == null)
            {
                throw new ArgumentException($"Pessoa BCK com ID {bckPersonId} não encontrada");
            }

            // Deletar a pessoa BCK permanentemente
            await _bckPersonRepository.DeleteAsync(bckPersonId);
            await _unitOfWork.SaveChangesAsync();

            return bckPersonId;
        }

        public async Task<BCKPerson> SaveExecutiveWithPersonAsync(CreateBCKPersonDto executiveDto)
        {
            Person? personEntity;
            
            // 1. Verificar se já temos um PersonID (pessoa existente) ou se precisamos criar
            if (executiveDto.PersonID > 0)
            {
                // Pessoa já existe, buscar ela
                personEntity = await _personRepository.GetByIdAsync(executiveDto.PersonID.Value);
                if (personEntity == null)
                {
                    throw new ArgumentException($"Pessoa com ID {executiveDto.PersonID} não encontrada");
                }
                
                // Verificar se a pessoa está ativa
                if (!personEntity.IsActive)
                {
                    throw new InvalidOperationException($"Pessoa com ID {executiveDto.PersonID} está inativa");
                }
            }
            else
            {
                personEntity = await _personRepository.GetByDocumentNumberAsync(executiveDto.DocumentNumber);
                if (personEntity == null)
                {
                    // Criar nova pessoa
                    personEntity = new Person
                    {
                        FirstName = executiveDto.FirstName,
                        LastName = executiveDto.LastName,
                        MiddleName = executiveDto.MiddleName,
                        DocumentNumber = executiveDto.DocumentNumber,
                        DocumentTypeID = executiveDto.DocumentTypeID,
                        IsActive = true,
                        CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                        ModifiedDate = DateTimeExtensions.GetBrazilianTime(),
                        
                    };

                    await _personRepository.AddAsync(personEntity);
                    await _unitOfWork.SaveChangesAsync();
                }

                if (personEntity.FirstName != executiveDto.FirstName || personEntity.LastName != executiveDto.LastName || personEntity.MiddleName != executiveDto.MiddleName)
                {
                    personEntity.FirstName = executiveDto.FirstName;
                    personEntity.LastName = executiveDto.LastName;
                    personEntity.MiddleName = executiveDto.MiddleName;
                    personEntity.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                    await _personRepository.UpdateAsync(personEntity);
                }
            }

            // 2. Criar o BCKPerson referenciando a Person
            var bckPersonEntity = new BCKPerson
            {
                PersonID = personEntity.PersonID,
                ClientID = executiveDto.ClientID,
                BCKPersonnelTypeId = executiveDto.BCKPersonnelTypeId,
                Description = executiveDto.Description,
                BCKId = executiveDto.BCKId,
                IsActive = true,
                CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                ModifiedDate = DateTimeExtensions.GetBrazilianTime(),
                Date_Expiration_BCK_Normal = executiveDto.Date_Expiration_BCK_Normal,
                Date_Expiration_BCK_Adicional = executiveDto.Date_Expiration_BCK_Adicional,
                Date_Expiration_BCK_Sancoes = executiveDto.Date_Expiration_BCK_Sancoes
            };

            await _bckPersonRepository.AddAsync(bckPersonEntity);
            await _unitOfWork.SaveChangesAsync();

            // 3. Se houver contatos, criar PersonContacts
            if (executiveDto.Contacts != null && executiveDto.Contacts.Any())
            {
                foreach (var contactDto in executiveDto.Contacts)
                {
                    var contactEntity = new PersonContacts
                    {
                        PersonID = personEntity.PersonID,
                        ContactsTypeID = contactDto.ContactsTypeID,
                        ContactValue = contactDto.ContactValue,
                        Description = contactDto.Description,
                        IsActive = true,
                        CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                        ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                    };

                    await _personContactRepository.AddAsync(contactEntity);
                }
                await _unitOfWork.SaveChangesAsync();
            }

            return bckPersonEntity;
        }

        public async Task<BCKPerson> UpdateExecutiveWithPersonAsync(BCKPersonDto executiveDto)
        {
            // 1. Primeiro, buscar o BCKPerson existente
            var existingBCKPerson = await _bckPersonRepository.GetByIdAsync(executiveDto.BCKPersonID);
            if (existingBCKPerson == null)
            {
                throw new ArgumentException($"Executivo com ID {executiveDto.BCKPersonID} não encontrado");
            }

            // 2. Atualizar a Person existente
            var personEntity = await _personRepository.GetByIdAsync(existingBCKPerson.PersonID);
            if (personEntity != null)
            {
                personEntity.FirstName = executiveDto.FirstName;
                personEntity.LastName = executiveDto.LastName;
                personEntity.MiddleName = executiveDto.MiddleName;
                personEntity.DocumentNumber = executiveDto.DocumentNumber;
                personEntity.DocumentTypeID = executiveDto.DocumentTypeID;
                personEntity.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

                await _personRepository.UpdateAsync(personEntity);
            }

            // 3. Atualizar o BCKPerson
            existingBCKPerson.BCKPersonnelTypeId = executiveDto.BCKPersonnelTypeId;
            existingBCKPerson.Description = executiveDto.Description;
            existingBCKPerson.BCKId = executiveDto.BCKId;
            existingBCKPerson.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
            existingBCKPerson.Date_Expiration_BCK_Normal = executiveDto.Date_Expiration_BCK_Normal;
            existingBCKPerson.Date_Expiration_BCK_Adicional = executiveDto.Date_Expiration_BCK_Adicional;
            existingBCKPerson.Date_Expiration_BCK_Sancoes = executiveDto.Date_Expiration_BCK_Sancoes;

            await _bckPersonRepository.UpdateAsync(existingBCKPerson);

            // 4. Atualizar contatos se fornecidos
            if (executiveDto.Contacts != null && executiveDto.Contacts.Any())
            {
                // Buscar contatos atuais da pessoa no banco
                var existingContacts = await _personContactRepository
                    .GetByPersonIdAsync(existingBCKPerson.PersonID);

                foreach (var contactDto in executiveDto.Contacts)
                {
                    // Tentar encontrar contato existente do mesmo tipo
                    var existingContact = existingContacts
                        .FirstOrDefault(c => c.ContactsTypeID == contactDto.ContactsTypeID);

                    if (existingContact != null)
                    {
                        // Atualiza contato existente
                        existingContact.ContactValue = contactDto.ContactValue;
                        existingContact.Description = contactDto.Description;
                        existingContact.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

                        await _personContactRepository.UpdateAsync(existingContact);
                    }
                    else
                    {
                        // Cria novo contato
                        var newContact = new PersonContacts
                        {
                            PersonID = existingBCKPerson.PersonID,
                            ContactsTypeID = contactDto.ContactsTypeID,
                            ContactValue = contactDto.ContactValue,
                            Description = contactDto.Description,
                            IsActive = true,
                            CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                            ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                        };

                        await _personContactRepository.AddAsync(newContact);
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return existingBCKPerson;
        }

        /// <summary>
        /// Salva ou atualiza dados de BCK (Business e BCKType)
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="business">Descrição do negócio</param>
        /// <param name="bckTypeId">ID do tipo de BCK</param>
        /// <returns>Entidade BCK salva</returns>
        public async Task<BCK> SaveBCKDataAsync(int clientId, string business, DateTime? LastUpdate, int? bckTypeId, string? BCKID_SN, DateTime? BCKCreation_SN, DateTime? BCKFinalization_SN)
        {
            // Verificar se já existe um BCK para este cliente
            var existingBCK = await _bckRepository.GetByClientAsync(clientId);
            
            if (existingBCK != null)
            {
                // Atualizar BCK existente
                existingBCK.Business = business;
                existingBCK.BCKTypeId = bckTypeId;
                existingBCK.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                existingBCK.LastUpdate = LastUpdate;
                existingBCK.BCKID_SN = BCKID_SN;
                existingBCK.BCKCreation_SN = BCKCreation_SN;
                existingBCK.BCKFinalization_SN = BCKFinalization_SN;

                await _bckRepository.UpdateAsync(existingBCK);
            }
            else
            {
                // Criar novo BCK
                var newBCK = new BCK
                {
                    Business = business,
                    BCKTypeId = bckTypeId,
                    LastUpdate = LastUpdate,
                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime(),
                    BCKID_SN = BCKID_SN,
                    BCKCreation_SN = BCKCreation_SN,
                    BCKFinalization_SN = BCKFinalization_SN,
                    ClientId = clientId
                };
                
                await _bckRepository.AddAsync(newBCK);
                existingBCK = newBCK;
            }
            
            await _unitOfWork.SaveChangesAsync();
            return existingBCK;
        }

        public async Task<IEnumerable<BCKMigrados>> GetBCKMigradosAsync(int clientId, string documentNumber)
        {
            var bckMigrados = await _bckMigradosRepository.GetByDocumentNumberAsync(documentNumber);

            return bckMigrados;
        }


        public async Task<BackgroundCheckStepDataDto?> GetBackgroundCheckDataAsync(int clientId)
        {
            try
            {
                // Buscar cliente com relacionamentos para obter dados de BCK e categorização
                var client = await _clientRepository.GetByIdWithRelationsAsync(clientId);

                if (client == null)
                {
                    return null;
                }

                var bckMigrados = await _bckMigradosRepository.GetByDocumentNumberAsync(client.DocumentNumber);

                if(bckMigrados != null && bckMigrados.Any())
                {
                    client.BCKs ??= new List<BCK>();

                    foreach (var migrado in bckMigrados)
                    {
                        var novoBCKMigrado = new BCK
                        {
                            ClientId = client.ClientID,
                            Business = "BCK Migrado",
                            BCKFinalization_SN = migrado.BCKFinalization_SN,
                            LastUpdate = migrado.LastUpdate,
                            BCKCreation_SN = migrado.BCKFinalization_SN.Value,
                            BCKTypeId = 1,
                            BCKID_SN = "BCK Migrado",
                            CreatedDate = migrado.BCKFinalization_SN.Value,
                            ModifiedDate = migrado.BCKFinalization_SN.Value,
                            BCKId = migrado.Id
                        };

                        client.BCKs.Add(novoBCKMigrado);
                    }
                }

                // Lista de BCKs (pode ser vazia)
                var bcks = (client.BCKs ?? Enumerable.Empty<BCK>())
                    .OrderByDescending(b => b.CreatedDate)
                    .Select(b => new BCKDto
                    {
                        Id = b.BCKId,
                        BCKTypeId = b.BCKTypeId,
                        ClientId = b.ClientId,
                        Business = b.Business ?? string.Empty,
                        LastUpdate = b.LastUpdate,
                        CreatedDate = b.CreatedDate,
                        ModifiedDate = b.ModifiedDate,
                        BCKID_SN = b.BCKID_SN,
                        BCKCreation_SN = b.BCKCreation_SN,
                        BCKFinalization_SN = b.BCKFinalization_SN
                    })
                    .ToList();

                // BCK Current ou Atual -
                // ✅ LastUpdate >= hoje
                // ✅ Se existir mais de um válido, pegao o mais recente
                // ❌ Se nenhum for válido, não existe CurrentBCK
                var currentBCK = bcks
                    .Where(b =>
                                b.BCKFinalization_SN.HasValue &&
                                b.LastUpdate.HasValue &&
                                b.LastUpdate.Value >= DateTime.Today
                            )
                            .OrderByDescending(b => b.BCKFinalization_SN)
                            .FirstOrDefault();

                // Retornar dados completos: BCK + categorização
                return new BackgroundCheckStepDataDto
                {
                    // Dados de BCK
                    ClientID = clientId,
                    BCKs = bcks,
                    CurrentBCKID = currentBCK?.Id ?? 0,
                    CurrentBCK = currentBCK,

                    BCK = currentBCK ?? new BCKDto(),

                    Business = currentBCK?.Business ?? string.Empty,
                    BCKTypeId = currentBCK?.BCKTypeId ?? 0,

                    // Dados de categorização
                    CategoryID = client.CategoryID,
                    ClientProgramID = client.ClientProgramID,
                    PrivateClientCategoryID = client.PrivateClientCategoryID,
                    OrganizationTypeID = client.OrganizationTypeID,

                    // Dados comerciais
                    SellTo = client.SellTo,
                    AccessType = client.AccessType,
                    AccountType = client.AccountType,
                    GupClientGroup = client.GupClientGroup,
                    Sector = client.Sector,
                    SubSector = client.SubSector,
                    SicName = client.SicName,
                    EntityDesignation = client.EntityDesignation,
                    Description = client.Description,

                    // Dados de taxonomia
                    ClassificationDescription = client.ClassificationDescription,
                    HasHadOtherNamesInLastThreeYears = client.HasHadOtherNamesInLastThreeYears ?? false,
                    OtherNamesLastYears = client.OtherNamesLastYears,
                    IsPubliclyListedOrTraded = client.IsPubliclyListedOrTraded,
                    PubliclyListedOrTraded = client.PubliclyListedOrTraded,
                    LocalLanguageName = client.LocalLanguageName,
                    OwnerShipPercentage = client.OwnershipPercentage,
                    ExtendedOwnership = client.ExtendedOwnership,
                    AbbreviatedNames = client.AbbreviatedNames,
                    IsGlobalController = client.IsGlobalController,
                    ControllerDescription = client.ControllerDescription,
                    ParentEntityID = client.ParentEntityID,
                    ParentEntityName = client.ParentEntityID.HasValue ?
                        (await _clientRepository.GetByOrgIDAsync(client.ParentEntityID.Value))?.OrgName : null,
                    EntityRole = client.EntityRole,
                    NumberOfEmployees = client.NumberOfEmployees,

                    // Dados de auditoria
                    IsActive = client.IsActive,
                    CreatedDate = client.CreatedDate,
                    ModifiedDate = client.ModifiedDate
                };
            }
            catch (Exception ex)
            {
                // Log do erro (pode ser implementado com ILogger)
                Console.WriteLine($"Erro ao buscar dados de Background Check para cliente {clientId}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Obtém dados de executivos para um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos do cliente</returns>
        public async Task<List<ExecutivesStepDataDto>?> GetClientExecutivesDataAsync(int clientId)
        {
            try
            {
                // Usar o novo método do repositório que já retorna os dados com tipos de contato
                var executivesData = await _bckPersonRepository.GetByClientWithContactTypesAsync(clientId);
                
                if (!executivesData.Any())
                {
                    return null;
                }
                
                return executivesData.ToList();
            }
            catch (Exception ex)
            {
                // Log do erro (pode ser implementado com ILogger)
                Console.WriteLine($"Erro ao buscar dados de executivos para o cliente {clientId}: {ex.Message}");
                return null;
            }
        }

        public async Task<IEnumerable<BCKPerson>> GetByClientWithRelationsAsync(int clientId)
        {
            return await _bckPersonRepository.GetByClientWithRelationsAsync(clientId);
        }


        public async Task<IEnumerable<BCKMigrados>> GetBCKMigradosByDocumentNumberAsync(string documentNumber)
        {
            // Buscar BCK Migrados por Document Number
            return await _bckMigradosRepository.GetByDocumentNumberAsync(documentNumber);
        }

        public async Task<BCKDto> GetCurrentBCKAsync(int clientId)
        {
            var currentBCK = await _bckRepository.GetCurrentBCKAsync(clientId);

            if (currentBCK == null)
                return null;

            return new BCKDto
            {
                Id = currentBCK.BCKId,
                ClientId = currentBCK.ClientId,
                Business = currentBCK.Business,
                BCKTypeId = currentBCK.BCKTypeId,
                BCKID_SN = currentBCK.BCKID_SN,
                BCKCreation_SN = currentBCK.BCKCreation_SN,
                BCKFinalization_SN = currentBCK.BCKFinalization_SN,
                LastUpdate = currentBCK.LastUpdate,
            };

        }



        public async Task FinalizeBCKAsync(FinalizeBckRequestDto dto, int userID)
        {
            var culture = new CultureInfo("pt-BR");

            // -----------------------------
            // 1. Recuperar ou criar BCK
            // -----------------------------
            BCK bck;

            if (dto.isMigrated)
            {
                bck = CreateMinimumBCK(dto);
                await _bckRepository.AddAsync(bck);
            }
            else
            {
                if (dto.BckId > 0)
                {
                    bck = await _bckRepository.GetByIdAsync(dto.BckId)
                          ?? throw new InvalidOperationException("BCK não encontrado.");

                    bck.BCKID_SN = dto.BCKID_SN;
                    bck.BCKCreation_SN = DateTime.ParseExact(dto.BCKCreation_SN, "dd/MM/yyyy", culture);
                }
                else
                {
                    bck = CreateMinimumBCK(dto);
                    await _bckRepository.AddAsync(bck);
                }
            }

            await _unitOfWork.SaveChangesAsync(); // após criar BCK

            // -----------------------------
            // 2. Carregar dados em paralelo
            // -----------------------------
            var bckPersons = await _bckPersonRepository.GetByClientAsync(bck.ClientId);
            var alreadyApproved = await _bckApprovalHistoryRepository.ExistsAsync(bck.BCKId);

            // -----------------------------
            // 3. Criar Person/BCKPerson (se necessário)
            // -----------------------------
            if (!bckPersons.Any())
            {
                var client = await _clientRepository.GetByIdAsync(bck.ClientId);

                (string firstName, string lastName, string description) = client.DocumentTypeID 
                switch
                {
                    1 => (
                        client.OrgName.Contains(' ')
                            ? client.OrgName[..client.OrgName.IndexOf(' ')]
                            : client.OrgName,
                        client.OrgName.Contains(' ')
                            ? client.OrgName[(client.OrgName.IndexOf(' ') + 1)..]
                            : "",
                        "CPF Principal"
                    ),
                    2 => (client.EntityName, "", "CNPJ Principal"),
                    _ => (client.EntityName, "", "NIF")
                };

                var newPerson = new Person
                {
                    DocumentNumber = client.DocumentNumber,
                    DocumentTypeID = client.DocumentTypeID,
                    FirstName = firstName,
                    MiddleName = "",
                    LastName = lastName,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow
                };

                await _personRepository.AddAsync(newPerson);

                // NÃO salva ainda — EF consegue gerenciar FK em memória

                var newBCKPerson = new BCKPerson
                {
                    Person = newPerson, // evita depender de ID já persistido
                    BCKId = bck.BCKId,
                    ClientID = bck.ClientId,
                    BCKPersonnelTypeId = BCKPersonnelTypeEnum.Other.GetHashCode(),
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    IsActive = true,
                    Description = description
                };

                await _bckPersonRepository.AddAsync(newBCKPerson);

            }

            // -----------------------------
            // 4. Criar histórico (se necessário)
            // -----------------------------
            if (!alreadyApproved)
            {
                var approval = new BCKApprovalHistory
                {
                    BCKId = bck.BCKId,
                    ClientId = bck.ClientId,
                    UserId = userID,
                    CreatedDate = DateTime.UtcNow,
                    ApprovalStatusId = BCKApprovalStatusEnum.Approved.GetHashCode(),
                    ReasonReject = "Aprovado pela finalização do BCK"
                };

                await _bckApprovalHistoryRepository.AddAsync(approval);
            }

            // -----------------------------
            // 5. Finalizar BCK
            // -----------------------------
            var finalizationDate = DateTime.ParseExact(dto.BCKFinalization_SN, "dd/MM/yyyy", culture);
            var lastUpdateDate = DateTime.ParseExact(dto.LastUpdate, "dd/MM/yyyy", culture);

            if (!bck.IsFinalized)
            {
                bck.Finalize(finalizationDate, lastUpdateDate);
            }

            // -----------------------------
            // 6. Persistir tudo de uma vez
            // -----------------------------
            await _unitOfWork.SaveChangesAsync();
        }

        private BCK CreateMinimumBCK(FinalizeBckRequestDto dto)
        {

            var creationDate = DateTime.ParseExact(dto.BCKCreation_SN, "dd/MM/yyyy", new CultureInfo("pt-BR"));

            return new BCK
            {
                ClientId = dto.ClientId,
                Business = dto.Business,
                BCKTypeId = dto.BCKTypeId,
                BCKID_SN = dto.BCKID_SN,
                BCKCreation_SN = creationDate,
                CreatedDate = DateTime.Now.Date,
                ModifiedDate = DateTime.Now.Date
            };
        }

    }
}

