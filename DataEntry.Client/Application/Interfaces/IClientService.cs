using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.DTOs.DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Application.Interfaces
{
    /// <summary>
    /// Interface do serviço de aplicação para clientes
    /// </summary>
    public interface IClientService : IGenericApplicationService<ClientInfoDto>
    {
        Task<IEnumerable<ClientInfoDto>> SearchClientsAsync(
             string? orgRegNumber = null,
             string? taxID = null,
             string? companyName = null,
             int? statusID = null,
             string? address = null);

        Task<IEnumerable<ClientInfoDto>> SearchAllClientsNoRulesAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            string? entityName = null,
            int? statusID = null,
            string? address = null,
            int? userID = null);


        Task<IEnumerable<ClientSearchResultDto>> SearchAllClientsWithoutRulesAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            string? entityName = null,
            int? statusID = null,
            string? address = null,
            int? userID = null,
            int? pageNumber = 0,
            int? pageSize = 100);

        /// <summary>
        /// TESTE - Insere um cliente para testar auditoria
        /// </summary>
        /// <returns>Informações do cliente inserido</returns>
        Task<(int ClientId, string Message)> InsertClientAsync();

        /// <summary>
        /// TESTE - Atualiza um cliente para testar auditoria
        /// </summary>
        /// <param name="id">ID do cliente a ser atualizado</param>
        /// <returns>Informações do cliente atualizado</returns>
        Task<(int ClientId, string Message)> UpdateClientAsync(int id);

        /// <summary>
        /// Busca todas as opções de localização ativas
        /// </summary>
        /// <returns>Lista de opções de localização</returns>
        Task<IEnumerable<LocalizationOptionDto>> GetLocalizationOptionsAsync();

        /// <summary>
        /// Busca opções de tipos de organização para dropdown
        /// </summary>
        /// <returns>Lista de opções de tipos de organização</returns>
        Task<IEnumerable<OrganizationTypeOptionDto>> GetOrganizationTypeOptionsAsync();

        /// <summary>
        /// Busca opções de categorias para dropdown
        /// </summary>
        /// <returns>Lista de opções de categorias</returns>
        Task<IEnumerable<CategoryOptionDto>> GetCategoryOptionsAsync();

        /// <summary>
        /// Busca opções de programas de cliente para dropdown
        /// </summary>
        /// <returns>Lista de opções de programas de cliente</returns>
        Task<IEnumerable<ClientProgramOptionDto>> GetClientProgramOptionsAsync();

        /// <summary>
        /// Busca opções de categorias de cliente privado para dropdown
        /// </summary>
        /// <returns>Lista de opções de categorias de cliente privado</returns>
        Task<IEnumerable<PrivateClientCategoryOptionDto>> GetPrivateClientCategoryOptionsAsync();

        /// <summary>
        /// Busca opções de tipos de pessoa para dropdown
        /// </summary>
        /// <returns>Lista de opções de tipos de pessoa</returns>
        Task<IEnumerable<BckPersonTypeOptionDto>> GetBckPersonTypeOptionsAsync();

        /// <summary>
        /// Busca opções de tipos de BCK para dropdown
        /// </summary>
        /// <returns>Lista de opções de tipos de BCK</returns>
        Task<IEnumerable<BCKTypeOptionDto>> GetBCKTypeOptionsAsync();

        /// <summary>
        /// Busca opções de tipos Business de BCK para dropdown
        /// </summary>
        /// <returns>Lista de opções de tipos de Business de BCK</returns>
        Task<IEnumerable<BCKBusinessTypeOptionDto>> GetBCKBusinessTypeOptionsAsync();

        /// <summary>
        /// Busca opções de tipos de responsabilidade para dropdown
        /// </summary>
        /// <returns>Lista de opções de tipos de responsabilidade</returns>
        Task<IEnumerable<ResponsibilityTypeDto>> GetResponsibilityTypeOptionsAsync();

        /// <summary>
        /// Busca clientes pelos quais o usuário é responsável
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de clientes responsáveis pelo usuário</returns>
        Task<IEnumerable<ClientInfoDto>> GetClientsByResponsibleUserAsync(int userId);

        /// <summary>
        /// Busca clientes com dados completos incluindo tipos de contato
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de clientes com tipos de contato</returns>
        Task<IEnumerable<ClientInfoDto>> GetClientsByResponsibleUserWithContactTypesAsync(int userId);

        /// <summary>
        /// Obtém as diferenças entre a versão editada e a versão original de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Diferenças entre as versões</returns>
        Task<ClientChangesDto?> GetClientChangesAsync(int clientId);

        /// <summary>
        /// Busca clientes com informações de mudança baseado na função do usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="userFunction">Função do usuário</param>
        /// <returns>Lista de clientes baseada na função do usuário</returns>
        Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserFunctionAsync(int userId, string userFunction);

        /// <summary>
        /// Busca clientes com informações de mudança baseado no perfil do usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <param name="userProfile">Função do usuário</param>
        /// <returns>Lista de clientes baseada no perfil do usuário</returns>
        Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserProfileAsync(int userId, string userProfile);

        /// <summary>
        /// Salva um rascunho do cliente com dados básicos e tabelas auxiliares
        /// </summary>
        /// <param name="draftData">Dados do rascunho do cliente</param>
        /// <param name="currentUserId">ID do usuário atual criando o rascunho</param>
        /// <returns>Cliente salvo com ID gerado</returns>
        Task<ClientInfoDto> SaveClientDraftAsync(ClientInfoDto draftData, int currentUserId);

        /// <summary>
        /// Cria um novo cliente com dados básicos essenciais
        /// </summary>
        /// <param name="basicData">Dados básicos do cliente</param>
        /// <param name="currentUserId">ID do usuário atual criando o cliente</param>
        /// <returns>Cliente criado com dados básicos e status</returns>
        Task<ClientBasicDataDto> CreateClientWithBasicDataAsync(ClientBasicDataDto basicData, int currentUserId);

        /// <summary>
        /// Atualiza dados básicos de um cliente existente
        /// </summary>
        /// <param name="clientId">ID do cliente a ser atualizado</param>
        /// <param name="basicData">Dados básicos atualizados</param>
        /// <param name="currentUserId">ID do usuário atual realizando a atualização</param>
        /// <returns>Cliente atualizado</returns>
        Task<ClientInfoDto> UpdateClientBasicDataAsync(int clientId, ClientBasicDataDto basicData, int currentUserId);

        /// <summary>
        /// Obtém os dados básicos de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados básicos do cliente</returns>
        Task<ClientBasicDataDto?> GetBasicDataAsync(int clientId);

        /// <summary>
        /// Obtém TODOS os dados dos steps de uma vez para um cliente
        /// Usado para Central de Cadastro editar clientes parcialmente criados
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados consolidados de todos os steps do cliente</returns>
        Task<AllStepsDataDto?> GetAllStepsDataAsync(int clientId);

        /// <summary>
        /// Busca contatos de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de contatos do cliente</returns>
        Task<IEnumerable<ClientContactDto>> GetClientContactsAsync(int clientId);

        /// <summary>
        /// Salva um contato para um cliente
        /// </summary>
        /// <param name="contactDto">Dados do contato</param>
        /// <returns>Contato salvo</returns>
        Task<ClientContactDto> SaveClientContactAsync(ClientContactDto contactDto);

        /// <summary>
        /// Atualiza um contato existente de um cliente
        /// </summary>
        /// <param name="contactDto">Dados atualizados do contato</param>
        /// <returns>Contato atualizado</returns>
        Task<ClientContactDto> UpdateClientContactAsync(ClientContactDto contactDto);

        /// <summary>
        /// Remove um contato de um cliente
        /// </summary>
        /// <param name="contactId">ID do contato</param>
        /// <returns>Task</returns>
        Task DeleteClientContactAsync(int contactId);

        /// <summary>
        /// Busca executivos de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos do cliente</returns>
        Task<IEnumerable<BCKPersonDto>> GetClientExecutivesAsync(int clientId);

        /// <summary>
        /// Salva um executivo para um cliente
        /// </summary>
        /// <param name="executiveDto">Dados do executivo</param>
        /// <returns>Executivo salvo</returns>
        Task<BCKPersonDto> SaveClientExecutiveAsync(CreateBCKPersonDto executiveDto);

        /// <summary>
        /// Atualiza um executivo existente de um cliente
        /// </summary>
        /// <param name="executiveDto">Dados atualizados do executivo</param>
        /// <returns>Executivo atualizado</returns>
        Task<BCKPersonDto> UpdateClientExecutiveAsync(BCKPersonDto executiveDto);

        /// <summary>
        /// Desativa um executivo de um cliente
        /// </summary>
        /// <param name="executiveId">ID do executivo</param>
        /// <returns>Task</returns>
        Task DeactivateBCKPersonAsync(int executiveId);

        /// <summary>
        /// Atualiza o status de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="newStatusId">ID do novo status</param>
        /// <returns>Task</returns>
        Task UpdateClientStatusAsync(int clientId, int newStatusId, int? userId = null);

        /// <summary>
        /// Atualiza o status de um cliente e salvo o usuário da central de cadastro que vai ficar responsável
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="newStatusId">ID do novo status</param>
        /// /// <param name="registrationCentralUserId">ID do usuário que realizou a alteração</param>
        /// <returns>Task</returns>
        Task UpdateClientStatusRegistrationCentralUserAsync(int clientId, int newStatusId, int registrationCentralUserId, bool blockReplaceIfNotExists);

        /// <summary>
        /// Salva dados de Background Check e informações gerais do cliente
        /// </summary>
        /// <param name="backgroundCheckData">Dados de Background Check</param>
        /// <returns>Dados salvos</returns>
        Task<BackgroundCheckStepDataDto> SaveBackgroundCheckDataAsync(BackgroundCheckStepDataDto backgroundCheckData);

        /// <summary>
        /// Obtém dados de Background Check para um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados de Background Check</returns>
        Task<BackgroundCheckStepDataDto?> GetBackgroundCheckDataAsync(int clientId);

        /// <summary>
        /// Busca pessoas responsáveis por cliente com informações completas do usuário
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        Task<IEnumerable<ClientResponsiblePersonnelWithUserDto>> GetClientResponsiblePersonnelAsync(int clientId);

        /// <summary>
        /// Busca tipos de responsabilidade ativos
        /// </summary>
        /// <returns>Lista de tipos de responsabilidade ativos</returns>
        Task<IEnumerable<ResponsibilityTypeDto>> GetResponsibilityTypesAsync();

        /// <summary>
        /// Busca usuários ativos para dropdown
        /// </summary>
        /// <returns>Lista de usuários ativos</returns>
        Task<IEnumerable<ActiveUserDto>> GetActiveUsersAsync();

        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        /// <param name="createDto">Dados para criar a pessoa responsável</param>
        /// <returns>Pessoa responsável criada</returns>
        Task<ClientResponsiblePersonnelWithUserDto> AddClientResponsiblePersonnelAsync(CreateClientResponsiblePersonnelDto createDto);

        /// <summary>
        /// Atualiza uma pessoa responsável existente
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <param name="updateDto">Dados para atualizar</param>
        /// <returns>Pessoa responsável atualizada</returns>
        Task<ClientResponsiblePersonnelDto> UpdateClientResponsiblePersonnelAsync(int responsiblePersonnelId, CreateClientResponsiblePersonnelDto updateDto);

        /// <summary>
        /// Remove uma pessoa responsável
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>True se removido com sucesso</returns>
        Task<bool> RemoveClientResponsiblePersonnelAsync(int responsiblePersonnelId);

        /// <summary>
        /// Busca todas as opções de status de cliente ativas
        /// </summary>
        /// <returns>Lista de opções de status de cliente</returns>
        Task<IEnumerable<ClientStatusOptionDto>> GetClientStatusOptionsAsync();
        Task<ClientInfoDto?> GetByIdWithRelationsAsync(int id);
        Task<IEnumerable<ClientInfoDto>> GetAllWithRelationship(bool withLegacy = true);
        Task<IEnumerable<ClientInfoDto>> GetAllDrafts(string taxid);

        /// <summary>
        /// Responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Responsável da Central de Cadastro pelo Cliente</returns>
        Task<ClientResponsiblePersonnelWithUserDto> GetRegistrationCenterUserAsync(int clientId);

        /// <summary>
        /// Atribui usuário da central de cadastro que vai ficar responsável
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="registrationCentralUserId"></param>
        /// <param name="newStatus"></param>
        /// <returns></returns>
        Task AssignUserToClientAsync(int clientId, int registrationCentralUserId, int newStatus);
        Task<IEnumerable<ClientManageDto>> GetClientManageList(string? executiveUserEmail);
        Task<int> RegisterInCVECount(DateTime? startDate, DateTime? endDate);
        Task<int> EditInCVECount(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<MonthlyClientActivityDto>> GetMonthlyClientActivities(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientStatusReportDto>> GetClientStatusReport(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientFinishedRangeDto>> GetClientFinishedRange(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientChartReportExportDto>> RegisterInCVECountExport(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientChartReportExportDto>> EditInCVECountExport(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusReportExport(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientChartReportExportDto>> GetClientFinishedRangeExport(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientFinishedRangeDto>> GetClientStatusRange(DateTime? startDate, DateTime? endDate);
        Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusRangeExport(DateTime? startDate, DateTime? endDate);

        Task<IEnumerable<ClientDashboardByCCDto>> ClientDashboardByCC();
        Task<IEnumerable<BCKMigrados>> GetBCKMigradosAsync(int id, string documentNumber);
        Task<BCKDto> GetCurrentBCKAsync(int clientId);
        Task FinalizeBCKAsync(FinalizeBckRequestDto dto, int userID);
    }
}
