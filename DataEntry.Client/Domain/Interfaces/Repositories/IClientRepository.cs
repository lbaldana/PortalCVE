using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface do repositório de clientes
    /// </summary>
    /// 
    public interface IClientRepository : IRepository<ClientInfo>
    {
        Task<(IEnumerable<ClientInfo> Clients, int TotalCount)> SearchClientsAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            int? statusID = null,
            string? address = null,
            int page = 1,
            int pageSize = 50);

        Task<(IEnumerable<ClientInfo> Clients, int TotalCount)> SearchAllClientsNoRulesAsync(
          string? orgRegNumber = null,
          string? taxID = null,
          string? companyName = null,
          string? entityName = null,
          int? statusID = null,
          string? address = null,
          int? userID = null);

        Task<IEnumerable<int>> GetClientsWithPendingDataAsync();
        
        /// <summary>
        /// Busca clientes pelos quais o usuário é responsável
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de clientes responsáveis pelo usuário</returns>
        Task<IEnumerable<ClientInfo>> GetClientsByResponsibleUserAsync(int userId);

        /// <summary>
        /// Carrega os tipos de contato para preencher os DTOs
        /// </summary>
        /// <param name="contactTypeIds">IDs dos tipos de contato</param>
        /// <returns>Dicionário com os tipos de contato</returns>
        Task<Dictionary<int, ContactTypeInfo>> GetContactTypesAsync(IEnumerable<int> contactTypeIds);

        /// <summary>
        /// Busca clientes com dados completos incluindo tipos de contato via joins manuais
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de clientes com tipos de contato</returns>
        Task<IEnumerable<ClientInfo>> GetClientsByResponsibleUserWithContactTypesAsync(int userId);

        /// <summary>
        /// Busca a versão original de um cliente pelo OrgID
        /// </summary>
        /// <param name="orgId">ID da organização</param>
        /// <returns>Cliente original ou null se não encontrado</returns>
        Task<ClientInfo?> GetOriginalClientAsync(int orgId);

        /// <summary>
        /// Busca informações sobre quem modificou o cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Informações sobre a modificação ou null se não encontrado</returns>
        Task<ClientChangeInfoDto?> GetClientChangeInfoAsync(int clientId);

        /// <summary>
        /// Busca clientes responsáveis com informações sobre quem modificou
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de clientes responsáveis com informações de mudança</returns>
        Task<IEnumerable<ClientInfoDto>> GetResponsibleClientsWithChangeInfoAsync(int userId);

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
        /// <param name="userProfile">Perfil do usuário</param>
        /// <returns>Lista de clientes baseada na função do usuário</returns>
        Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserProfileAsync(int userId, string userProfile);

        /// <summary>
        /// Busca entidades filhas de um cliente específico
        /// </summary>
        Task<IEnumerable<ClientInfo>> GetChildEntitiesAsync(int parentClientID);

        /// <summary>
        /// Busca cliente por ID incluindo todos os relacionamentos necessários
        /// </summary>
        Task<ClientInfo?> GetByIdWithRelationsAsync(int id);

        /// <summary>
        /// Atualiza apenas os dados básicos de um cliente usando Entity Framework
        /// </summary>
        Task UpdateBasicDataPartialAsync(int clientId, ClientBasicDataDto basicData, int currentUserId);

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
        ///  <param name="registrationCentralUserId">ID do usuário que alterou o status</param>
        /// <returns>Task</returns>
        Task UpdateClientStatusRegistrationCentralUserAsync(int clientId, int newStatusId, int registrationCentralUserId, bool blockReplaceIfExists);

        /// <summary>
        /// Busca cliente por OrgID onde IsActive = true
        /// </summary>
        /// <param name="orgId">ID da organização</param>
        /// <returns>Cliente ativo ou null se não encontrado</returns>
        Task<ClientInfo?> GetByOrgIDAsync(int orgId);
        Task<IEnumerable<ClientInfo>> GetAllWithRelationship(bool withLegacy = true);
        Task<IEnumerable<ClientInfo>> GetAllDrafts(string taxid);

        /// <summary>
        /// Atribui usuário da central de cadastro que vai ficar responsável
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="registrationCentralUserId"></param>
        /// <param name="newStatusId"></param>
        /// <returns></returns>
        Task AssignUserToClientAsync(int clientId, int registrationCentralUserId, int newStatusId);
        Task<IEnumerable<ClientManageDto>> GetClientManageList(string? executiveUserEmail);
        Task<IEnumerable<ClientSearchResultDto>> SearchAllClientsWithoutRulesAsync(string? orgRegNumber, string? taxID, string? companyName, string? entityName, int? statusID, string? address, int? userID, int? pageNumber, int? pageSize);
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
    }
}
