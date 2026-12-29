using System.Text.Json;
using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Enums;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Integration.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using DataEntry.Shared.Common.Extensions;

namespace DataEntry.Integration.Domain.Services
{
    /// <summary>
    /// Serviço de domínio para controle de integrações
    /// Implementa regras de negócio para workflow de aprovação
    /// </summary>
    public class IntegrationDomainService(
        IIntegrationControlRepository integrationControlRepo,
        IIntegrationEntityTypeRepository entityTypeRepo,
        IIntegrationEventRepository eventRepo,
        IIntegrationStatusRepository statusRepo,
        IUnitOfWork unitOfWork,
        IDataEntryLogger<IntegrationDomainService> logger) : GenericDomainService<IntegrationControl>(integrationControlRepo, unitOfWork), IIntegrationDomainService
    {
        private readonly IIntegrationControlRepository _integrationControlRepo = integrationControlRepo;
        private readonly IIntegrationEntityTypeRepository _entityTypeRepo = entityTypeRepo;
        private readonly IIntegrationEventRepository _eventRepo = eventRepo;
        private readonly IIntegrationStatusRepository _statusRepo = statusRepo;
        private readonly IDataEntryLogger<IntegrationDomainService> _logger = logger;

        public async Task<IntegrationControl> CreateEntityRequestAsync(
            int entityTypeID, 
            string entityName, 
            int eventID, 
            object proposedData, 
            string requestedByUserName, 
            string? businessJustification = null,
            int clientId = 0,
            bool? isUrgentBilling = false,
            string? GMDM_ID = null

            )
        {
            try
            {

                //Se for o primeiro integration control e ja tiver GMDMID então o tipo tem que ser 8


                _logger.LogBoundedContextEvent("Integration", "CREATE_ENTITY_REQUEST", 
                    new { EntityType = entityTypeID, EntityName = entityName, UserName = requestedByUserName });

                // Validações
                if (!await CanIntegrateEntityAsync(entityTypeID))
                {
                    throw new InvalidOperationException($"Entidade {entityTypeID} não pode ser integrada");
                }

                var eventId = await GetEventIdAsync(eventID);
                var pendingStatusId = (int)IntegrationStatusEnum.Pending;

                // Criar controle de integração
                var integrationControl = new IntegrationControl
                {
                    EntityTypeID = entityTypeID,
                    EntityName = entityName,
                    SourceEntityID = clientId, // Novo - ainda não tem ID
                    IntegrationSequence = 1, // Primeiro na sequência
                    IntegrationTypeID = (isUrgentBilling.HasValue == false || isUrgentBilling.Value == false) ? (int)IntegrationTypeEnum.RPA : (int)IntegrationTypeEnum.SmartNet, // Usar DRM como padrão para workflow manual
                    IntegrationEventID = eventId,
                    
                    SendStatusID = pendingStatusId,
                    SendStatusDate = DateTimeExtensions.GetBrazilianTime(),
                    SendStatusMessage = $"Solicitação criada pelo usuário {requestedByUserName}",
                    
                    Data = JsonSerializer.Serialize(new {
                        ProposedData = proposedData,
                        RequestedBy = requestedByUserName,
                        RequestedAt = DateTimeExtensions.GetBrazilianTime(),
                        BusinessJustification = businessJustification ?? "Criação de nova entidade"
                    }),
                    
                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                };

                var result = await _integrationControlRepo.CreateWithGMDMIDAsync(integrationControl,GMDM_ID);
                
                // IMPORTANTE: Salvar para gerar o ID
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogBusinessEvent("INTEGRATION_CONTROL_CREATED", 
                    new { IntegrationControlId = result.IntegrationControlID, EntityType = entityTypeID });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar solicitação de integração", 
                    new { EntityType = entityTypeID, EntityName = entityName });
                throw;
            }
        }



        public async Task<IntegrationControl> CreateEntityBCKRequestAsync(
            int entityTypeID,
            string entityName,
            int eventID,
            object proposedData,
            string requestedByUserName,
            string? businessJustification = null,
            int clientId = 0)
        {
            try
            {
                _logger.LogBoundedContextEvent("Integration", "CREATE_ENTITY_REQUEST",
                    new { EntityType = entityTypeID, EntityName = entityName, UserName = requestedByUserName });

                // Validações
                if (!await CanIntegrateEntityAsync(entityTypeID))
                {
                    throw new InvalidOperationException($"Entidade {entityTypeID} não pode ser integrada");
                }

                var eventId = await GetEventIdAsync(eventID);
                var pendingStatusId = (int)IntegrationStatusEnum.Pending;

                // Criar controle de integração
                var integrationControl = new IntegrationControl
                {
                    EntityTypeID = entityTypeID,
                    EntityName = entityName,
                    SourceEntityID = clientId, // Novo - ainda não tem ID
                    IntegrationSequence = 1, // Primeiro na sequência
                    IntegrationTypeID = (int)IntegrationTypeEnum.BCK, // Usar DRM como padrão para workflow manual
                    IntegrationEventID = eventId,

                    SendStatusID = pendingStatusId,
                    SendStatusDate = DateTimeExtensions.GetBrazilianTime(),
                    SendStatusMessage = $"Solicitação criada pelo usuário {requestedByUserName}",

                    Data = JsonSerializer.Serialize(new
                    {
                        ProposedData = proposedData,
                        RequestedBy = requestedByUserName,
                        RequestedAt = DateTimeExtensions.GetBrazilianTime(),
                        BusinessJustification = businessJustification ?? "Criação de nova entidade"
                    }),

                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                };

                var result = await _integrationControlRepo.AddAsync(integrationControl);

                // IMPORTANTE: Salvar para gerar o ID
                await _unitOfWork.SaveChangesAsync();

                _logger.LogBusinessEvent("INTEGRATION_CONTROL_CREATED",
                    new { IntegrationControlId = result.IntegrationControlID, EntityType = entityTypeID });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar solicitação de integração",
                    new { EntityType = entityTypeID, EntityName = entityName });
                throw;
            }
        }

        public async Task<IntegrationControl> UpdateEntityRequestAsync(
            int entityTypeID, 
            int sourceEntityId, 
            string entityName, 
            int eventID, 
            object currentData, 
            object proposedData, 
            string requestedByUserName, 
            string? businessJustification = null)
        {
            try
            {
                _logger.LogBoundedContextEvent("Integration", "UPDATE_ENTITY_REQUEST", 
                    new { EntityType = entityTypeID, SourceEntityId = sourceEntityId, UserName = requestedByUserName });

                var eventId = await GetEventIdAsync(eventID);
                var pendingStatusId = (int)IntegrationStatusEnum.Pending;
                var nextSequence = await _integrationControlRepo.GetNextSequenceAsync(entityTypeID, sourceEntityId);

                var integrationControl = new IntegrationControl
                {
                    EntityTypeID = entityTypeID,
                    EntityName = entityName,
                    SourceEntityID = sourceEntityId,
                    IntegrationSequence = nextSequence,
                    IntegrationTypeID = (int)IntegrationTypeEnum.DRM, // Usar DRM como padrão para workflow manual
                    IntegrationEventID = eventId,
                    
                    SendStatusID = pendingStatusId,
                    SendStatusDate = DateTimeExtensions.GetBrazilianTime(),
                    SendStatusMessage = $"Atualização solicitada pelo usuário {requestedByUserName}",
                    
                    Data = JsonSerializer.Serialize(new {
                        CurrentData = currentData,
                        ProposedData = proposedData,
                        RequestedBy = requestedByUserName,
                        RequestedAt = DateTimeExtensions.GetBrazilianTime(),
                        BusinessJustification = businessJustification ?? "Atualização de entidade existente"
                    }),
                    
                    CreatedDate = DateTimeExtensions.GetBrazilianTime(),
                    ModifiedDate = DateTimeExtensions.GetBrazilianTime()
                };

                var result = await _integrationControlRepo.AddAsync(integrationControl);
                
                // IMPORTANTE: Salvar para gerar o ID
                await _unitOfWork.SaveChangesAsync();
                
                _logger.LogBusinessEvent("INTEGRATION_UPDATE_REQUESTED", 
                    new { IntegrationControlId = result.IntegrationControlID, SourceEntityId = sourceEntityId });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar solicitação de atualização", 
                    new { EntityType = entityTypeID, SourceEntityId = sourceEntityId });
                throw;
            }
        }

        public async Task<IntegrationControl> ApproveRequestAsync(
            int integrationControlId, 
            string approvedByUserName, 
            string? comments = null, 
            string? ticketNumber = null)
        {
            try
            {
                _logger.LogUserAction("APPROVE_INTEGRATION_REQUEST", 
                    new { IntegrationControlId = integrationControlId, Comments = comments }, 
                    approvedByUserName);

                var control = await _integrationControlRepo.GetByIdWithIncludesAsync(integrationControlId) ?? throw new InvalidOperationException($"Controle de integração {integrationControlId} não encontrado");

                // Validar se pode ser aprovado
                if (control.SendStatus?.Code != "PENDING" && control.SendStatus?.Code != "UNDER_REVIEW")
                {
                    throw new InvalidOperationException($"Solicitação não pode ser aprovada. Status atual: {control.SendStatus?.Name}");
                }

                var approvedStatusId = (int)IntegrationStatusEnum.Accepted;
                
                // Atualizar dados com informações de aprovação
                var currentData = JsonSerializer.Deserialize<Dictionary<string, object>>(control.Data ?? "{}") ?? throw new InvalidOperationException($"Dados do controle de integração {integrationControlId} não encontrados");
                currentData["ApprovedBy"] = approvedByUserName;
                currentData["ApprovedAt"] = DateTimeExtensions.GetBrazilianTime();
                currentData["ApprovalComments"] = comments ?? "";
                currentData["TicketNumber"] = ticketNumber ?? "";

                control.Data = JsonSerializer.Serialize(currentData);
                control.SendStatusID = approvedStatusId;
                control.SendStatusDate = DateTimeExtensions.GetBrazilianTime();
                control.SendStatusMessage = $"Aprovado por usuário {approvedByUserName}. {comments}";
                control.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                control.ExternalKey = ticketNumber; // Número do chamado externo

                await _integrationControlRepo.UpdateAsync(control);
                
                _logger.LogBusinessEvent("INTEGRATION_REQUEST_APPROVED", 
                    new { IntegrationControlId = integrationControlId, ApprovedBy = approvedByUserName });

                return control;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao aprovar solicitação de integração", 
                    new { IntegrationControlId = integrationControlId });
                throw;
            }
        }

        public async Task<IntegrationControl> RejectRequestAsync(
            int integrationControlId, 
            string rejectedByUserName, 
            string reason, 
            string? comments = null)
        {
            try
            {
                _logger.LogUserAction("REJECT_INTEGRATION_REQUEST", 
                    new { IntegrationControlId = integrationControlId, Reason = reason }, 
                    rejectedByUserName);

                var control = await _integrationControlRepo.GetByIdWithIncludesAsync(integrationControlId);
                if (control == null)
                {
                    throw new InvalidOperationException($"Controle de integração {integrationControlId} não encontrado");
                }

                var rejectedStatusId = (int)IntegrationStatusEnum.Rejected;
                
                // Atualizar dados com informações de rejeição
                var currentData = JsonSerializer.Deserialize<Dictionary<string, object>>(control.Data ?? "{}") ?? throw new InvalidOperationException($"Dados do controle de integração {integrationControlId} não encontrados");
                currentData["RejectedBy"] = rejectedByUserName;
                currentData["RejectedAt"] = DateTimeExtensions.GetBrazilianTime();
                currentData["RejectionReason"] = reason;
                currentData["RejectionComments"] = comments ?? "";

                control.Data = JsonSerializer.Serialize(currentData);
                control.SendStatusID = rejectedStatusId;
                control.SendStatusDate = DateTimeExtensions.GetBrazilianTime();
                control.SendStatusMessage = $"Rejeitado por usuário {rejectedByUserName}. Motivo: {reason}";
                control.ModifiedDate = DateTimeExtensions.GetBrazilianTime();

                await _integrationControlRepo.UpdateAsync(control);
                
                _logger.LogBusinessEvent("INTEGRATION_REQUEST_REJECTED", 
                    new { IntegrationControlId = integrationControlId, RejectedBy = rejectedByUserName, Reason = reason });

                return control;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao rejeitar solicitação de integração", 
                    new { IntegrationControlId = integrationControlId });
                throw;
            }
        }

        public async Task UpdateProcessingStatusAsync(
            int integrationControlId, 
            int statusID, 
            string? message = null, 
            string? externalKey = null)
        {
            try
            {
                var statusId = await GetStatusIdAsync(statusID);
                
                var control = await _integrationControlRepo.GetByIdAsync(integrationControlId) ?? throw new InvalidOperationException($"Controle de integração {integrationControlId} não encontrado");
                control.ReturnStatusID = statusId;
                control.ReturnStatusDate = DateTimeExtensions.GetBrazilianTime();
                control.ReturnStatusMessage = message;
                control.ModifiedDate = DateTimeExtensions.GetBrazilianTime();
                
                if (!string.IsNullOrEmpty(externalKey))
                {
                    control.ExternalKey = externalKey;
                }

                await _integrationControlRepo.UpdateAsync(control);
                
                _logger.LogBusinessEvent("INTEGRATION_STATUS_UPDATED", 
                    new { IntegrationControlId = integrationControlId, Status = statusID });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar status de processamento", 
                    new { IntegrationControlId = integrationControlId, Status = statusID });
                throw;
            }
        }

        public async Task<List<IntegrationControl>> GetPendingApprovalsAsync()
        {
            return await _integrationControlRepo.GetPendingApprovalsAsync();
        }

        public async Task<List<IntegrationControl>> GetUserRequestsAsync(int userId)
        {
            return await _integrationControlRepo.GetByUserRequestsAsync(userId);
        }

        public async Task<bool> CanIntegrateEntityAsync(int entityTypeID, int? sourceEntityId = null)
        {
            var entityType = await _entityTypeRepo.GetByIdAsync(entityTypeID);
            return entityType != null && entityType.IsActive;
        }

        public async Task<int> GetEntityTypeIdAsync(int entityTypeID)
        {
            var entityType = await _entityTypeRepo.GetByIdAsync(entityTypeID);
            if (entityType == null)
            {
                throw new InvalidOperationException($"Tipo de entidade '{entityTypeID}' não encontrado");
            }
            return entityType.EntityTypeID;
        }

        public async Task<int> GetEventIdAsync(int eventID)
        {
            var integrationEvent = await _eventRepo.GetByIdAsync(eventID);
            if (integrationEvent == null)
            {
                throw new InvalidOperationException($"Evento de integração '{eventID}' não encontrado");
            }
            return integrationEvent.IntegrationEventID;
        }

        public async Task<int> GetStatusIdAsync(int statusID)
        {
            var status = await _statusRepo.GetByIdAsync(statusID);
            if (status == null)
            {
                throw new InvalidOperationException($"Status de integração '{statusID}' não encontrado");
            }
            return status.StatusID;
        }
    }
}