using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Extensions;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace DataEntry.Client.Domain.Services
{
    public class ClientDomainService(
        IClientRepository clientRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<ClientInfo>(clientRepository, unitOfWork), IClientDomainService
    {
        private readonly IClientRepository _clientRepository = clientRepository ?? throw new ArgumentNullException(nameof(clientRepository));

        public async Task<(IEnumerable<ClientInfo> Clients, int TotalCount)> SearchClientsAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            int? statusID = null,
            string? address = null,
            int page = 1,
            int pageSize = 50)
        {
            // Chama método específico do repository
            var (clients, totalCount) = await _clientRepository.SearchClientsAsync(orgRegNumber, taxID, companyName, statusID, address, page, pageSize);

            // Aplicar regras de domínio se necessário
            //c.OrgIsAtiva == true && tem org que não esta ativa mas está faturando por enquanto vamos deixar sem esse filtro
            //var validClients = clients.Where(c => !string.IsNullOrEmpty(c.TaxID) && c.IsOriginal);
            var validClients = clients.Where(c => !string.IsNullOrEmpty(c.TaxID));

            return (validClients, totalCount);
        }

        public async Task<(IEnumerable<ClientInfo> Clients, int TotalCount)> SearchAllClientsNoRulesAsync(
            string? orgRegNumber = null,
            string? taxID = null,
            string? companyName = null,
            string? entityName = null,
            int? statusID = null,
            string? address = null,
           int? userID = null)
        {
            // Chama método específico do repository
            var (clients, totalCount) = await _clientRepository.SearchAllClientsNoRulesAsync(orgRegNumber, taxID, companyName, entityName, statusID, address, userID);

            return (clients, totalCount);
        }

        public async Task InsertClientAsync(ClientInfo client)
        {
            await AddAsync(client);
        }

        public async Task UpdateClientAsync(ClientInfo client)
        {
            await UpdateAsync(client);
        }

        public async Task<ClientInfo> GetClientByIdAsync(int id)
        {
            return await _clientRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ClientInfo>> GetClientsByResponsibleUserAsync(int userId)
        {
            // Chama o repository para buscar clientes responsáveis pelo usuário
            return await _clientRepository.GetClientsByResponsibleUserAsync(userId);
        }

        /// <summary>
        /// Busca clientes com dados completos incluindo tipos de contato
        /// </summary>
        public async Task<IEnumerable<ClientInfo>> GetClientsByResponsibleUserWithContactTypesAsync(int userId)
        {
            // Chama o repository para buscar clientes com joins de tipos de contato
            return await _clientRepository.GetClientsByResponsibleUserWithContactTypesAsync(userId);
        }

        /// <summary>
        /// Busca clientes responsáveis com informações sobre quem modificou
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetResponsibleClientsWithChangeInfoAsync(int userId)
        {
            // Chama o repository para buscar clientes responsáveis com informações de mudança
            return await _clientRepository.GetResponsibleClientsWithChangeInfoAsync(userId);
        }



        /// <summary>
        /// Busca clientes com informações de mudança baseado na função do usuário
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserFunctionAsync(int userId, string userFunction)
        {
            // Chama o repository para buscar clientes baseado na função do usuário
            return await _clientRepository.GetClientsWithChangesByUserFunctionAsync(userId, userFunction);
        }

        /// <summary>
        /// Busca clientes com informações de mudança baseado no perfil do usuário
        /// </summary>
        public async Task<IEnumerable<ClientInfoDto>> GetClientsWithChangesByUserProfileAsync(int userId, string userProfile)
        {
            // Chama o repository para buscar clientes baseado no perfil do usuário
            return await _clientRepository.GetClientsWithChangesByUserProfileAsync(userId, userProfile);
        }

        /// <summary>
        /// Obtém os dados básicos de um cliente para o step de dados básicos
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados básicos do cliente</returns>
        public async Task<ClientInfo?> GetBasicDataAsync(int clientId)
        {
            // Chama o repository para buscar o cliente pelo ID com todos os relacionamentos
            return await _clientRepository.GetByIdWithRelationsAsync(clientId);
        }

        /// <summary>
        /// Atualiza apenas os dados básicos de um cliente usando Entity Framework
        /// </summary>
        public async Task UpdateBasicDataPartialAsync(int clientId, ClientBasicDataDto basicData, int currentUserId)
        {
            await _clientRepository.UpdateBasicDataPartialAsync(clientId, basicData, currentUserId);
        }

        /// <summary>
        /// Atualiza o status de um cliente
        /// </summary>
        public async Task UpdateClientStatusAsync(int clientId, int newStatusId, int? userId = null)
        {
            // Chama o repository para atualizar o status
            await _clientRepository.UpdateClientStatusAsync(clientId, newStatusId, userId);
        }

        /// <summary>
        /// Atualiza o status de um cliente e salvo o usuário da central de cadastro que vai ficar responsável
        /// </summary>
        public async Task UpdateClientStatusRegistrationCentralUserAsync(int clientId, int newStatusId, int registrationCentralUserId, bool blockReplaceIfExists = false)
        {
            // Chama o repository para atualizar o status
            await _clientRepository.UpdateClientStatusRegistrationCentralUserAsync(clientId, newStatusId, registrationCentralUserId, blockReplaceIfExists);
        }

        public async Task<ClientInfo?> GetByIdWithRelationsAsync(int id)
        {
            return await _clientRepository.GetByIdWithRelationsAsync(id);
        }

        public async Task<IEnumerable<ClientInfo>> GetAllWithRelationship(bool withLegacy = true)
        {
            return await _clientRepository.GetAllWithRelationship(withLegacy);
        }

        public async Task<IEnumerable<ClientInfo>> GetAllDrafts(string taxid)
        {
            return await _clientRepository.GetAllDrafts(taxid);
        }

        /// <summary>
        /// Atribui usuário da central de cadastro que vai ficar responsável
        /// </summary>
        public async Task AssignUserToClientAsync(int clientId, int registrationCentralUserId, int newStatusId)
        {
            // Chama o repository para atualizar o status e o usuário
            await _clientRepository.AssignUserToClientAsync(clientId, registrationCentralUserId, newStatusId);
        }

        public async Task<IEnumerable<ClientManageDto>> GetClientManageList(string? executiveUserEmail)
        {
            return await _clientRepository.GetClientManageList(executiveUserEmail);
        }

        public async Task<IEnumerable<ClientSearchResultDto>> SearchAllClientsWithoutRulesAsync(string? orgRegNumber, string? taxID, string? companyName, string? entityName, int? statusID, string? address, int? userID, int? pageNumber, int? pageSize)
        {
            return await _clientRepository.SearchAllClientsWithoutRulesAsync(orgRegNumber, taxID, companyName, entityName, statusID, address, userID, pageNumber, pageSize);
        }

        public async Task<int> RegisterInCVECount(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.RegisterInCVECount(startDate, endDate);
        }

        public async Task<int> EditInCVECount(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.EditInCVECount(startDate, endDate);
        }

        public async Task<IEnumerable<MonthlyClientActivityDto>> GetMonthlyClientActivities(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.GetMonthlyClientActivities(startDate, endDate);
        }

        public async Task<IEnumerable<ClientStatusReportDto>> GetClientStatusReport(DateTime? startDate, DateTime? endDate)
        {

            return await _clientRepository.GetClientStatusReport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientFinishedRangeDto>> GetClientFinishedRange(DateTime? startDate, DateTime? endDate)
        {

            return await _clientRepository.GetClientFinishedRange(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> RegisterInCVECountExport(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.RegisterInCVECountExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> EditInCVECountExport(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.EditInCVECountExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusReportExport(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.GetClientStatusReportExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientFinishedRangeExport(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.GetClientFinishedRangeExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientFinishedRangeDto>> GetClientStatusRange(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.GetClientStatusRange(startDate, endDate);
        }

        public async Task<IEnumerable<ClientChartReportExportDto>> GetClientStatusRangeExport(DateTime? startDate, DateTime? endDate)
        {
            return await _clientRepository.GetClientStatusRangeExport(startDate, endDate);
        }

        public async Task<IEnumerable<ClientDashboardByCCDto>> ClientDashboardByCC()
        {
            return await _clientRepository.ClientDashboardByCC();
        }
    }
}