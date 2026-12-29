using AutoMapper;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.DTOs.DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Client.Domain.Services;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Identity.Domain.Services;
using DataEntry.Shared.Common.Extensions;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

namespace DataEntry.Client.Application.Services
{
    public class ClientService : GenericApplicationService<ClientInfo, ClientInfoDto, IClientDomainService>, IClientService
    {
        private readonly IBCKDomainService _bckDomainService;
        private readonly IContactDomainService _contactDomainService;
        private readonly IOptionsDomainService _optionsDomainService;
        private readonly IResponsiblePersonnelDomainService _responsiblePersonnelDomainService;
        private readonly IClientManagementDomainService _clientManagementDomainService;
        private readonly IBCKApprovalHistoryDomainService _bckApprovalHistoryDomainService;
        private readonly IMapper _mapper;
        private readonly ILogger<ClientService> _logger;
        private readonly IConfiguration _configuration;

        public ClientService(
            IClientDomainService clientDomainService,
            IBCKDomainService bckDomainService,
            IContactDomainService contactDomainService,
            IOptionsDomainService optionsDomainService,
            IResponsiblePersonnelDomainService responsiblePersonnelDomainService,
            IClientManagementDomainService clientManagementDomainService,
            IBCKApprovalHistoryDomainService bckApprovalHistoryDomainService,
            IConfiguration configuration,
            IMapper mapper,
            ILogger<ClientService> logger) : base(clientDomainService, mapper)
        {
            _bckDomainService = bckDomainService ?? throw new ArgumentNullException(nameof(bckDomainService));
            _contactDomainService = contactDomainService ?? throw new ArgumentNullException(nameof(contactDomainService));
            _optionsDomainService = optionsDomainService ?? throw new ArgumentNullException(nameof(optionsDomainService));
            _responsiblePersonnelDomainService = responsiblePersonnelDomainService ?? throw new ArgumentNullException(nameof(responsiblePersonnelDomainService));
            _clientManagementDomainService = clientManagementDomainService ?? throw new ArgumentNullException(nameof(clientManagementDomainService));
            _bckApprovalHistoryDomainService = bckApprovalHistoryDomainService ?? throw new ArgumentNullException(nameof(bckApprovalHistoryDomainService));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration;
        }

        public async Task<IEnumerable<ClientInfoDto>> GetClientsByResponsibleUserAsync(int userId)
        {
            try
            {
                // Chama o Domain Service para buscar clientes responsáveis pelo usuário
                var responsibleClients = await _domainService.GetClientsByResponsibleUserAsync(userId);

                // Filtra apenas clientes que não são originais (IsOriginal = false)
                var nonOriginalClients = responsibleClients.Where(c => !c.IsOriginal);

                // Mapeia para DTOs usando AutoMapper
                return _mapper.Map<IEnumerable<ClientInfoDto>>(nonOriginalClients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar clientes do usuário {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Busca clientes com dados completos incluindo tipos de contato
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsByResponsibleUserWithContactTypesAsync(int userId)
        {
            try
            {
                // Chama o Domain Service para buscar clientes com tipos de contato
                var clientsWithContactTypes = await _domainService.GetClientsByResponsibleUserWithContactTypesAsync(userId);

                // Filtra apenas clientes que não são originais (IsOriginal = false)
                var nonOriginalClients = clientsWithContactTypes.Where(c => !c.IsOriginal);

                // Mapeia para DTOs usando AutoMapper
                return _mapper.Map<IEnumerable<ClientInfoDto>>(nonOriginalClients);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar clientes com tipos de contato do usuário {UserId}", userId);
                throw;
            }
        }

        public async Task<IEnumerable<ClientInfoDto>> SearchClientsAsync(
              string? orgRegNumber = null,
              string? taxID = null,
              string? companyName = null,
              int? statusID = null,
              string? address = null)
        {
            // Application chama Domain Service (não Repository!)
            var (clients, _) = await _domainService.SearchClientsAsync(orgRegNumber, taxID, companyName, statusID, address);

            // Application faz mapeamento Entity → DTO
            var clientDtos = _mapper.Map<IEnumerable<ClientInfoDto>>(clients).ToList();

            return clientDtos;
        }

        public async Task<IEnumerable<ClientInfoDto>> SearchAllClientsNoRulesAsync(
             string? orgRegNumber = null,
             string? taxID = null,
             string? companyName = null,
             string? entityName = null,
             int? statusID = null,
             string? address = null,
             int? userID = null)
        {
            // Application chama Domain Service (não Repository!)
            var (clients, _) = await _domainService.SearchAllClientsNoRulesAsync(orgRegNumber, taxID, companyName, entityName, statusID, address, userID);

            // Application faz mapeamento Entity → DTO
            var clientDtos = _mapper.Map<IEnumerable<ClientInfoDto>>(clients).ToList();

            return clientDtos;
        }

        public async Task<(int ClientId, string Message)> InsertClientAsync()
        {
            var testClient = new ClientInfo
            {
                OrgName = "Empresa Teste Auditoria",
                EntityName = "Empresa Teste Auditoria",
                TaxID = "12345678901234",
                DocumentNumber = "12345678901234",
                DocumentTypeID = 1,
                OrgRegNumber = "123456789",
                MemberFirmClientId = 999,
                PrimaryIndustry = "Tecnologia",
                Address = "Rua Teste, 123",
                City = "São Paulo",
                State = "SP",
                PostalCode = "01234-567",
                IsActive = true,
                DGMFId = "TESTE001",
                LocalID = "LOCAL001",
                GlobalID = "GLOBAL001",
                AbbreviatedNames = "Empresa Teste",
                EntityRole = "Cliente",
                NumberOfEmployees = 100,
                IsGlobalController = false,
                ControllerDescription = "Empresa de teste",
                SwiftClientId = "SWIFT001",
                ParentEntityID = null,
                ExtendedOwnership = "100%",
                Sector = "Tecnologia",
                SubSector = "Software",
                SicName = "Serviços de TI",
                GupClientGroup = "Grupo A",
                ClassificationDescription = "Cliente Premium",
                AccessType = "Full",
                AccountType = "Corporativo",
                Description = "Cliente de teste para auditoria",
                SellTo = "Sim",
                HasHadOtherNamesInLastThreeYears = false,
                OtherNamesLastYears = null,
                IsPubliclyListedOrTraded = false,
                PubliclyListedOrTraded = null,
                EntityDesignation = "LTDA",
                LocalLanguageName = "Empresa Teste Auditoria",
                OwnershipPercentage = 100.00m,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _domainService.InsertClientAsync(testClient);

            // O ClientID só é gerado após SaveChanges, então retornamos o ID atual
            return (testClient.ClientID, "Cliente inserido com sucesso! Verifique a tabela Audit.AuditEntry para ver o log de auditoria!");
        }

        public async Task<(int ClientId, string Message)> UpdateClientAsync(int id)
        {
            var client = await _domainService.GetClientByIdAsync(id);
            if (client == null)
                throw new InvalidOperationException("Cliente não encontrado");

            // Modifica alguns campos para testar auditoria
            client.OrgName = "Empresa Teste Auditoria - ATUALIZADA";
            client.EntityName = "Empresa Teste Auditoria - ATUALIZADA";
            client.ModifiedDate = DateTime.UtcNow;
            client.Description = "Cliente de teste para auditoria - ATUALIZADO";

            await _domainService.UpdateClientAsync(client);

            return (client.ClientID, "Cliente atualizado com sucesso! Verifique a tabela Audit.AuditEntry para ver o log de auditoria!");
        }

        // Métodos para opções de dropdown (usando OptionsDomainService)
        public async Task<IEnumerable<LocalizationOptionDto>> GetLocalizationOptionsAsync()
        {
            var localizations = await _optionsDomainService.GetActiveLocalizationsAsync();
            return _mapper.Map<IEnumerable<LocalizationOptionDto>>(localizations);
        }

        public async Task<IEnumerable<OrganizationTypeOptionDto>> GetOrganizationTypeOptionsAsync()
        {
            var organizationTypes = await _optionsDomainService.GetActiveOrganizationTypesAsync();
            return _mapper.Map<IEnumerable<OrganizationTypeOptionDto>>(organizationTypes);
        }

        public async Task<IEnumerable<CategoryOptionDto>> GetCategoryOptionsAsync()
        {
            var categories = await _optionsDomainService.GetActiveCategoriesAsync();
            return _mapper.Map<IEnumerable<CategoryOptionDto>>(categories);
        }

        public async Task<IEnumerable<ClientProgramOptionDto>> GetClientProgramOptionsAsync()
        {
            var clientPrograms = await _optionsDomainService.GetActiveClientProgramsAsync();
            return _mapper.Map<IEnumerable<ClientProgramOptionDto>>(clientPrograms);
        }

        public async Task<IEnumerable<PrivateClientCategoryOptionDto>> GetPrivateClientCategoryOptionsAsync()
        {
            var privateClientCategories = await _optionsDomainService.GetActivePrivateClientCategoriesAsync();
            return _mapper.Map<IEnumerable<PrivateClientCategoryOptionDto>>(privateClientCategories);
        }

        public async Task<IEnumerable<BckPersonTypeOptionDto>> GetBckPersonTypeOptionsAsync()
        {
            var bckPersonTypes = await _optionsDomainService.GetActiveBCKPersonnelTypesAsync();
            return _mapper.Map<IEnumerable<BckPersonTypeOptionDto>>(bckPersonTypes);
        }

        public async Task<IEnumerable<BCKTypeOptionDto>> GetBCKTypeOptionsAsync()
        {
            var bckTypes = await _optionsDomainService.GetActiveBCKTypesAsync();
            return _mapper.Map<IEnumerable<BCKTypeOptionDto>>(bckTypes);
        }

        public async Task<IEnumerable<BCKBusinessTypeOptionDto>> GetBCKBusinessTypeOptionsAsync()
        {
            var bckBusinessTypes = await _optionsDomainService.GetBCKBusinessTypesAsync();
            return _mapper.Map<IEnumerable<BCKBusinessTypeOptionDto>>(bckBusinessTypes);
        }

        public async Task<IEnumerable<ResponsibilityTypeDto>> GetResponsibilityTypeOptionsAsync()
        {
            var responsibilityTypes = await _responsiblePersonnelDomainService.GetActiveResponsibilityTypesAsync();
            return _mapper.Map<IEnumerable<ResponsibilityTypeDto>>(responsibilityTypes);
        }

        /// <summary>
        /// Busca clientes com informações de mudança baseado na função do usuário
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserFunctionAsync(int userId, string userFunction)
        {
            try
            {
                _logger.LogInformation("Buscando clientes para usuário {UserId} com função '{UserFunction}'", userId, userFunction);

                // Chama o Domain Service que agora centraliza toda a lógica
                var clients = await _domainService.GetClientsWithChangesByUserFunctionAsync(userId, userFunction);

                // Aplica filtros comuns (não originais e não DRAFT)
                var modifiedClients = clients.Where(c =>
                    !c.IsOriginal
                );

                return modifiedClients;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar clientes para usuário {UserId} com função '{UserFunction}'", userId, userFunction);
                throw;
            }
        }

        /// <summary>
        /// Busca clientes com informações de mudança baseado na função do usuário
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserProfileAsync(int userId, string userProfile)
        {
            try
            {
                _logger.LogInformation("Buscando clientes para usuário {UserId} com o perfil '{userProfile}'", userId, userProfile);

                // Chama o Domain Service que agora centraliza toda a lógica
                var clients = await _domainService.GetClientsWithChangesByUserProfileAsync(userId, userProfile);

                //// Aplica filtros comuns (não originais e não DRAFT)
                //var modifiedClients = clients.Where(c =>
                //    !c.IsOriginal
                //);

                return clients;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar clientes para usuário {UserId} com o perfil '{userProfile}'", userId, userProfile);
                throw;
            }
        }

        public async Task<ClientChangesDto?> GetClientChangesAsync(int clientId)
        {
            try
            {
                Console.WriteLine($"[DEBUG] ClientService.GetClientChangesAsync called with clientId: {clientId}");
                _logger.LogInformation("Iniciando busca de mudanças para o cliente {ClientId}", clientId);

                // Buscar o cliente atual usando o Domain Service
                var currentClient = await _domainService.GetClientByIdAsync(clientId);
                if (currentClient == null)
                {
                    Console.WriteLine($"[DEBUG] Client {clientId} not found in repository");
                    _logger.LogWarning("Cliente {ClientId} não encontrado", clientId);
                    return null;
                }

                Console.WriteLine($"[DEBUG] Current client found: {currentClient.OrgName}, IsOriginal: {currentClient.IsOriginal}");

                // TODO: Implementar método no Domain Service ou usar repository diretamente
                // var changeInfo = await _domainService.GetClientChangeInfoAsync(clientId);

                // Se o cliente é original, não há mudanças para mostrar
                if (currentClient.IsOriginal)
                {
                    return new ClientChangesDto
                    {
                        ClientId = clientId,
                        CompanyName = currentClient.OrgName,
                        IsEdited = false,
                        Changes = new List<ClientChangeDto>(),
                        LastModified = currentClient.ModifiedDate,
                        ChangeInfo = null // TODO: Implementar
                    };
                }

                // Buscar a versão original (IsOriginal = true)
                if (!currentClient.OrgID.HasValue)
                {
                    _logger.LogWarning("OrgID do cliente {ClientId} é null", clientId);
                    return null;
                }

                // TODO: Implementar método no Domain Service ou usar repository diretamente
                // var originalClient = await _domainService.GetOriginalClientAsync(currentClient.OrgID.Value);
                var originalClient = currentClient; // Placeholder temporário

                if (originalClient == null)
                {
                    _logger.LogWarning("Versão original do cliente {ClientId} não encontrada", clientId);
                    return null;
                }

                // Comparar as versões e gerar lista de mudanças
                var changes = CompareClients(originalClient, currentClient);

                return new ClientChangesDto
                {
                    ClientId = clientId,
                    CompanyName = currentClient.OrgName,
                    IsEdited = true,
                    Changes = changes,
                    LastModified = currentClient.ModifiedDate,
                    ChangeInfo = null // TODO: Implementar
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar mudanças do cliente {ClientId}", clientId);
                throw;
            }
        }

        /// <summary>
        /// Compara dois clientes e retorna as diferenças
        /// </summary>
        private List<ClientChangeDto> CompareClients(ClientInfo original, ClientInfo current)
        {
            var changes = new List<ClientChangeDto>();

            // Dados básicos
            CompareField(changes, "OrgName", "Nome da Organização", original.OrgName, current.OrgName, "Dados Básicos");
            CompareField(changes, "EntityName", "Nome da Entidade", original.EntityName, current.EntityName, "Dados Básicos");
            CompareField(changes, "TaxID", "CNPJ/CPF", original.TaxID, current.TaxID, "Dados Básicos");
            CompareField(changes, "DocumentNumber", "Número do Documento", original.DocumentNumber, current.DocumentNumber, "Dados Básicos");
            CompareField(changes, "OrgRegNumber", "Número de Registro", original.OrgRegNumber, current.OrgRegNumber, "Dados Básicos");
            CompareField(changes, "PrimaryIndustry", "Indústria Principal", original.PrimaryIndustry, current.PrimaryIndustry, "Dados Básicos");
            CompareField(changes, "Description", "Descrição", original.Description, current.Description, "Dados Básicos");
            CompareField(changes, "EntityDesignation", "Designação da Entidade", original.EntityDesignation, current.EntityDesignation, "Dados Básicos");
            CompareField(changes, "NumberOfEmployees", "Número de Funcionários", original.NumberOfEmployees?.ToString(), current.NumberOfEmployees?.ToString(), "Dados Básicos");

            // Endereço
            CompareField(changes, "Address", "Endereço", original.Address, current.Address, "Endereço");
            CompareField(changes, "City", "Cidade", original.City, current.City, "Endereço");
            CompareField(changes, "State", "Estado", original.State, current.State, "Endereço");
            CompareField(changes, "PostalCode", "CEP", original.PostalCode, current.PostalCode, "Endereço");

            // Identificadores
            CompareField(changes, "DGMFId", "ID DGMF", original.DGMFId, current.DGMFId, "Identificadores");
            CompareField(changes, "LocalID", "ID Local", original.LocalID, current.LocalID, "Identificadores");
            CompareField(changes, "GlobalID", "ID Global", original.GlobalID, current.GlobalID, "Identificadores");

            return changes;
        }

        /// <summary>
        /// Compara um campo específico entre duas versões
        /// </summary>
        private void CompareField(List<ClientChangeDto> changes, string fieldName, string displayName,
            string? oldValue, string? newValue, string category)
        {
            // Normalizar valores para comparação
            var normalizedOldValue = string.IsNullOrWhiteSpace(oldValue) ? null : oldValue.Trim();
            var normalizedNewValue = string.IsNullOrWhiteSpace(newValue) ? null : newValue.Trim();

            // Se os valores são diferentes, adicionar à lista de mudanças
            if (normalizedOldValue != normalizedNewValue)
            {
                changes.Add(new ClientChangeDto
                {
                    FieldName = fieldName,
                    DisplayName = displayName,
                    OldValue = normalizedOldValue,
                    NewValue = normalizedNewValue,
                    ChangeType = normalizedOldValue == null ? ChangeType.Added :
                                normalizedNewValue == null ? ChangeType.Removed :
                                ChangeType.Modified,
                    Category = category
                });
            }
        }

        /// <summary>
        /// Salva um rascunho do cliente com dados básicos e tabelas auxiliares
        /// </summary>
        /// <param name="draftData">Dados do rascunho do cliente</param>
        /// <param name="currentUserId">ID do usuário atual criando o rascunho</param>
        /// <returns>Cliente salvo com ID gerado</returns>
        public async Task<ClientInfoDto> SaveClientDraftAsync(ClientInfoDto draftData, int currentUserId)
        {
            try
            {
                _logger.LogInformation("Iniciando salvamento de rascunho do cliente...");

                // Validações básicas
                if (draftData == null)
                {
                    throw new ArgumentNullException(nameof(draftData), "Dados do rascunho são obrigatórios.");
                }

                if (string.IsNullOrWhiteSpace(draftData.TaxID))
                {
                    throw new ArgumentException("TaxID é obrigatório para salvar o rascunho.", nameof(draftData.TaxID));
                }

                // Verificar se já existe um cliente com o mesmo TaxID
                var existingClients = await SearchClientsAsync(
                    orgRegNumber: null,
                    taxID: draftData.TaxID,
                    companyName: null);

                if (existingClients.Any())
                {
                    throw new InvalidOperationException("Já existe um cliente cadastrado com este TaxID.");
                }

                // FASE 1: Criar cliente básico (sem tabelas auxiliares)
                var basicClientData = new ClientInfoDto
                {
                    // Dados básicos
                    OrgName = draftData.OrgName,
                    EntityName = draftData.EntityName,
                    TaxID = draftData.TaxID,
                    DocumentNumber = draftData.DocumentNumber,
                    OrgRegNumber = draftData.OrgRegNumber,
                    PrimaryIndustry = draftData.PrimaryIndustry,
                    Description = draftData.Description,
                    EntityDesignation = draftData.EntityDesignation,
                    NumberOfEmployees = draftData.NumberOfEmployees,

                    // Endereço
                    Address = draftData.Address,
                    City = draftData.City,
                    State = draftData.State,
                    StateName = draftData.StateName,
                    PostalCode = draftData.PostalCode,
                    CountryID = draftData.CountryID,
                    CountryPrefix = draftData.CountryPrefix,
                    CountryName = draftData.CountryName,
                    Region = draftData.Region,

                    // Status e identificadores
                    StatusID = draftData.StatusID,
                    DGMFId = draftData.DGMFId,
                    LocalID = draftData.LocalID,
                    GlobalID = draftData.GlobalID,

                    // BCK
                    //BCKId = draftData.BCKId, quem preenche isso é a Central de Cadastro

                    // Entidades auxiliares (IDs apenas)
                    ClientProgram = draftData.ClientProgram,
                    PrivateClientCategory = draftData.PrivateClientCategory,
                    
                    OrganizationType = draftData.OrganizationType,
                    Category = draftData.Category,

                    // Valores padrão para rascunho
                    IsActive = false,
                    IsOriginal = false,
                    CreatedDate = DateTime.UtcNow, // Usar UTC para consistência
                    ModifiedDate = DateTime.UtcNow,

                    // Inicializar listas vazias para tabelas auxiliares
                    Contacts = new List<ClientContactDto>(),
                    BCKPeople = new List<BCKPersonDto>(),
                    ResponsiblePersonnel = new List<ClientResponsiblePersonnelDto>()
                };

                // Salvar o cliente básico
                var savedClient = await AddAsync(basicClientData);
                var clientId = savedClient.ClientID;

                _logger.LogInformation("Cliente básico criado com sucesso. ClientID: {ClientId}", clientId);

                // FASE 2: Inserir dados nas tabelas auxiliares usando Domain Services
                try
                {
                    // 2.1: Inserir contatos usando ContactDomainService
                    if (draftData.Contacts?.Any() == true)
                    {
                        foreach (var contactDto in draftData.Contacts)
                        {
                            // Mapear DTO para Entity
                            var contactEntity = _mapper.Map<ClientContacts>(contactDto);
                            contactEntity.ClientID = clientId;
                            contactEntity.ClientContactID = 0; // Novo contato
                            contactEntity.CreatedDate = DateTime.UtcNow;
                            contactEntity.ModifiedDate = DateTime.UtcNow;

                            // Usar o Domain Service para inserir contatos
                            await _contactDomainService.AddContactAsync(contactEntity);
                        }
                        _logger.LogInformation("Contatos inseridos com sucesso: {Count} contatos", draftData.Contacts.Count);
                    }

                    // 2.2: Inserir pessoas do BCK usando BCKDomainService
                    if (draftData.BCKPeople?.Any() == true)
                    {
                        foreach (var bckPersonDto in draftData.BCKPeople)
                        {
                            // Mapear DTO para Entity
                            var bckPersonEntity = _mapper.Map<BCKPerson>(bckPersonDto);
                            bckPersonEntity.ClientID = clientId;
                            bckPersonEntity.BCKPersonID = 0; // Nova pessoa
                            bckPersonEntity.CreatedDate = DateTimeExtensions.GetBrazilianTime();
                            bckPersonEntity.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

                            // Usar o Domain Service para inserir pessoas BCK
                            await _bckDomainService.AddBCKPersonAsync(bckPersonEntity);
                        }
                        _logger.LogInformation("Pessoas BCK inseridas com sucesso: {Count} pessoas", draftData.BCKPeople.Count);
                    }

                    // 2.3: Inserir pessoa responsável (usuário atual) usando ResponsiblePersonnelDomainService
                    var responsiblePersonDto = new ClientResponsiblePersonnelDto
                    {
                        ClientResponsiblePersonnelID = 0, // Nova pessoa responsável
                        ClientID = clientId,
                        ResponsibilityTypeID = (int)ResponsibleTypeEnum.Executive, // Tipo padrão (pode ser configurável)
                        ChangedByUserID = currentUserId,
                        UserID = currentUserId,
                        IsActive = true,
                        CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                        ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                    };

                    // Mapear DTO para Entity usando AutoMapper
                    var responsiblePersonEntity = _mapper.Map<ClientResponsiblePersonnel>(responsiblePersonDto);

                    // Usar o Domain Service para inserir pessoa responsável
                    var savedResponsiblePerson = await _responsiblePersonnelDomainService.AddResponsiblePersonnelAsync(responsiblePersonEntity);

                    _logger.LogInformation("Pessoa responsável inserida com sucesso: UserID {UserId}, ID {ResponsiblePersonnelId}", currentUserId, savedResponsiblePerson.ClientResponsiblePersonnelID);

                    // 2.4: Inserir contatos da pessoa responsável (se houver)
                    if (draftData.ResponsiblePersonnel?.Any() == true)
                    {
                        foreach (var responsiblePersonContactDto in draftData.ResponsiblePersonnel)
                        {
                            // Mapear DTO para Entity usando AutoMapper
                            var responsiblePersonContactEntity = _mapper.Map<ClientResponsiblePersonnelContacts>(responsiblePersonContactDto);
                            responsiblePersonContactEntity.ClientResponsiblePersonnelID = savedResponsiblePerson.ClientResponsiblePersonnelID;
                            responsiblePersonContactEntity.ClientResponsiblePersonnelContactID = 0; // Novo contato
                            responsiblePersonContactEntity.CreatedDate = DateTimeExtensions.GetBrazilianTime();
                            responsiblePersonContactEntity.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

                            // Usar o Domain Service para inserir contatos da pessoa responsável
                            await _responsiblePersonnelDomainService.AddContactAsync(responsiblePersonContactEntity);
                        }
                        _logger.LogInformation("Contatos da pessoa responsável inseridos com sucesso: {Count} contatos", draftData.ResponsiblePersonnel.Count);
                    }

                    _logger.LogInformation("Todas as tabelas auxiliares inseridas com sucesso");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Erro ao inserir tabelas auxiliares para o cliente {ClientId}. Cliente básico foi criado.", clientId);
                    // Não falhar a operação se as tabelas auxiliares derem erro
                }

                // Retornar o cliente criado
                return savedClient;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar rascunho do cliente");
                throw; // Re-throw para o controller tratar
            }
        }

        /// <summary>
        /// Cria um novo cliente com dados básicos essenciais
        /// </summary>
        /// <param name="basicData">Dados básicos do cliente</param>
        /// <param name="currentUserId">ID do usuário atual criando o cliente</param>
        /// <returns>Cliente criado com dados básicos e status</returns>
        public async Task<ClientBasicDataDto> CreateClientWithBasicDataAsync(ClientBasicDataDto basicData, int currentUserId)
        {
            try
            {
                _logger.LogInformation("Iniciando criação de cliente com dados básicos...");

                var permitirCNPJAlfanumerico = Convert.ToBoolean(_configuration.GetSection($"Features:PermitirCnpjAlfanumerico").Value);

                // Validações básicas
                if (basicData == null)
                {
                    throw new ArgumentNullException(nameof(basicData), "Dados básicos são obrigatórios.");
                }

                if (string.IsNullOrWhiteSpace(basicData.TaxID))
                {
                    throw new ArgumentException("TaxID é obrigatório para criar o cliente.", nameof(basicData));
                }

                if (string.IsNullOrWhiteSpace(basicData.OrgName))
                {
                    throw new ArgumentException("Nome da organização é obrigatório para criar o cliente.", nameof(basicData));
                }

                // CPF → sempre numérico
                if (basicData.DocumentTypeID == 1)
                {
                    basicData.TaxID = Regex.Replace(basicData.TaxID, @"\D", "");
                    basicData.DocumentNumber = Regex.Replace(basicData.DocumentNumber, @"\D", "");
                }

                // CNPJ
                if (basicData.DocumentTypeID == 2 && !string.IsNullOrEmpty(basicData.DocumentNumber))
                {
                    if (permitirCNPJAlfanumerico)
                    {
                        // ✅ mantém letras e números
                        basicData.TaxID = Regex.Replace(basicData.TaxID, @"[^a-zA-Z0-9]", "").ToUpper();
                        basicData.DocumentNumber = Regex.Replace(basicData.DocumentNumber, @"[^a-zA-Z0-9]", "").ToUpper();
                    }
                    else
                    {
                        // ✅ comportamento antigo
                        basicData.TaxID = Regex.Replace(basicData.TaxID, @"\D", "");
                        basicData.DocumentNumber = Regex.Replace(basicData.DocumentNumber, @"\D", "");
                    }
                }

                // Verificar se já existe um cliente com o mesmo TaxID
                var existingClients = await SearchClientsAsync(
                    orgRegNumber: null,
                    taxID: basicData.TaxID,
                    companyName: null);

                if (existingClients.Any())
                {
                    throw new InvalidOperationException("Já existe um cliente cadastrado com este TaxID.");
                }

                var clientData = new ClientInfoDto
                {
                    OrgName = basicData.OrgName,
                    EntityName = basicData.EntityName ?? basicData.OrgName,
                    TaxID = basicData.TaxID,
                    DocumentNumber = basicData.DocumentNumber,
                    PrimaryIndustry = basicData.PrimaryIndustry,
                    Description = basicData.Description,
                    EntityDesignation = basicData.EntityDesignation,
                    DocumentTypeID = basicData.DocumentTypeID,
                    OrgRegNumber = basicData.OrgRegNumber,
                    Address = basicData.Address,
                    City = basicData.City,
                    State = basicData.State,
                    PostalCode = basicData.PostalCode,
                    AbbreviatedNames = basicData.AbbreviatedNames,
                    Group = basicData.Group,
                    GroupID = basicData.GroupID,
                    BusinessUnit = basicData.BusinessUnit,
                    Segment = basicData.Segment,
                    Sector = basicData.Sector,
                    SubSector = basicData.SubSector,
                    GlobalSegment = basicData.GlobalSegment,
                    Number = basicData.Number,
                    Street2 = basicData.Street2,
                    District = basicData.District,
                    Region = basicData.Region,
                    //Phone = basicData.Phone,
                    //Fax = basicData.Fax,
                    CodigoCNAE = basicData.CodigoCNAE,
                    //WebSite = basicData.WebSite,
                    OrgHierarchy = basicData.OrgHierarchy,
                    Situation = basicData.Situation,
                    DeloittePrivateClientIndicator = basicData.DeloittePrivateClientIndicator,
                    ClientProgramID = basicData.ClientProgramID,
                    ControllerDescription = basicData.ControllerDescription,
                    IsGlobalController = basicData.IsGlobalController,
                    CategoryID = basicData.CategoryID,
                    OrganizationTypeID = basicData.OrganizationTypeID,
                    
                    CountryID = basicData.CountryID,
                    CountryName = basicData.CountryName,
                    CategoryName = basicData.CategoryName,
                    ClientProgramName = basicData.ClientProgramName,
                    OrganizationTypeName = basicData.OrganizationTypeName,
                    PrivateClientCategoryID = basicData.PrivateClientCategoryID,

                    StateName = basicData.StateName,
                    CountryPrefix = basicData.CountryPrefix,


                    // Valores padrão para novo cliente
                    IsActive = true,
                    IsOriginal = false,
                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime(),
                    StatusID = (int)ClientStatusEnum.Draft,
                    
                    // Inicializar listas vazias
                    Contacts = new List<ClientContactDto>(),
                    BCKPeople = new List<BCKPersonDto>(),
                    ResponsiblePersonnel = new List<ClientResponsiblePersonnelDto>(),
                    PortalRequestDate = DateTime.Now,
                    PortalModifiedDate = DateTime.Now,
                    PortalModifiedUserId = basicData.PortalModifiedUserId,

                    UrgentBilling = basicData.UrgentBilling
                };

                // Salvar o cliente básico
                var savedClient = await AddAsync(clientData);
                var clientId = savedClient.ClientID;

                _logger.LogInformation("Cliente básico criado com sucesso. ClientID: {ClientId}", clientId);

                // Inserir pessoa responsável (usuário atual)
                try
                {
                    var responsiblePersonDto = new ClientResponsiblePersonnelDto
                    {
                        ClientResponsiblePersonnelID = 0, // Nova pessoa responsável
                        ClientID = clientId,
                        ResponsibilityTypeID = (int)ResponsibleTypeEnum.Executive,
                        ChangedByUserID = currentUserId,
                        UserID = currentUserId,
                        IsActive = true,
                        CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                        ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                    };

                    var responsiblePersonEntity = _mapper.Map<ClientResponsiblePersonnel>(responsiblePersonDto);
                    await _responsiblePersonnelDomainService.AddResponsiblePersonnelAsync(responsiblePersonEntity);

                    _logger.LogInformation("Pessoa responsável inserida com sucesso para o cliente {ClientId}", clientId);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Erro ao inserir pessoa responsável para o cliente {ClientId}. Cliente foi criado.", clientId);
                    // Não falhar a operação se a pessoa responsável der erro
                }

                // Retornar ClientBasicDataDto com o status preenchido
                var resultDto = new ClientBasicDataDto
                {
                    // Copiar dados básicos originais
                    ClientID = savedClient.ClientID,
                    OrgName = basicData.OrgName,
                    EntityName = basicData.EntityName,
                    TaxID = basicData.TaxID,
                    DocumentNumber = basicData.DocumentNumber,
                    PrimaryIndustry = basicData.PrimaryIndustry,
                    Description = basicData.Description,
                    EntityDesignation = basicData.EntityDesignation,
                    DocumentTypeID = basicData.DocumentTypeID,
                    
                    // Adicionar o status do cliente criado
                    ClientStatus = ClientStatusEnum.Draft
                };

                return resultDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar cliente com dados básicos");
                throw;
            }
        }

        /// <summary>
        /// Obtém os dados básicos de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados básicos do cliente</returns>
        public async Task<ClientBasicDataDto?> GetBasicDataAsync(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando dados básicos para o cliente {ClientId}...", clientId);

                var client = await _domainService.GetBasicDataAsync(clientId);
                if (client == null)
                {
                    _logger.LogWarning("Cliente {ClientId} não encontrado", clientId);
                    return null;
                }

                // Mapear para DTO
                var basicDataDto = _mapper.Map<ClientBasicDataDto>(client);
                
                _logger.LogInformation("Dados básicos encontrados para o cliente {ClientId}", clientId);
                return basicDataDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar dados básicos do cliente {ClientId}", clientId);
                throw;
            }
        }

        /// <summary>
        /// Obtém TODOS os dados dos steps de uma vez para um cliente
        /// Usado para Central de Cadastro editar clientes parcialmente criados
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados consolidados de todos os steps do cliente</returns>
        public async Task<AllStepsDataDto?> GetAllStepsDataAsync(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando todos os dados dos steps para o cliente {ClientId}...", clientId);

                // Buscar dados básicos
                var basicData = await GetBasicDataAsync(clientId);
                if (basicData == null)
                {
                    _logger.LogWarning("Cliente {ClientId} não encontrado", clientId);
                    return null;
                }

                // Buscar dados completos do cliente para mapear endereço
                var clientInfo = await _domainService.GetClientByIdAsync(clientId);
                if (clientInfo == null)
                {
                    _logger.LogWarning("Cliente {ClientId} não encontrado ao buscar dados completos", clientId);
                    return null;
                }

                basicData.isFix = clientInfo.isFix;
                basicData.FlagJaExisteJupiter = clientInfo.FlagJaExisteJupiter;
                basicData.UrgentBilling = clientInfo.UrgentBilling;
                basicData.PortalModifiedDate = clientInfo.PortalModifiedDate;
                basicData.PortalModifiedUserId = clientInfo.PortalModifiedUserId;
                basicData.PortalRequestDate = clientInfo.PortalRequestDate;
                basicData.GMDM_ID = clientInfo.GMDM_ID;



                basicData.PrivateClientCategoryID = clientInfo.PrivateClientCategoryID;
                // Buscar dados de endereço (já estão no clientInfo) Tinha que ser um domainService pra pegar o dto e montar o objeto
                var addressStepData = new AddressStepDataDto
                {
                    AddressID = null, // Será definido pelo sistema
                    Address = clientInfo.Address ?? string.Empty,
                    Number = clientInfo.Number.ToString(), // Valor padrão
                    Complement = string.Empty, // Valor padrão
                    Neighborhood = string.Empty, // Valor padrão
                    City = clientInfo.City ?? string.Empty,
                    State = clientInfo.State ?? string.Empty,
                    PostalCode = clientInfo.PostalCode ?? string.Empty,
                    CountryId = clientInfo.CountryID ?? 0,
                    CountryName = clientInfo.CountryName ?? string.Empty,
                    IsPrimary = true, // Valor padrão
                    IsActive = true // Valor padrão
                };

                // Buscar dados de contatos
                var contactsData = await _contactDomainService.GetContactsByClientAsync(clientId);
                var contactsStepData = contactsData?.Select(c => new ContactsStepDataDto
                {
                    ClientContactID = c.ClientContactID,
                    ClientID = clientId,
                    ContactsTypeID = c.ContactsTypeID,
                    ContactValue = c.ContactValue ?? string.Empty,
                    Name = c.Name ?? string.Empty,
                    Phone = c.Phone ?? string.Empty,
                    Email = c.Email ?? string.Empty,
                    Description = c.Description ?? string.Empty,
                    IsPrimary = c.IsPrimary,
                    IsActive = c.IsActive,
                    //ContactTypeName = c.ContactType?.ContactTypeName ?? string.Empty,
                    //ContactTypeCode = c.ContactType?.ContactTypeCode ?? string.Empty,
                    CreatedDate = c.CreatedDate,
                    ModifiedDate = c.ModifiedDate
                }).ToList();

                // Buscar dados de background check
                var backgroundCheckData = await _bckDomainService.GetBackgroundCheckDataAsync(clientId);
            
                var backgroundCheckStepData = backgroundCheckData;

                // Buscar dados de executivos
                var executivesData = await _bckDomainService.GetClientExecutivesDataAsync(clientId);
                var executivesStepData = executivesData;

                // Buscar dados de responsáveis pela conta
                var responsiblePersonnelData = await _responsiblePersonnelDomainService.GetByClientWithUserInfoAsync(clientId);
                var responsiblePersonnelStepData = responsiblePersonnelData.ToList();


                var clientManagementData = await _clientManagementDomainService.GetByClientAsync(clientId);
                var clientManagementStepData = clientManagementData.ToList();

                // Determinar steps completados
                var completedSteps = new List<string>();
                if (basicData != null) completedSteps.Add("documentAndBasic");
                if (addressStepData != null) completedSteps.Add("address");
                if (contactsData?.Any() == true) completedSteps.Add("contacts");
                if (backgroundCheckStepData != null) completedSteps.Add("backgroundCheck");
                if (executivesStepData?.Any() == true) completedSteps.Add("executives");
                if (responsiblePersonnelStepData?.Any() == true) completedSteps.Add("responsiblePersonnel");

                // Determinar se é parcialmente criado
                var isPartiallyCreated = completedSteps.Count < 6; // Agora são 6 steps totais (incluindo responsáveis)

                var allStepsData = new AllStepsDataDto
                {
                    BasicData = basicData,
                    AddressData = addressStepData,
                    ContactsData = contactsStepData,
                    BackgroundCheckData = backgroundCheckStepData,
                    ExecutivesData = executivesStepData, // Agora incluindo dados de executivos
                    ResponsiblePersonnelData = responsiblePersonnelStepData, // Agora incluindo dados de responsáveis pela conta
                    ClientManagementData = clientManagementStepData,
                    ClientId = clientId,
                    IsPartiallyCreated = isPartiallyCreated,
                    CompletedSteps = completedSteps,
                    CurrentStatus = basicData.ClientStatus?.ToString() ?? "Desconhecido"
                };

                _logger.LogInformation("Todos os dados dos steps encontrados para o cliente {ClientId}. Steps completados: {CompletedSteps}", 
                    clientId, string.Join(", ", completedSteps));

                return allStepsData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar todos os dados dos steps do cliente {ClientId}", clientId);
                throw;
            }
        }

        /// <summary>
        /// Atualiza dados básicos de um cliente existente
        /// </summary>
        /// <param name="clientId">ID do cliente a ser atualizado</param>
        /// <param name="basicData">Dados básicos atualizados</param>
        /// <param name="currentUserId">ID do usuário atual realizando a atualização</param>
        /// <returns>Cliente atualizado</returns>
        public async Task<ClientInfoDto> UpdateClientBasicDataAsync(int clientId, ClientBasicDataDto basicData, int currentUserId)
        {
            try
            {
                _logger.LogInformation("Iniciando atualização de dados básicos para o cliente {ClientId}...", clientId);

                var permitirCNPJAlfanumerico = Convert.ToBoolean(_configuration.GetSection($"Features:PermitirCnpjAlfanumerico").Value);

                // Validações básicas
                if (basicData == null)
                {
                    throw new ArgumentNullException(nameof(basicData), "Dados básicos são obrigatórios.");
                }

                if (string.IsNullOrWhiteSpace(basicData.OrgName))
                {
                    throw new ArgumentException("Nome da organização é obrigatório para atualizar o cliente.", nameof(basicData.OrgName));
                }

                // CPF → sempre numérico
                if (basicData.DocumentTypeID == 1)
                {
                    basicData.TaxID = Regex.Replace(basicData.TaxID, @"\D", "");
                    basicData.DocumentNumber = Regex.Replace(basicData.DocumentNumber, @"\D", "");
                }

                // CNPJ
                if (basicData.DocumentTypeID == 2 && !string.IsNullOrEmpty(basicData.DocumentNumber))
                {
                    if (permitirCNPJAlfanumerico)
                    {
                        // ✅ mantém letras e números
                        basicData.TaxID = Regex.Replace(basicData.TaxID, @"[^a-zA-Z0-9]", "").ToUpper();
                        basicData.DocumentNumber = Regex.Replace(basicData.DocumentNumber, @"[^a-zA-Z0-9]", "").ToUpper();
                    }
                    else
                    {
                        // ✅ comportamento antigo
                        basicData.TaxID = Regex.Replace(basicData.TaxID, @"\D", "");
                        basicData.DocumentNumber = Regex.Replace(basicData.DocumentNumber, @"\D", "");
                    }
                }

                // Usar o novo método que atualiza apenas os dados básicos
                await _domainService.UpdateBasicDataPartialAsync(clientId, basicData, currentUserId);

                _logger.LogInformation("Dados básicos atualizados com sucesso para o cliente {ClientId}", clientId);

                // Buscar o cliente atualizado para retornar
                var resultClient = await GetByIdAsync(clientId);
                return resultClient;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar dados básicos do cliente {ClientId}", clientId);
                throw;
            }
        }

        // Métodos para operações específicas usando Domain Services
        public async Task<ClientContacts> AddContactAsync(ClientContacts contact)
        {
            return await _contactDomainService.AddContactAsync(contact);
        }

        public async Task<BCKPerson> AddBCKPersonAsync(BCKPerson bckPerson)
        {
            return await _bckDomainService.AddBCKPersonAsync(bckPerson);
        }

        public async Task<ClientResponsiblePersonnel> AddResponsiblePersonnelAsync(ClientResponsiblePersonnel responsiblePerson)
        {
            return await _responsiblePersonnelDomainService.AddResponsiblePersonnelAsync(responsiblePerson);
        }

        public async Task<IEnumerable<ClientContacts>> GetContactsByClientAsync(int clientId)
        {
            return await _contactDomainService.GetContactsByClientAsync(clientId);
        }

        public async Task<IEnumerable<ClientContactDto>> GetClientContactsAsync(int clientId)
        {
            try
            {
                // Buscar contatos do cliente usando o domain service
                var contacts = await _contactDomainService.GetContactsByClientAsync(clientId);
                
                // Mapear para DTOs usando AutoMapper
                var contactDtos = _mapper.Map<IEnumerable<ClientContactDto>>(contacts);
                
                return contactDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar contatos do cliente {ClientId}", clientId);
                throw;
            }
        }

        public async Task<ClientContactDto> SaveClientContactAsync(ClientContactDto contactDto)
        {
            try
            {
                // Mapear DTO para Entity
                var contactEntity = _mapper.Map<ClientContacts>(contactDto);
                
                // Definir valores padrão para novo contato
                contactEntity.CreatedDate = DateTimeExtensions.GetBrazilianTime();
                contactEntity.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                contactEntity.IsActive = true;
                
                // Salvar usando o domain service
                var savedContact = await _contactDomainService.AddContactAsync(contactEntity);
                
                // Mapear de volta para DTO e retornar
                var savedContactDto = _mapper.Map<ClientContactDto>(savedContact);
                
                return savedContactDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar contato para o cliente {ClientId}", contactDto.ClientID);
                throw;
            }
        }

        public async Task<ClientContactDto> UpdateClientContactAsync(ClientContactDto contactDto)
        {
            try
            {
                // Mapear DTO para Entity
                var contactEntity = _mapper.Map<ClientContacts>(contactDto);
                
                // Atualizar data de modificação
                contactEntity.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                
                // Atualizar usando o domain service
                var updatedContact = await _contactDomainService.UpdateContactAsync(contactEntity);
                
                // Mapear de volta para DTO e retornar
                var updatedContactDto = _mapper.Map<ClientContactDto>(updatedContact);
                
                return updatedContactDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar contato {ContactId} do cliente {ClientId}", contactDto.ClientContactID, contactDto.ClientID);
                throw;
            }
        }

        public async Task DeleteClientContactAsync(int contactId)
        {
            try
            {
                // Remover usando o domain service
                await _contactDomainService.RemoveContactAsync(contactId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover contato {ContactId}", contactId);
                throw;
            }
        }

        public async Task<IEnumerable<BCKPersonDto>> GetClientExecutivesAsync(int clientId)
        {
            try
            {
                // Buscar executivos do cliente usando o domain service
                var executives = await _bckDomainService.GetByClientWithRelationsAsync(clientId);
                
                // Mapear para DTOs usando AutoMapper
                var executiveDtos = _mapper.Map<IEnumerable<BCKPersonDto>>(executives);
                
                return executiveDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar executivos do cliente {ClientId}", clientId);
                throw;
            }
        }

        public async Task<BCKPersonDto> SaveClientExecutiveAsync(CreateBCKPersonDto executiveDto)
        {
            try
            {
                // Usar o Domain Service para salvar o executivo completo
                var savedBCKPerson = await _bckDomainService.SaveExecutiveWithPersonAsync(executiveDto);
                
                // Mapear de volta para DTO e retornar
                var savedExecutiveDto = _mapper.Map<BCKPersonDto>(savedBCKPerson);
                
                return savedExecutiveDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar executivo para o cliente {ClientId}", executiveDto.ClientID);
                throw;
            }
        }

        public async Task<BCKPersonDto> UpdateClientExecutiveAsync(BCKPersonDto executiveDto)
        {
            try
            {
                // Usar o Domain Service para atualizar o executivo completo
                var updatedBCKPerson = await _bckDomainService.UpdateExecutiveWithPersonAsync(executiveDto);
                
                // Mapear de volta para DTO e retornar
                var updatedExecutiveDto = _mapper.Map<BCKPersonDto>(updatedBCKPerson);
                
                return updatedExecutiveDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar executivo {ExecutiveId} do cliente {ClientId}", executiveDto.BCKPersonID, executiveDto.ClientID);
                throw;
            }
        }

        public async Task DeactivateBCKPersonAsync(int executiveId)
        {
            try
            {
                await _bckDomainService.DeactivateBCKPersonAsync(executiveId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desativar executivo BCK {ExecutiveId}", executiveId);
                throw;
            }
        }

        /// <summary>
        /// Atualiza o status de um cliente
        /// </summary>
        public async Task UpdateClientStatusAsync(int clientId, int newStatusId, int? userId = null)
        {
            try
            {
                _logger.LogInformation("Iniciando atualização de status do cliente {ClientId} para status {StatusId}", clientId, newStatusId);

                // Chama o Domain Service para atualizar o status
                await _domainService.UpdateClientStatusAsync(clientId, newStatusId, userId);

                _logger.LogInformation("Status do cliente {ClientId} atualizado com sucesso para {StatusId}", clientId, newStatusId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status do cliente {ClientId} para {StatusId}", clientId, newStatusId);
                throw;
            }
        }

        /// <summary>
        /// Atualiza o status de um cliente e o usuário que realizou a alteração
        /// </summary>
        public async Task UpdateClientStatusRegistrationCentralUserAsync(int clientId, int newStatusId, int registrationCentralUserId, bool blockReplaceIfExists = false)
        {
            try
            {
                _logger.LogInformation("Iniciando atualização de status do cliente {clientId} para status {newStatusId} pelo usuário {registrationCentralUserId}", clientId, newStatusId, registrationCentralUserId);

                // Chama o Domain Service para atualizar o status e o usuário que realizou a alteração
                await _domainService.UpdateClientStatusRegistrationCentralUserAsync(clientId, newStatusId, registrationCentralUserId, blockReplaceIfExists);

                _logger.LogInformation("Status do cliente {clientId} atualizado com sucesso para {newStatusId} pelo usuário {registrationCentralUserId}", clientId, newStatusId, registrationCentralUserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status do cliente {clientId} para {newStatusId} pelo usuário {registrationCentralUserId}", clientId, newStatusId, registrationCentralUserId);
                throw;
            }
        }

        public async Task<IEnumerable<BCKPerson>> GetBCKPeopleByClientAsync(int clientId)
        {
            return await _bckDomainService.GetBCKPeopleByClientAsync(clientId);
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetResponsiblePersonnelByClientAsync(int clientId)
        {
            return await _responsiblePersonnelDomainService.GetByClientAsync(clientId);
        }

        public async Task<ClientResponsiblePersonnelContacts> AddResponsiblePersonnelContactAsync(ClientResponsiblePersonnelContacts contact)
        {
            return await _responsiblePersonnelDomainService.AddContactAsync(contact);
        }

        /// <summary>
        /// Busca pessoas responsáveis por cliente com informações completas do usuário
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        public async Task<IEnumerable<ClientResponsiblePersonnelWithUserDto>> GetClientResponsiblePersonnelAsync(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando pessoas responsáveis pelo cliente {ClientId}...", clientId);

                var responsiblePersonnel = await _responsiblePersonnelDomainService.GetByClientWithUserInfoAsync(clientId);

                _logger.LogInformation("Encontradas {Count} pessoas responsáveis pelo cliente {ClientId}", 
                    responsiblePersonnel.Count(), clientId);

                return responsiblePersonnel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar pessoas responsáveis pelo cliente {ClientId}", clientId);
                throw;
            }
        }

        /// <summary>
        /// Busca tipos de responsabilidade ativos
        /// </summary>
        /// <returns>Lista de tipos de responsabilidade ativos</returns>
        public async Task<IEnumerable<ResponsibilityTypeDto>> GetResponsibilityTypesAsync()
        {
            try
            {
                _logger.LogInformation("Buscando tipos de responsabilidade ativos...");

                var responsibilityTypes = await _responsiblePersonnelDomainService.GetActiveResponsibilityTypesAsync();

                _logger.LogInformation("Encontrados {Count} tipos de responsabilidade ativos", 
                    responsibilityTypes.Count());

                return responsibilityTypes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar tipos de responsabilidade");
                throw;
            }
        }

        /// <summary>
        /// Busca usuários ativos para dropdown
        /// </summary>
        /// <returns>Lista de usuários ativos</returns>
        public async Task<IEnumerable<ActiveUserDto>> GetActiveUsersAsync()
        {
            try
            {
                _logger.LogInformation("Buscando usuários ativos...");

                var users = await _responsiblePersonnelDomainService.GetActiveUsersAsync();

                _logger.LogInformation("Encontrados {Count} usuários ativos", users.Count());

                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar usuários ativos");
                throw;
            }
        }

        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        /// <param name="createDto">Dados para criar a pessoa responsável</param>
        /// <returns>Pessoa responsável criada</returns>
        public async Task<ClientResponsiblePersonnelWithUserDto> AddClientResponsiblePersonnelAsync(CreateClientResponsiblePersonnelDto createDto)
        {
            try
            {
                _logger.LogInformation("Adicionando pessoa responsável ao cliente {ClientId}...", createDto.ClientID);

                // Criar entidade
                var responsiblePerson = new ClientResponsiblePersonnel
                {
                    ClientID = createDto.ClientID,
                    UserID = createDto.UserID,
                    ChangedByUserID = createDto.ChangedByUserID,
                    ResponsibilityTypeID = createDto.ResponsibilityTypeID,
                    IsActive = createDto.IsActive,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    LastModifiedDate = DateTime.UtcNow
                };

                // Adicionar via domain service
                var createdPerson = await _responsiblePersonnelDomainService.AddResponsiblePersonnelAsync(responsiblePerson);

                // Buscar dados expandidos
                var responsiblePersonnel = await _responsiblePersonnelDomainService.GetByClientWithUserInfoAsync(createDto.ClientID);
                var addedPerson = responsiblePersonnel.FirstOrDefault(rp => rp.ClientResponsiblePersonnelID == createdPerson.ClientResponsiblePersonnelID);

                if (addedPerson == null)
                {
                    throw new InvalidOperationException("Erro ao buscar pessoa responsável criada");
                }

                _logger.LogInformation("Pessoa responsável adicionada com sucesso ao cliente {ClientId}", createDto.ClientID);

                return addedPerson;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao adicionar pessoa responsável ao cliente {ClientId}", createDto.ClientID);
                throw;
            }
        }

        /// <summary>
        /// Atualiza uma pessoa responsável existente
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <param name="updateDto">Dados para atualizar</param>
        /// <returns>Pessoa responsável atualizada</returns>
        public async Task<ClientResponsiblePersonnelDto> UpdateClientResponsiblePersonnelAsync(int responsiblePersonnelId, CreateClientResponsiblePersonnelDto updateDto)
        {
            try
            {
                _logger.LogInformation("Atualizando pessoa responsável {ResponsiblePersonnelId}...", responsiblePersonnelId);

                //// Buscar pessoa responsável existente
                //var existingPerson = await _responsiblePersonnelDomainService.GetByIdAsync(responsiblePersonnelId);
                //if (existingPerson == null)
                //{
                //    throw new InvalidOperationException($"Pessoa responsável {responsiblePersonnelId} não encontrada");
                //}

                ClientResponsiblePersonnel existingPerson = new ClientResponsiblePersonnel();
                existingPerson.ClientResponsiblePersonnelID = responsiblePersonnelId;
                existingPerson.ClientID = updateDto.ClientID;
                // Atualizar dados
                existingPerson.UserID = updateDto.UserID;
                existingPerson.ResponsibilityTypeID = updateDto.ResponsibilityTypeID;
                existingPerson.IsActive = updateDto.IsActive;
                existingPerson.ModifiedDate = DateTime.UtcNow;

                // Atualizar via domain service
                await _responsiblePersonnelDomainService.UpdateAsync(existingPerson);

                //// Buscar dados expandidos atualizados
                //var responsiblePersonnel = await _responsiblePersonnelDomainService.GetByClientWithUserInfoAsync(updateDto.ClientID);
                //var updatedPerson = responsiblePersonnel.FirstOrDefault(rp => rp.ClientResponsiblePersonnelID == responsiblePersonnelId);

                //if (updatedPerson == null)
                //{
                //    throw new InvalidOperationException("Erro ao buscar pessoa responsável atualizada");
                //}

                //_logger.LogInformation("Pessoa responsável {ResponsiblePersonnelId} atualizada com sucesso", responsiblePersonnelId);

                //return updatedPerson;

                return _mapper.Map<ClientResponsiblePersonnelDto>(existingPerson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar pessoa responsável {ResponsiblePersonnelId}", responsiblePersonnelId);
                throw;
            }
        }

        /// <summary>
        /// Remove uma pessoa responsável
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>True se removido com sucesso</returns>
        public async Task<bool> RemoveClientResponsiblePersonnelAsync(int responsiblePersonnelId)
        {
            try
            {
                _logger.LogInformation("Removendo pessoa responsável {ResponsiblePersonnelId}...", responsiblePersonnelId);

                var result = await _responsiblePersonnelDomainService.RemoveResponsiblePersonnelAsync(responsiblePersonnelId);

                if (result)
                {
                    _logger.LogInformation("Pessoa responsável {ResponsiblePersonnelId} removida com sucesso", responsiblePersonnelId);
                }
                else
                {
                    _logger.LogWarning("Pessoa responsável {ResponsiblePersonnelId} não encontrada para remoção", responsiblePersonnelId);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao remover pessoa responsável {ResponsiblePersonnelId}", responsiblePersonnelId);
                throw;
            }
        }

        /// <summary>
        /// Salva dados de Background Check e informações gerais do cliente
        /// </summary>
        /// <param name="backgroundCheckData">Dados de Background Check</param>
        /// <returns>Dados salvos</returns>
        public async Task<BackgroundCheckStepDataDto> SaveBackgroundCheckDataAsync(BackgroundCheckStepDataDto backgroundCheckData)
        {
            try
            {
                _logger.LogInformation("Iniciando salvamento de dados de Background Check para o cliente {ClientId}...", backgroundCheckData.ClientID);

                // Validações básicas
                if (backgroundCheckData == null)
                {
                    throw new ArgumentNullException(nameof(backgroundCheckData), "Dados de Background Check são obrigatórios.");
                }

                if (backgroundCheckData.ClientID <= 0)
                {
                    throw new ArgumentException("ID do cliente é obrigatório.", nameof(backgroundCheckData.ClientID));
                }

                // Verificar se o cliente existe
                var existingClient = await GetByIdAsync(backgroundCheckData.ClientID);
                if (existingClient == null)
                {
                    throw new ArgumentException($"Cliente com ID {backgroundCheckData.ClientID} não encontrado.", nameof(backgroundCheckData.ClientID));
                }

                BCK bckEntity = new BCK();
                if (backgroundCheckData.BCKID == null || backgroundCheckData.BCKID == 0)
                {
                    // Salvar dados de BCK usando BCKDomainService
                    bckEntity = await _bckDomainService.SaveBCKDataAsync(
                    backgroundCheckData.ClientID,
                    backgroundCheckData.Business,
                    backgroundCheckData.LastUpdate,
                    backgroundCheckData.BCKTypeId.Value,
                    backgroundCheckData.BCKID_SN,
                    backgroundCheckData.BCKCreation_SN,
                    backgroundCheckData.BCKFinalization_SN
                );

                }
                else
                {
                    bckEntity = await _bckDomainService.GetByIdAsync(backgroundCheckData.BCKID.Value);
                    bckEntity.Business = backgroundCheckData.Business;
                    bckEntity.BCKTypeId = backgroundCheckData.BCKTypeId;
                    bckEntity.LastUpdate = backgroundCheckData.LastUpdate;
                    bckEntity.BCKID_SN = backgroundCheckData.BCKID_SN;
                    bckEntity.BCKCreation_SN = backgroundCheckData.BCKCreation_SN;
                    bckEntity.BCKFinalization_SN = backgroundCheckData.BCKFinalization_SN;
                    await _bckDomainService.UpdateAsync(bckEntity);
                }

                    // Atualizar dados do cliente usando ClientDomainService
                    var clientToUpdate = await _domainService.GetClientByIdAsync(backgroundCheckData.ClientID);
                if (clientToUpdate != null)
                {
                    // Atualizar apenas os campos relacionados às categorias
                    if (backgroundCheckData.PrivateClientCategoryID.HasValue)
                        clientToUpdate.PrivateClientCategoryID = backgroundCheckData.PrivateClientCategoryID.Value;
                    
                    if (backgroundCheckData.OrganizationTypeID.HasValue)
                        clientToUpdate.OrganizationTypeID = backgroundCheckData.OrganizationTypeID.Value;
                    
                    if (backgroundCheckData.CategoryID.HasValue)
                        clientToUpdate.CategoryID = backgroundCheckData.CategoryID.Value;
                    
                    if (backgroundCheckData.ClientProgramID.HasValue)
                        clientToUpdate.ClientProgramID = backgroundCheckData.ClientProgramID.Value;
                    
                    // Atualizar dados comerciais
                    clientToUpdate.SellTo = backgroundCheckData.SellTo;
                    clientToUpdate.AccessType = backgroundCheckData.AccessType;
                    clientToUpdate.AccountType = backgroundCheckData.AccountType;
                    clientToUpdate.GupClientGroup = backgroundCheckData.GupClientGroup;
                    //clientToUpdate.Sector = backgroundCheckData.Sector;
                    //clientToUpdate.SubSector = backgroundCheckData.SubSector;
                    clientToUpdate.SicName = backgroundCheckData.SicName;
                    clientToUpdate.EntityDesignation = backgroundCheckData.EntityDesignation;
                    clientToUpdate.Description = backgroundCheckData.Description;
                    
                    // Atualizar dados de taxonomia
                    clientToUpdate.ClassificationDescription = backgroundCheckData.ClassificationDescription;
                    clientToUpdate.HasHadOtherNamesInLastThreeYears = backgroundCheckData.HasHadOtherNamesInLastThreeYears;
                    clientToUpdate.OtherNamesLastYears = backgroundCheckData.OtherNamesLastYears;
                    clientToUpdate.IsPubliclyListedOrTraded = backgroundCheckData.IsPubliclyListedOrTraded;
                    clientToUpdate.PubliclyListedOrTraded = backgroundCheckData.PubliclyListedOrTraded;
                    clientToUpdate.LocalLanguageName = backgroundCheckData.LocalLanguageName;
                    clientToUpdate.OwnershipPercentage = backgroundCheckData.OwnerShipPercentage;
                    clientToUpdate.ExtendedOwnership = backgroundCheckData.ExtendedOwnership;
                    //clientToUpdate.AbbreviatedNames = backgroundCheckData.AbbreviatedNames;
                    //clientToUpdate.IsGlobalController = backgroundCheckData.IsGlobalController;
                    //clientToUpdate.ControllerDescription = backgroundCheckData.ControllerDescription;
                    //clientToUpdate.ParentEntityID = backgroundCheckData.ParentEntityID;
                    clientToUpdate.EntityRole = backgroundCheckData.EntityRole;
                    clientToUpdate.NumberOfEmployees = backgroundCheckData.NumberOfEmployees;

                    //clientToUpdate.BCKId = bckEntity.BCKId;

                    // Atualizar data de modificação
                    clientToUpdate.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                    
                    await _domainService.UpdateClientAsync(clientToUpdate);
                }

                // Atualizar o DTO de retorno com os IDs salvos
                backgroundCheckData.BCKID = bckEntity.BCKId;
                backgroundCheckData.CreatedDate = bckEntity.CreatedDate;
                backgroundCheckData.ModifiedDate = bckEntity.ModifiedDate;
                
                _logger.LogInformation("Dados de Background Check salvos com sucesso para o cliente {ClientId}", backgroundCheckData.ClientID);

                return backgroundCheckData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao salvar dados de Background Check para o cliente {ClientId}", backgroundCheckData?.ClientID);
                throw;
            }
        }

        public async Task<BackgroundCheckStepDataDto?> GetBackgroundCheckDataAsync(int clientId)
        {
            return await _bckDomainService.GetBackgroundCheckDataAsync(clientId);
        }

        public async Task<IEnumerable<ClientStatusOptionDto>> GetClientStatusOptionsAsync()
        {
            var clientStatuses = await _optionsDomainService.GetActiveClientStatusesAsync();
            return _mapper.Map<IEnumerable<ClientStatusOptionDto>>(clientStatuses);
        }

        public async Task<ClientInfoDto?> GetByIdWithRelationsAsync(int id)
        {
            var client = await _domainService.GetByIdWithRelationsAsync(id);
            return _mapper.Map<ClientInfoDto?>(client);
        }

        public async Task<IEnumerable<ClientInfoDto>> GetAllWithRelationship(bool withLegacy = true)
        {
            var client = await _domainService.GetAllWithRelationship(withLegacy);
            return _mapper.Map<IEnumerable<ClientInfoDto>>(client);
        }

        public async Task<IEnumerable<ClientInfoDto>> GetAllDrafts(string taxid)
        {
            var client = await _domainService.GetAllDrafts(taxid);
            return _mapper.Map<IEnumerable<ClientInfoDto>>(client);
        }


        /// <summary>
        /// Retorna o responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        public async Task<ClientResponsiblePersonnelWithUserDto> GetRegistrationCenterUserAsync(int clientId)
        {
            try
            {
                _logger.LogInformation("Buscando Retorna o responsável da Central de Cadastro pelo Cliente {ClientId}...", clientId);

                var responsiblePersonnel = await _responsiblePersonnelDomainService.GetRegistrationCenterUserAsync(clientId);

                _logger.LogInformation("Não foram encontradas responsáveis da Central de Cadastro pelo Cliente {ClientId}", clientId);

                return responsiblePersonnel;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar responsáveis da Central de Cadastro pelo Cliente {ClientId}", clientId);
                throw;
            }
        }

        /// <summary>
        /// Atribui usuário da central de cadastro que vai ficar responsável
        /// </summary>
        public async Task AssignUserToClientAsync(int clientId, int registrationCentralUserId, int newStatusId)
        {
            try
            {
                // Chama o Domain Service para atualizar o status e o usuário que realizou a alteração
                await _domainService.AssignUserToClientAsync(clientId, registrationCentralUserId, newStatusId);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atribuir o usuário para o cadastro do cliente");
                throw;
            }
        }

        public async Task<IEnumerable<ClientManageDto>> GetClientManageList(string? executiveUserEmail)
        {
            // Buscar executivos do cliente usando o domain service
            var list = await _domainService.GetClientManageList(executiveUserEmail);

            return list;
        }

        public async Task<IEnumerable<ClientSearchResultDto>> SearchAllClientsWithoutRulesAsync(string? orgRegNumber = null, string? taxID = null, string? companyName = null, string? entityName = null, int? statusID = null, string? address = null, int? userID = null, int? pageNumber = 0, int? pageSize = 100)
        {
            return await _domainService.SearchAllClientsWithoutRulesAsync(orgRegNumber, taxID, companyName, entityName, statusID, address, userID, pageNumber, pageSize);
        }

        public async Task<int> RegisterInCVECount(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.RegisterInCVECount(startDate, endDate);
        }

        public async Task<int> EditInCVECount(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.EditInCVECount(startDate, endDate);
        }

        public async Task<IEnumerable<MonthlyClientActivityDto>> GetMonthlyClientActivities(DateTime? startDate, DateTime? endDate)
        {
           return await _domainService.GetMonthlyClientActivities(startDate, endDate);
        }

        public async Task<IEnumerable<ClientStatusReportDto>> GetClientStatusReport(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.GetClientStatusReport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientFinishedRangeDto>> GetClientFinishedRange(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.GetClientFinishedRange(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> RegisterInCVECountExport(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.RegisterInCVECountExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> EditInCVECountExport(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.EditInCVECountExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusReportExport(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.GetClientStatusReportExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientFinishedRangeExport(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.GetClientFinishedRangeExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientFinishedRangeDto>> GetClientStatusRange(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.GetClientStatusRange(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusRangeExport(DateTime? startDate, DateTime? endDate)
        {
            return await _domainService.GetClientStatusRangeExport(startDate, endDate);
        }

        public async Task<IEnumerable<BCKMigrados>> GetBCKMigradosAsync(int clientId, string documentNumber)
        {
            return await _bckDomainService.GetBCKMigradosAsync(clientId, documentNumber);
        }

        public async Task<IEnumerable<ClientDashboardByCCDto>> ClientDashboardByCC()
        {
            return await _domainService.ClientDashboardByCC();
        }

        public async Task<BCKDto> GetCurrentBCKAsync(int clientId)
        {
            return await _bckDomainService.GetCurrentBCKAsync(clientId);
        }

        public async Task FinalizeBCKAsync(FinalizeBckRequestDto dto, int userID)
        {
            await _bckDomainService.FinalizeBCKAsync(dto, userID);
        }



    }
}