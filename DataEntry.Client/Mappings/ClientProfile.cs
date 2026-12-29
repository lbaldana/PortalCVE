using AutoMapper;
using DataEntry.Audit.Application.DTOs;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Integration.Domain.Entities;
using System.Text.RegularExpressions;

namespace DataEntry.Client.Mappings
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<IntegrationControl, IntegrationControlDto>();
            CreateMap<IntegrationControlDto, IntegrationControl>();

            CreateMap<CNPJInfo, CNPJInfoDto>();
            CreateMap<CNPJInfoDto, CNPJInfo>();

            CreateMap<ClientInfo, ClientInfoDto>()
                // ===== CHAVE PRIMÁRIA =====
                .ForMember(dest => dest.ClientID, opt => opt.MapFrom(src => src.ClientID))
                .ForMember(dest => dest.OrgID, opt => opt.MapFrom(src => src.OrgID))

                // ===== DADOS BÁSICOS DO CLIENTE =====
                .ForMember(dest => dest.OrgName, opt => opt.MapFrom(src => src.OrgName ?? string.Empty))
                .ForMember(dest => dest.EntityName, opt => opt.MapFrom(src => src.EntityName ?? string.Empty))
                .ForMember(dest => dest.TaxID, opt => opt.MapFrom(src => src.TaxID ?? string.Empty))
                .ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.DocumentNumber ?? string.Empty))
                .ForMember(dest => dest.OrgRegNumber, opt => opt.MapFrom(src => src.OrgRegNumber ?? string.Empty))
                .ForMember(dest => dest.PrimaryIndustry, opt => opt.MapFrom(src => src.PrimaryIndustry ?? string.Empty))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.IsOriginal, opt => opt.MapFrom(src => src.IsOriginal))

                // ===== DADOS ADICIONAIS =====
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description ?? string.Empty))
                .ForMember(dest => dest.EntityDesignation, opt => opt.MapFrom(src => src.EntityDesignation ?? string.Empty))
                .ForMember(dest => dest.NumberOfEmployees, opt => opt.MapFrom(src => src.NumberOfEmployees))

                // ===== ENDEREÇO =====
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address ?? string.Empty))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City ?? string.Empty))
                .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State ?? string.Empty))
                .ForMember(dest => dest.StateName, opt => opt.MapFrom(src => src.StateName ?? string.Empty))
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode ?? string.Empty))
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.CountryName ?? string.Empty))
                //.ForMember(dest => dest.CountryPrefix, opt => opt.MapFrom(src => src.CountryPrefix ?? string.Empty))
                .ForMember(dest => dest.CountryID, opt => opt.MapFrom(src => src.CountryID))

                // ===== STATUS =====
                .ForMember(dest => dest.StatusID, opt => opt.MapFrom(src => src.StatusID))
                .ForMember(dest => dest.ClientStatus, opt => opt.MapFrom(src => src.Status))

                // ===== IDENTIFICADORES =====
                .ForMember(dest => dest.DGMFId, opt => opt.MapFrom(src => src.DGMFId ?? string.Empty))
                .ForMember(dest => dest.LocalID, opt => opt.MapFrom(src => src.LocalID ?? string.Empty))
                .ForMember(dest => dest.GlobalID, opt => opt.MapFrom(src => src.GlobalID ?? string.Empty))

                // ===== BCK =====
                //.ForMember(dest => dest.BCKId, opt => opt.MapFrom(src => src.BCKId))
                //.ForMember(dest => dest.BCK, opt => opt.MapFrom(src => src.BCK))

                // ===== CONTATOS =====
                .ForMember(dest => dest.Contacts, opt => opt.MapFrom(src => src.ClientContacts))

                // ===== PESSOAS DO BCK =====
                //.ForMember(dest => dest.BCKPeople, opt => opt.MapFrom(src => src.BCKPeople))

                // ===== AUDITORIA =====
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate))

                // ===== CAMPOS COMPUTADOS =====
                .ForMember(dest => dest.DocumentTypeID, opt => opt.MapFrom(src => src.DocumentTypeID))
                .ForMember(dest => dest.SmartNetID, opt => opt.MapFrom(src => src.LocalID ?? string.Empty))
                .ForMember(dest => dest.JupiterID, opt => opt.MapFrom(src => src.GlobalID ?? string.Empty))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.OrgName ?? string.Empty))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.OrgName ?? string.Empty))

                 // CORREÇÃO: Mapear campos de relacionamento corretamente
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.OrganizationType, opt => opt.MapFrom(src => src.OrganizationType))
                .ForMember(dest => dest.ClientProgram, opt => opt.MapFrom(src => src.ClientProgram))
                .ForMember(dest => dest.PrivateClientCategory, opt => opt.MapFrom(src => src.PrivateClientCategory))
                .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country));

            CreateMap<ClientInfoDto, ClientInfo>()
                // Ignorar propriedades que não existem na entidade ou são computadas
                .ForMember(dest => dest.BCKs, opt => opt.Ignore())
                //.ForMember(dest => dest.BCKPeople, opt => opt.Ignore())
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.ClientProgram, opt => opt.Ignore())
                .ForMember(dest => dest.Country, opt => opt.Ignore())
                .ForMember(dest => dest.OrganizationType, opt => opt.Ignore())
                .ForMember(dest => dest.PrivateClientCategory, opt => opt.Ignore())
                // Mapear IsActive corretamente
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                // Mapear IsOriginal corretamente
                .ForMember(dest => dest.IsOriginal, opt => opt.MapFrom(src => src.IsOriginal))
                // Ignorar propriedades do DTO que não existem na entidade
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()); // Será definido pelo sistema

            // Mapeamentos para dropdowns
            CreateMap<Localization, LocalizationDto>();
            CreateMap<Localization, LocalizationOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.LocalizationID));
            CreateMap<OrganizationType, OrganizationTypeOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.OrganizationTypeID));
            CreateMap<Category, CategoryOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CategoryID));
            CreateMap<ClientProgram, ClientProgramOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));
            CreateMap<PrivateClientCategory, PrivateClientCategoryOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));
            CreateMap<BCKPersonnelTypes, BckPersonTypeOptionDto>()
                .ForMember(dest => dest.BCKPersonnelTypeId, opt => opt.MapFrom(src => src.BCKPersonnelTypeId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
                .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => src.CreatedDate))
                .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => src.ModifiedDate));

            CreateMap<BCKTypes, BCKTypeOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BCKTypeId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));

            CreateMap<BCKBusinessTypes, BCKBusinessTypeOptionDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.BCKBusinessTypeId))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Business))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Code));

            // Mapeamentos para novos DTOs
            CreateMap<CountrySAP, CountrySAPDto>();
            CreateMap<CountryStatesSAP, CountryStatesSAPDto>();
            CreateMap<ClientManagement, ClientManagementDto>();
            CreateMap<ClientManagementDto, ClientManagement>();
            CreateMap<ClientStatus, ClientStatusDto>();
            CreateMap<Category, CategoryDto>();
            CreateMap<ClientProgram, ClientProgramDto>();
            CreateMap<PrivateClientCategory, PrivateClientCategoryDto>();
            CreateMap<OrganizationType, OrganizationTypeDto>();
            CreateMap<ClientStatus, ClientStatusOptionDto>();
            CreateMap<BCKApprovalHistory, BCKApprovalHistoryDto>();

            CreateMap<BCK, BCKDto>()
                .ForPath(dest => dest.BCKType.Name, opt => opt.MapFrom(src => src.BCKType != null ? src.BCKType.Name : string.Empty));

            CreateMap<ClientContacts, ClientContactDto>()
                .ForMember(dest => dest.ContactTypeName, opt => opt.MapFrom(src => string.Empty)) // Será preenchido manualmente
                .ForMember(dest => dest.ContactTypeCode, opt => opt.MapFrom(src => string.Empty)); // Será preenchido manualmente

            // Mapeamento reverso: ClientContactDto para ClientContacts
            CreateMap<ClientContactDto, ClientContacts>()
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()); // Será definido pelo sistema

            // Mapeamento: BCKPerson para BCKPersonDto (para retorno)
            CreateMap<BCKPerson, BCKPersonDto>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Person != null ? src.Person.FirstName ?? string.Empty : string.Empty))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Person != null ? src.Person.LastName ?? string.Empty : string.Empty))
                .ForMember(dest => dest.MiddleName, opt => opt.MapFrom(src => src.Person != null ? src.Person.MiddleName : null))
                .ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.Person != null ? src.Person.DocumentNumber ?? string.Empty : string.Empty))
                .ForMember(dest => dest.DocumentTypeID, opt => opt.MapFrom(src => src.Person != null ? src.Person.DocumentTypeID : null))
                .ForMember(dest => dest.PersonnelTypeName, opt => opt.MapFrom(src => src.BCKPersonnelType != null ? src.BCKPersonnelType.Name : string.Empty))
                .ForMember(dest => dest.PersonnelTypeCode, opt => opt.MapFrom(src => src.BCKPersonnelType != null ? src.BCKPersonnelType.Code : string.Empty))
                .ForMember(dest => dest.Contacts, opt => opt.MapFrom(src => src.Person != null ? src.Person.PersonContacts : new List<PersonContacts>()));

            // Mapeamento: CreateBCKPersonDto para Person (para criação/atualização)
            CreateMap<CreateBCKPersonDto, Person>()
                .ForMember(dest => dest.PersonID, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ForMember(dest => dest.BCKPeople, opt => opt.Ignore())
                .ForMember(dest => dest.PersonContacts, opt => opt.Ignore());

            // Mapeamento: CreateBCKPersonDto para BCKPerson (para criação/atualização)
            CreateMap<CreateBCKPersonDto, BCKPerson>()
                .ForMember(dest => dest.BCKPersonID, opt => opt.Ignore())
                .ForMember(dest => dest.PersonID, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ForMember(dest => dest.Person, opt => opt.Ignore())
                .ForMember(dest => dest.Client, opt => opt.Ignore())
                .ForMember(dest => dest.BCKPersonnelType, opt => opt.Ignore())
                .ForMember(dest => dest.BCK, opt => opt.Ignore());

            // Mapeamento para criação de PersonContacts
            CreateMap<CreatePersonContactDto, PersonContacts>()
                .ForMember(dest => dest.PersonContactID, opt => opt.Ignore()) // Será gerado pelo banco
                .ForMember(dest => dest.PersonID, opt => opt.MapFrom(src => src.PersonID)) // Mapear PersonID
                .ForMember(dest => dest.ContactsTypeID, opt => opt.MapFrom(src => src.ContactsTypeID))
                .ForMember(dest => dest.ContactValue, opt => opt.MapFrom(src => src.ContactValue))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive)) // Usar valor do DTO
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.Person, opt => opt.Ignore()); // Ignorar navegação

            // Mapeamento: PersonContacts para PersonContactDto (para retorno)
            CreateMap<PersonContacts, PersonContactDto>();

            // Mapeamentos para ResponsiblePersonnel
            CreateMap<ClientResponsiblePersonnelDto, ClientResponsiblePersonnel>()
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()); // Será definido pelo sistema

            CreateMap<ClientResponsiblePersonnel, ClientResponsiblePersonnelDto>();

            // Mapeamento para criação de ResponsiblePersonnel
            CreateMap<CreateClientResponsiblePersonnelDto, ClientResponsiblePersonnel>()
                .ForMember(dest => dest.ClientResponsiblePersonnelID, opt => opt.Ignore()) // Será gerado pelo banco
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.Client, opt => opt.Ignore()) // Ignorar navegação
                .ForMember(dest => dest.ResponsibilityType, opt => opt.Ignore()); // Ignorar navegação

            // Mapeamentos para Contatos do ResponsiblePersonnel
            CreateMap<ClientResponsiblePersonnelContactsDto, ClientResponsiblePersonnelContacts>()
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()); // Será definido pelo sistema

            CreateMap<ClientResponsiblePersonnelContacts, ClientResponsiblePersonnelContactsDto>();

                       // Mapeamento para criação de cliente com dados básicos
            CreateMap<ClientBasicDataDto, ClientInfoDto>()
                .ForMember(dest => dest.ClientID, opt => opt.MapFrom(src => src.ClientID)) // Mapear ClientID quando disponível
                .ForMember(dest => dest.OrgID, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.OrgName, opt => opt.MapFrom(src => src.OrgName))
                .ForMember(dest => dest.EntityName, opt => opt.MapFrom(src => src.EntityName)) // Remover a lógica que força EntityName = OrgName
                .ForMember(dest => dest.TaxID, opt => opt.MapFrom(src => src.TaxID))
                .ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.DocumentNumber))
                .ForMember(dest => dest.PrimaryIndustry, opt => opt.MapFrom(src => src.PrimaryIndustry))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.EntityDesignation, opt => opt.MapFrom(src => src.EntityDesignation))
                .ForMember(dest => dest.DocumentTypeID, opt => opt.MapFrom(src => src.DocumentTypeID))
                // Valores padrão para novo cliente
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.IsOriginal, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()) // Será definido pelo sistema
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore()) // Será definido pelo sistema
                // Inicializar listas vazias
                .ForMember(dest => dest.Contacts, opt => opt.MapFrom(src => new List<ClientContactDto>()))
                .ForMember(dest => dest.BCKPeople, opt => opt.MapFrom(src => new List<BCKPersonDto>()))
                .ForMember(dest => dest.ResponsiblePersonnel, opt => opt.MapFrom(src => new List<ClientResponsiblePersonnelDto>()))
                // Campos que não são preenchidos no DTO básico
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .ForMember(dest => dest.City, opt => opt.Ignore())
                .ForMember(dest => dest.State, opt => opt.Ignore())
                .ForMember(dest => dest.StateName, opt => opt.Ignore())
                .ForMember(dest => dest.CountryID, opt => opt.Ignore())
                .ForMember(dest => dest.CountryName, opt => opt.Ignore())
                .ForMember(dest => dest.CountryPrefix, opt => opt.Ignore())
                .ForMember(dest => dest.PostalCode, opt => opt.Ignore())
                .ForMember(dest => dest.StatusID, opt => opt.Ignore())
                .ForMember(dest => dest.ClientStatus, opt => opt.Ignore())
                .ForMember(dest => dest.DGMFId, opt => opt.Ignore())
                .ForMember(dest => dest.LocalID, opt => opt.Ignore())
                .ForMember(dest => dest.GlobalID, opt => opt.Ignore())
                .ForMember(dest => dest.ChangedByUserID, opt => opt.Ignore())
                .ForMember(dest => dest.ChangedByUserName, opt => opt.Ignore())
                .ForMember(dest => dest.ChangedByUserEmail, opt => opt.Ignore())
                .ForMember(dest => dest.LastModifiedByUser, opt => opt.Ignore())
                // Campos computados
                .ForMember(dest => dest.SmartNetID, opt => opt.Ignore())
                .ForMember(dest => dest.JupiterID, opt => opt.Ignore())
                .ForMember(dest => dest.CompanyName, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore());

            // Mapeamento reverso: ClientInfoDto para ClientBasicDataDto (para retorno)
            CreateMap<ClientInfoDto, ClientBasicDataDto>()
                .ForMember(dest => dest.OrgName, opt => opt.MapFrom(src => src.OrgName))
                .ForMember(dest => dest.EntityName, opt => opt.MapFrom(src => src.EntityName))
                .ForMember(dest => dest.TaxID, opt => opt.MapFrom(src => src.TaxID))
                .ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.DocumentNumber))
                .ForMember(dest => dest.PrimaryIndustry, opt => opt.MapFrom(src => src.PrimaryIndustry))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.EntityDesignation, opt => opt.MapFrom(src => src.EntityDesignation))
                .ForMember(dest => dest.DocumentTypeID, opt => opt.MapFrom(src => src.DocumentTypeID))
                .ForMember(dest => dest.ClientStatus, opt => opt.MapFrom(src => MapClientStatusToEnum(src.ClientStatus)));

            // Mapeamento direto: ClientInfo (entidade) para ClientBasicDataDto
            CreateMap<ClientInfo, ClientBasicDataDto>()
                .ForMember(dest => dest.ClientID, opt => opt.MapFrom(src => src.ClientID))
                .ForMember(dest => dest.OrgName, opt => opt.MapFrom(src => src.OrgName))
                .ForMember(dest => dest.EntityName, opt => opt.MapFrom(src => src.EntityName))
                .ForMember(dest => dest.TaxID, opt => opt.MapFrom(src => src.TaxID))
                .ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.DocumentNumber))
                .ForMember(dest => dest.PrimaryIndustry, opt => opt.MapFrom(src => src.PrimaryIndustry))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.EntityDesignation, opt => opt.MapFrom(src => src.EntityDesignation))
                .ForMember(dest => dest.DocumentTypeID, opt => opt.MapFrom(src => src.DocumentTypeID))
                .ForMember(dest => dest.ClientStatus, opt => opt.MapFrom(src => MapClientStatusToEnum(src.Status)));

            CreateMap<FaixasCEP, FaixasCEPDto>();

            CreateMap<LogFaixaCEP, LogFaixaCEPDto>();
            CreateMap<LogFaixaCEPDto, LogFaixaCEP>();


            // ===== MAPEAMENTOS PARA ALLSTEPSDATA =====
            // Removidos - os DTOs são construídos manualmente no ClientService
        }

        /// <summary>
        /// Determina o tipo de documento baseado no formato do TaxID
        /// </summary>
        private static string DetermineDocumentType(string taxId)
        {
            if (string.IsNullOrEmpty(taxId))
                return string.Empty;

            var numbers = Regex.Replace(taxId, @"\D", "");

            return numbers.Length switch
            {
                11 => "CPF",
                14 => "CNPJ",
                _ => string.Empty
            };
        }

        /// <summary>
        /// Mapeia qualquer objeto com propriedade Code para ClientStatusEnum
        /// </summary>
        private static ClientStatusEnum? MapClientStatusToEnum<T>(T? status) where T : class
        {
            if (status == null)
                return null;

            // Usar reflection para acessar a propriedade Code
            var codeProperty = typeof(T).GetProperty("Code");
            if (codeProperty == null)
                return null;

            var code = codeProperty.GetValue(status) as string;
            if (string.IsNullOrEmpty(code))
                return null;

            return code.ToUpper() switch
            {
                "DRAFT" => ClientStatusEnum.Draft,
                "PENDENTE_CENTRAL_CADASTRO" => ClientStatusEnum.PendingCentralCadastro,
                "EM_ANALISE" => ClientStatusEnum.EmAnalise,
                "VALIDADO" => ClientStatusEnum.ValidadoCentralCadastro,
                "CADASTRADO" => ClientStatusEnum.Cadastrado,
                "ANALISE_RISCO" => ClientStatusEnum.AnaliseDeRisco,
                "FINALIZADO" => ClientStatusEnum.Finalizado,
                "DESCARTADO" => ClientStatusEnum.Descartado,
                _ => null
            };
        }
    }
}