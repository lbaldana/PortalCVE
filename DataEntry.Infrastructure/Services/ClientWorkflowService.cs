using DataEntry.Audit.Domain.Entities;
using DataEntry.Audit.Domain.Enums;
using DataEntry.Audit.Domain.Interfaces.Services;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Identity.Application.DTOs.User;
using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Enums;
using DataEntry.Integration.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Extensions;
using System.Reflection;
using System.Text.Json;
using DataEntry.Application.DTOs;

namespace DataEntry.Infrastructure.Services
{
    /// <summary>
    /// Serviço de orquestração para workflow de clientes
    /// Conecta os bounded contexts Client, Integration e Audit
    /// Localizado na Infrastructure seguindo Clean Architecture + DDD
    /// </summary>
    public class ClientWorkflowService(
        IIntegrationDomainService integrationService,
        IClientService clientService,
        IAuditDomainService auditService,
        IDataEntryLogger<ClientWorkflowService> logger)
    {
        private readonly IIntegrationDomainService _integrationService = integrationService;
        private readonly IClientService _clientService = clientService;
        private readonly IAuditDomainService _auditService = auditService;
        private readonly IDataEntryLogger<ClientWorkflowService> _logger = logger;

       
        #region Submissão de Solicitações

        /// <summary>
        /// Submete solicitação de criação de cliente
        /// Orquestra Client, Integration e Audit contexts
        /// </summary>
        public async Task<ClientWorkflowResultDto> SubmitClientCreationAsync(ClientInfoDto clientData, UserDto user)
        {
            try
            {
                _logger.LogUserAction("SUBMIT_CLIENT_CREATION", clientData, user.UserID.ToString());

                var auditEntries = new List<AuditEntry>();
                var integrationControls = new List<IntegrationControl>();

                // Criar controle de integração usando Integration Context
                var integrationControl = await _integrationService.CreateEntityRequestAsync(
                    entityTypeID: (int)IntegrationEntityTypeEnum.Client,
                    entityName: clientData.OrgName ?? "Cliente Teste",
                    eventID: (int)IntegrationEventEnum.Create,
                    proposedData: clientData,
                    requestedByUserName: user.Name,
                    businessJustification: $"Solicitação de criação de cliente teste",
                    clientId: clientData.ClientID,
                    isUrgentBilling: clientData.UrgentBilling,
                    GMDM_ID : clientData.GMDM_ID
                );

                integrationControls.Add(integrationControl);

                // Criar entrada de auditoria
                auditEntries.Add(new AuditEntry
                {
                    Action = AuditAction.Create,
                    EntityName = "ClientInfo",
                    EntityId = null,
                    IntegrationControlID = integrationControl.IntegrationControlID,
                    TableName = "IntegrationControl",
                    NewValues = JsonSerializer.Serialize(clientData),
                    UserId = user.UserID,
                    UserName = user.Name,
                    Timestamp = DateTimeExtensions.GetBrazilianTime(),
                    AdditionalInfo = $"Integration Control #{integrationControl.IntegrationControlID} - Test client creation"
                });

                // Salvar todas as entradas de auditoria de uma vez
                await _auditService.SaveAuditEntriesAsync(auditEntries);

                _logger.LogBusinessEvent("MULTIPLE_CLIENTS_CREATED", new
                {
                    Count = 1000,
                    IntegrationControlIds = integrationControls.Select(ic => ic.IntegrationControlID).ToList()
                });

                return new ClientWorkflowResultDto
                {
                    IntegrationControlId = integrationControls.Any() ? integrationControls.First().IntegrationControlID : 0,
                    Status = "COMPLETED",
                    Message = "Criados 1000 clientes de teste com sucesso",
                    SubmittedAt = DateTimeExtensions.GetBrazilianTime(),
                    CanTrack = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao submeter criação de cliente", clientData);
                throw new InvalidOperationException("Falha ao submeter solicitação de criação", ex);
            }
        }




        /// <summary>
        /// Submete solicitação de criação de cliente
        /// Orquestra Client, Integration e Audit contexts
        /// </summary>
        public async Task<ClientWorkflowResultDto> SubmitClientBCKCreationAsync(ClientInfoDto clientData, UserDto user)
        {
            try
            {
                _logger.LogUserAction("SUBMIT_CLIENT_BCK_CREATION", clientData, user.UserID.ToString());

                var auditEntries = new List<AuditEntry>();
                var integrationControls = new List<IntegrationControl>();

                // Criar controle de integração usando Integration Context
                var integrationControl = await _integrationService.CreateEntityBCKRequestAsync(
                    entityTypeID: (int)IntegrationEntityTypeEnum.Client,
                    entityName: clientData.OrgName ?? "Cliente BCK Teste",
                    eventID: (int)IntegrationEventEnum.Create,
                    proposedData: clientData,
                    requestedByUserName: user.Name,
                    businessJustification: $"Solicitação de criação de cliente bck teste",
                    clientId: clientData.ClientID
                );

                integrationControls.Add(integrationControl);

                // Criar entrada de auditoria
                auditEntries.Add(new AuditEntry
                {
                    Action = AuditAction.Create,
                    EntityName = "ClientBCKInfo",
                    EntityId = null,
                    IntegrationControlID = integrationControl.IntegrationControlID,
                    TableName = "IntegrationControl",
                    NewValues = JsonSerializer.Serialize(clientData),
                    UserId = user.UserID,
                    UserName = user.Name,
                    Timestamp = DateTimeExtensions.GetBrazilianTime(),
                    AdditionalInfo = $"Integration Control #{integrationControl.IntegrationControlID} - Test client BCK creation"
                });

                // Salvar todas as entradas de auditoria de uma vez
                await _auditService.SaveAuditEntriesAsync(auditEntries);

                _logger.LogBusinessEvent("MULTIPLE_CLIENTS_CREATED", new
                {
                    Count = 1000,
                    IntegrationControlIds = integrationControls.Select(ic => ic.IntegrationControlID).ToList()
                });

                return new ClientWorkflowResultDto
                {
                    IntegrationControlId = integrationControls.Any() ? integrationControls.First().IntegrationControlID : 0,
                    Status = "COMPLETED",
                    Message = "Criados 1000 clientes de teste com sucesso",
                    SubmittedAt = DateTimeExtensions.GetBrazilianTime(),
                    CanTrack = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao submeter criação de BCK de cliente", clientData);
                throw new InvalidOperationException("Falha ao submeter solicitação de criação BCK", ex);
            }
        }


        /// <summary>
        /// Submete solicitação de atualização de cliente
        /// </summary>
        public async Task<ClientWorkflowResultDto> SubmitClientUpdateAsync(int clientId, ClientInfoDto clientData, UserDto user)
        {
            try
            {
                _logger.LogUserAction("SUBMIT_CLIENT_UPDATE", new { ClientId = clientId }, user.UserID.ToString());

                // Buscar dados atuais usando Client Context
                var currentClient = await _clientService.GetByIdAsync(clientId) ?? throw new InvalidOperationException($"Cliente {clientId} não encontrado");

                // Verificar se há mudanças
                var changes = await GetChanges(currentClient, clientData);
                if (!changes.Any())
                {
                    throw new InvalidOperationException("Nenhuma alteração detectada");
                }

                // Criar controle de integração usando Integration Context
                var integrationControl = await _integrationService.UpdateEntityRequestAsync(
                    entityTypeID: (int)IntegrationEntityTypeEnum.Client,
                    sourceEntityId: clientId,
                    entityName: currentClient.OrgName ?? $"Cliente ID {clientId}",
                    eventID: (int)IntegrationEventEnum.Update,
                    currentData: currentClient,
                    proposedData: clientData,
                    requestedByUserName: user.Name,
                    businessJustification: $"Atualização de cliente existente - {changes.Count} alterações"
                );

                // Auditar usando Audit Context
                await _auditService.SaveAuditEntriesAsync(new[]
                {
                    new AuditEntry
                    {
                        Action = AuditAction.Update,
                        EntityName = "ClientInfo",
                        EntityId = clientId.ToString(),
                        IntegrationControlID = integrationControl.IntegrationControlID,
                        TableName = "IntegrationControl",
                        OldValues = JsonSerializer.Serialize(currentClient),
                        NewValues = JsonSerializer.Serialize(clientData),
                        ChangedProperties = JsonSerializer.Serialize(changes.Select(c => c.PropertyName).ToArray()),
                        UserId = user.UserID,
                        UserName = user.Name,
                        Timestamp = DateTimeExtensions.GetBrazilianTime(),
                        AdditionalInfo = $"Integration Control #{integrationControl.IntegrationControlID} - Client update request"
                    }
                });

                _logger.LogBusinessEvent("CLIENT_UPDATE_SUBMITTED", new
                {
                    IntegrationControlId = integrationControl.IntegrationControlID,
                    ClientId = clientId,
                    ChangesCount = changes.Count
                });

                return new ClientWorkflowResultDto
                {
                    IntegrationControlId = integrationControl.IntegrationControlID,
                    Status = "PENDING",
                    Message = $"Solicitação de atualização enviada para análise ({changes.Count} alterações)",
                    SubmittedAt = integrationControl.CreatedDate,
                    CanTrack = true,
                    Changes = changes.Select(c => new ClientPropertiesChangeDto(c.PropertyName, c.OldValue, c.NewValue)).ToList(),
                    TicketNumber = integrationControl.ExternalKey
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao submeter atualização de cliente", new { ClientId = clientId });
                throw new InvalidOperationException("Falha ao submeter solicitação de atualização", ex);
            }
        }

        #endregion

        #region Aprovação de Solicitações

        /// <summary>
        /// Aprova uma solicitação de integração
        /// </summary>
        public async Task<IntegrationControl> ApproveRequestAsync(int integrationControlId, UserDto approvedByUser, string? comments = null, string? ticketNumber = null)
        {
            try
            {
                _logger.LogUserAction("APPROVE_CLIENT_REQUEST",
                    new { IntegrationControlId = integrationControlId, Comments = comments },
                    approvedByUser.UserID.ToString());

                // Usar Integration Context para aprovação
                var result = await _integrationService.ApproveRequestAsync(integrationControlId, approvedByUser.Name, comments, ticketNumber);

                // Auditar aprovação usando Audit Context
                await _auditService.SaveAuditEntriesAsync(new[]
                {
                    new AuditEntry
                    {
                        Action = AuditAction.Update,
                        EntityName = "IntegrationControl",
                        EntityId = integrationControlId.ToString(),
                        IntegrationControlID = integrationControlId,
                        TableName = "IntegrationControl",
                        NewValues = JsonSerializer.Serialize(new { Status = "APPROVED", ApprovedBy = approvedByUser.Name, Comments = comments }),
                        UserId = approvedByUser.UserID,
                        UserName = approvedByUser.Name,
                        Timestamp = DateTimeExtensions.GetBrazilianTime(),
                        AdditionalInfo = $"Client integration request approved - Ticket: {ticketNumber}"
                    }
                });

                _logger.LogBusinessEvent("CLIENT_REQUEST_APPROVED", new
                {
                    IntegrationControlId = integrationControlId,
                    ApprovedBy = approvedByUser.Name,
                    TicketNumber = ticketNumber
                });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao aprovar solicitação", new { IntegrationControlId = integrationControlId });
                throw;
            }
        }

        /// <summary>
        /// Rejeita uma solicitação de integração
        /// </summary>
        public async Task<IntegrationControl> RejectRequestAsync(int integrationControlId, UserDto rejectedByUser, string reason, string? comments = null)
        {
            try
            {
                _logger.LogUserAction("REJECT_CLIENT_REQUEST",
                    new { IntegrationControlId = integrationControlId, Reason = reason },
                    rejectedByUser.UserID.ToString());

                // Usar Integration Context para rejeição
                var result = await _integrationService.RejectRequestAsync(integrationControlId, rejectedByUser.Name, reason, comments);

                // Auditar rejeição usando Audit Context
                await _auditService.SaveAuditEntriesAsync(new[]
                {
                    new AuditEntry
                    {
                        Action = AuditAction.Update,
                        EntityName = "IntegrationControl",
                        EntityId = integrationControlId.ToString(),
                        IntegrationControlID = integrationControlId,
                        TableName = "IntegrationControl",
                        NewValues = JsonSerializer.Serialize(new { Status = "REJECTED", RejectedBy = rejectedByUser.Name, Reason = reason, Comments = comments }),
                        UserId = rejectedByUser.UserID,
                        UserName = rejectedByUser.Name,
                        Timestamp = DateTimeExtensions.GetBrazilianTime(),
                        AdditionalInfo = $"Client integration request rejected - Reason: {reason}"
                    }
                });

                _logger.LogBusinessEvent("CLIENT_REQUEST_REJECTED", new
                {
                    IntegrationControlId = integrationControlId,
                    RejectedBy = rejectedByUser.Name,
                    Reason = reason
                });

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao rejeitar solicitação", new { IntegrationControlId = integrationControlId });
                throw;
            }
        }

        #endregion

        #region Consultas

        /// <summary>
        /// Busca solicitações de um usuário
        /// </summary>
        public async Task<List<ClientWorkflowStatusDto>> GetUserRequestsAsync(UserDto user)
        {
            try
            {
                // Usar Integration Context para buscar requests
                var requests = await _integrationService.GetUserRequestsAsync(user.UserID);

                return requests.Where(r => r.EntityType?.Code == IntegrationEntityTypeEnum.Client.ToString())
                              .Select(r => MapToClientWorkflowStatus(r, user))
                              .OrderByDescending(r => r.SubmittedAt)
                              .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar solicitações do usuário", new { UserId = user.UserID });
                throw;
            }
        }

        /// <summary>
        /// Busca aprovações pendentes
        /// </summary>
        public async Task<List<ClientWorkflowStatusDto>> GetPendingApprovalsAsync(UserDto user)
        {
            try
            {
                // Usar Integration Context para buscar pendências
                var pendingRequests = await _integrationService.GetPendingApprovalsAsync();

                return pendingRequests.Where(r => r.EntityType?.Code == IntegrationEntityTypeEnum.Client.ToString())
                                     .Select(r => MapToClientWorkflowStatus(r, user))
                                     .OrderBy(r => r.SubmittedAt)
                                     .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar aprovações pendentes");
                throw;
            }
        }

        /// <summary>
        /// Busca status de uma solicitação específica
        /// </summary>
        public async Task<ClientWorkflowStatusDto?> GetRequestStatusAsync(int integrationControlId, UserDto user)
        {
            try
            {
                // Usar Integration Context para buscar status
                var control = await _integrationService.GetByIdAsync(integrationControlId);
                if (control == null || control.EntityType?.Code != IntegrationEntityTypeEnum.Client.ToString())
                {
                    return null;
                }

                return MapToClientWorkflowStatus(control, user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar status da solicitação", new { IntegrationControlId = integrationControlId });
                throw;
            }
        }

        #endregion

        #region Métodos Auxiliares

        private async Task<List<ClientPropertiesChangeDto>> GetChanges(ClientInfoDto current, ClientInfoDto proposed)
        {
            var changes = new List<ClientPropertiesChangeDto>();

            // Cache para entidades auxiliares para evitar múltiplas consultas
            var entityNamesCache = new Dictionary<string, Dictionary<int, string>>();

            // Definir propriedades que devem ser ignoradas na comparação
            var ignoredProperties = new HashSet<string>
            {
                "CreatedDate", "ModifiedDate", "ClientID" // Propriedades de auditoria e chave primária
            };

            // Obter todas as propriedades do DTO
            var properties = typeof(ClientInfoDto).GetProperties();

            foreach (var property in properties)
            {
                // Pular propriedades ignoradas
                if (ignoredProperties.Contains(property.Name))
                    continue;

                var currentValue = property.GetValue(current);
                var proposedValue = property.GetValue(proposed);

                // Verificar se os valores são diferentes
                if (!Equals(currentValue, proposedValue))
                {
                    // Verificar se é uma propriedade de ID de entidade auxiliar
                    if (IsAuxiliaryEntityProperty(property.Name))
                    {
                        var currentDisplayValue = await GetEntityDisplayName(property.Name, currentValue, entityNamesCache);
                        var proposedDisplayValue = await GetEntityDisplayName(property.Name, proposedValue, entityNamesCache);

                        changes.Add(new ClientPropertiesChangeDto(
                            GetFriendlyPropertyName(property.Name),
                            currentDisplayValue,
                            proposedDisplayValue));
                    }
                    else
                    {
                        changes.Add(new ClientPropertiesChangeDto(
                            GetFriendlyPropertyName(property.Name),
                            FormatValue(currentValue),
                            FormatValue(proposedValue)));
                    }
                }
            }

            return changes;
        }

        /// <summary>
        /// Verifica se uma propriedade é um ID de entidade auxiliar
        /// </summary>
        private bool IsAuxiliaryEntityProperty(string propertyName)
        {
            var auxiliaryProperties = new HashSet<string>
            {
                "CategoryID",
                "ClientProgramID",
                "PrivateClientCategoryID",
                "CountryID",
                "OrganizationTypeID"
            };

            return auxiliaryProperties.Contains(propertyName);
        }

        /// <summary>
        /// Obtém o nome de exibição para uma entidade auxiliar
        /// </summary>
        private async Task<string> GetEntityDisplayName(string propertyName, object? value, Dictionary<string, Dictionary<int, string>> cache)
        {
            if (value == null)
                return "Não definido";

            if (!int.TryParse(value.ToString(), out int id))
                return value.ToString() ?? "Inválido";

            // Verificar cache primeiro
            if (cache.TryGetValue(propertyName, out var entityCache) && entityCache.TryGetValue(id, out var cachedName))
                return cachedName;

            try
            {
                string displayName = propertyName switch
                {
                    "CategoryID" => await GetCategoryName(id),
                    "ClientProgramID" => await GetClientProgramName(id),
                    "PrivateClientCategoryID" => await GetPrivateClientCategoryName(id),
                    "CountryID" => await GetCountryName(id),
                    "OrganizationTypeID" => await GetOrganizationTypeName(id),
                    _ => $"ID: {id}"
                };

                // Atualizar cache
                if (!cache.ContainsKey(propertyName))
                    cache[propertyName] = new Dictionary<int, string>();

                cache[propertyName][id] = displayName;

                return displayName;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erro ao buscar nome da entidade {propertyName} com ID {id}: {ex.Message}");
                return $"ID: {id} (Erro ao carregar nome)";
            }
        }

        /// <summary>
        /// Busca o nome da categoria por ID
        /// </summary>
        private async Task<string> GetCategoryName(int categoryID)
        {
            var categories = await _clientService.GetCategoryOptionsAsync();
            return categories.FirstOrDefault(c => c.Id == categoryID)?.Name ?? $"Categoria ID: {categoryID}";
        }

        /// <summary>
        /// Busca o nome do programa de cliente por ID
        /// </summary>
        private async Task<string> GetClientProgramName(int programId)
        {
            var programs = await _clientService.GetClientProgramOptionsAsync();
            return programs.FirstOrDefault(p => p.Id == programId)?.Name ?? $"Programa ID: {programId}";
        }

        /// <summary>
        /// Busca o nome da categoria de cliente privado por ID
        /// </summary>
        private async Task<string> GetPrivateClientCategoryName(int categoryID)
        {
            var categories = await _clientService.GetPrivateClientCategoryOptionsAsync();
            return categories.FirstOrDefault(c => c.Id == categoryID)?.Name ?? $"Categoria Privada ID: {categoryID}";
        }

        /// <summary>
        /// Busca o nome do país por ID
        /// </summary>
        private async Task<string> GetCountryName(int countryId)
        {
            var countries = await _clientService.GetLocalizationOptionsAsync();
            return countries.FirstOrDefault(c => c.Id == countryId)?.Name ?? $"País ID: {countryId}";
        }

        /// <summary>
        /// Busca o nome do tipo de organização por ID
        /// </summary>
        private async Task<string> GetOrganizationTypeName(int typeId)
        {
            var types = await _clientService.GetOrganizationTypeOptionsAsync();
            return types.FirstOrDefault(t => t.Id == typeId)?.Name ?? $"Tipo Org. ID: {typeId}";
        }

        /// <summary>
        /// Converte nomes de propriedades técnicas em nomes amigáveis
        /// </summary>
        private string GetFriendlyPropertyName(string propertyName)
        {
            return propertyName switch
            {
                "OrgName" => "Nome da Organização",
                "EntityName" => "Nome da Entidade",
                "TaxID" => "CNPJ/CPF",
                "CategoryID" => "Categoria",
                "ClientProgramID" => "Programa do Cliente",
                "PrivateClientCategoryID" => "Categoria de Cliente Privado",
                "CountryID" => "País",
                "OrganizationTypeID" => "Tipo de Organização",
                "DocumentTypeID" => "Tipo de Documento",
                "PrimaryIndustry" => "Indústria Principal",
                "Address" => "Endereço",
                "City" => "Cidade",
                "State" => "Estado",
                "PostalCode" => "CEP",
                "IsActive" => "Status Ativo",
                "NumberOfEmployees" => "Número de Funcionários",
                "OwnershipPercentage" => "Porcentagem de Propriedade",
                _ => propertyName
            };
        }

        /// <summary>
        /// Formata valores para exibição
        /// </summary>
        private string FormatValue(object? value)
        {
            return value switch
            {
                null => "Não definido",
                bool boolValue => boolValue ? "Sim" : "Não",
                DateTime dateValue => dateValue.ToString("dd/MM/yyyy HH:mm"),
                decimal decimalValue => decimalValue.ToString("N2"),
                string stringValue when string.IsNullOrWhiteSpace(stringValue) => "Vazio",
                _ => value.ToString() ?? "Inválido"
            };
        }

        private ClientWorkflowStatusDto MapToClientWorkflowStatus(IntegrationControl control, UserDto user)
        {
            var data = !string.IsNullOrEmpty(control.Data) ?
                JsonSerializer.Deserialize<Dictionary<string, object>>(control.Data) :
                new Dictionary<string, object>();

            return new ClientWorkflowStatusDto
            {
                IntegrationControlId = control.IntegrationControlID,
                EntityName = control.EntityName,
                EventType = control.IntegrationEvent?.Name ?? "Desconhecido",
                SendStatusID = control.SendStatus?.StatusID ?? 0,
                ReturnStatusID = control.ReturnStatus?.StatusID ?? 0,
                SubmittedAt = control.CreatedDate,
                SubmittedBy = user.Name,
                CurrentStatusDate = control.SendStatusDate ?? control.CreatedDate,
                StatusMessage = control.SendStatusMessage,
                TicketNumber = control.ExternalKey,
            };
        }
    }
}
#endregion