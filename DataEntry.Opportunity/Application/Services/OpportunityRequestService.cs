using DataEntry.Opportunity.Application.DTOs.OpportunityRequests;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Opportunity.Domain.Constants;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Enums;
using DataEntry.Opportunity.Domain.Interfaces.Gateways;
using DataEntry.Opportunity.Domain.Rules;
using DataEntry.Shared.Common.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;

namespace DataEntry.Opportunity.Application.Services
{
    public class OpportunityRequestService(
        IOpportunityRequestRepository repository,
        IOpportunityLookupRepository lookupRepository,
        IClientPortalGateway clientPortalGateway,
        IPeopleDirectoryGateway peopleDirectory,
        IUnitOfWork unitOfWork,
        OpportunityRequestSettings settings) : IOpportunityRequestService
    {
        private readonly IOpportunityRequestRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        private readonly IOpportunityLookupRepository _lookupRepository = lookupRepository ?? throw new ArgumentNullException(nameof(lookupRepository));
        private readonly IClientPortalGateway _clientPortal = clientPortalGateway ?? throw new ArgumentNullException(nameof(clientPortalGateway));
        private readonly IPeopleDirectoryGateway _people = peopleDirectory ?? throw new ArgumentNullException(nameof(peopleDirectory));
        private readonly IUnitOfWork _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        private readonly OpportunityRequestSettings _settings = settings ?? new OpportunityRequestSettings();

        #region Consulta / criação

        public async Task<IReadOnlyList<OpportunityRequestSummaryDto>> ListAsync(OpportunityUserContext user)
        {
            // HUB vê todas; demais perfis veem as que criaram.
            var list = await _repository.ListAsync(user.IsHub ? null : user.UserId, 500);

            return list.Select(s => new OpportunityRequestSummaryDto
            {
                OpportunityRequestId = s.OpportunityRequestId,
                ClientName = s.ClientName,
                DocumentNumber = s.DocumentNumber,
                OpportunityName = s.OpportunityName,
                Status = s.Status,
                StatusLabel = StatusLabel(s.Status),
                CurrentStep = s.CurrentStep,
                CurrentStepLabel = StepFlowPolicy.Labels[s.CurrentStep],
                UsesExistingDrms = s.UsesExistingDrms,
                CreatedAt = s.CreatedAt,
                ModifiedAt = s.ModifiedAt
            }).ToList();
        }

        public async Task<OpportunityRequestViewDto> CreateAsync(OpportunityUserContext user)
        {
            var now = DateTime.UtcNow;
            var request = new OpportunityRequest
            {
                Status = OpportunityRequestStatusEnum.Rascunho,
                CurrentStep = OpportunityRequestStepEnum.DadosGerais,
                CreatedByUserId = user.UserId,
                CreatedAt = now,
                ModifiedByUserId = user.UserId,
                ModifiedAt = now
            };

            await _repository.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return await BuildViewAsync(request, user);
        }

        public async Task<OpportunityRequestViewDto?> GetAsync(int opportunityRequestId, OpportunityUserContext user)
        {
            var request = await _repository.GetAggregateAsync(opportunityRequestId);
            if (request == null || !CanAccess(request, user)) return null;
            return await BuildViewAsync(request, user);
        }

        #endregion

        #region Salvar etapa (Salvar Rascunho / Continuar)

        public async Task<SaveStepResultDto> SaveStepAsync(int opportunityRequestId, OpportunityRequestStepEnum step, OpportunityRequestDto payload, bool advance, OpportunityUserContext user)
        {
            if (payload == null) return Fail("Dados não informados.");

            var request = await _repository.GetAggregateAsync(opportunityRequestId);
            if (request == null || !CanAccess(request, user)) return Fail("Solicitação não encontrada.");

            if (!StepFlowPolicy.IsApplicable(step, request.UsesExistingDrms))
                return Fail($"A etapa {StepFlowPolicy.Labels[step]} não se aplica: será utilizado um DRMS existente.");

            if (step != OpportunityRequestStepEnum.DadosGerais && !StepFlowPolicy.CanOpen(step, request.CurrentStep, request.UsesExistingDrms))
                return Fail($"Conclua as etapas anteriores antes de preencher {StepFlowPolicy.Labels[step]}.");

            // 1) Permissões dos campos do HUB (RN-14 / RN-15).
            var errors = CheckHubPermissions(request, step, payload, user);
            if (errors.Count > 0) return Fail("Você não tem permissão para alterar alguns campos.", errors);

            // 2) Aplica somente os campos da etapa.
            var now = DateTime.UtcNow;
            var peopleBefore = PeopleOfStep(request, step);
            ApplyStep(request, step, payload, user, now);

            // 3) Validações.
            var lookups = await _lookupRepository.GetActiveAsync();
            var attachments = await _repository.GetAttachmentsInfoAsync(opportunityRequestId);
            var context = BuildValidationContext(user, lookups, attachments);

            var validation = OpportunityRequestValidator
                .Validate(request, step, advance ? ValidationModeEnum.Continue : ValidationModeEnum.Draft, context)
                .ToList();
            validation.AddRange(ValidateLengths(request, step));
            validation.AddRange(await ValidateChangedPeopleAsync(peopleBefore, PeopleOfStep(request, step)));

            if (validation.Count > 0)
            {
                return Fail(advance
                        ? "Não foi possível avançar. Corrija os campos destacados."
                        : "Não foi possível salvar o rascunho. Corrija os campos destacados.",
                    validation.Select(v => new FieldErrorDto { Field = v.Field, Message = v.Message }).DistinctBy(v => v.Field + v.Message).ToList());
            }

            // 4) Avanço.
            OpportunityRequestStepEnum? nextStep = null;
            var completedNow = false;

            if (advance)
            {
                if (step == OpportunityRequestStepEnum.BasicInformation &&
                    request.BasicInfo?.Stage == OpportunityStageEnum.RequestToPropose &&
                    !request.BasicInfo.AdvancedStagesUnlocked)
                {
                    request.BasicInfo.AdvancedStagesUnlocked = true; // RN-03
                    request.BasicInfo.AdvancedStagesUnlockedAt = now;
                }

                request.MarkStepCompleted(step);
                var completed = request.GetCompletedSteps();
                request.CurrentStep = StepFlowPolicy.RecalculateCurrent(completed, request.UsesExistingDrms);
                nextStep = StepFlowPolicy.Next(step, request.UsesExistingDrms);

                if (StepFlowPolicy.AllApplicableCompleted(completed, request.UsesExistingDrms))
                {
                    completedNow = request.Status != OpportunityRequestStatusEnum.Concluida;
                    request.Status = OpportunityRequestStatusEnum.Concluida;
                    request.CompletedAt ??= now;
                }
                else
                {
                    request.Status = OpportunityRequestStatusEnum.EmAndamento;
                    request.CompletedAt = null;
                }
            }

            request.ModifiedByUserId = user.UserId;
            request.ModifiedAt = now;

            await _unitOfWork.SaveChangesAsync();

            return new SaveStepResultDto
            {
                Success = true,
                Message = !advance
                    ? "Rascunho salvo com sucesso."
                    : completedNow ? "Solicitação concluída com sucesso." : "Informações salvas. Etapa concluída.",
                NextStep = nextStep,
                RequestCompleted = request.Status == OpportunityRequestStatusEnum.Concluida,
                View = await BuildViewAsync(request, user, lookups, attachments)
            };
        }

        private void ApplyStep(OpportunityRequest r, OpportunityRequestStepEnum step, OpportunityRequestDto d, OpportunityUserContext user, DateTime now)
        {
            switch (step)
            {
                case OpportunityRequestStepEnum.DadosGerais:
                    OpportunityRequestMapper.ApplyDadosGerais(r, d, user, _settings.AllowAlphanumericCnpj, now);
                    break;
                case OpportunityRequestStepEnum.BasicInformation:
                    OpportunityRequestMapper.ApplyBasicInfo(r, d);
                    break;
                case OpportunityRequestStepEnum.SplitInformation:
                    OpportunityRequestMapper.ApplySplit(r, d);
                    break;
                case OpportunityRequestStepEnum.OpportunityDetails:
                    break;
                case OpportunityRequestStepEnum.RelatedDetails:
                    OpportunityRequestMapper.ApplyRelated(r, d);
                    break;
                case OpportunityRequestStepEnum.KycBck:
                    OpportunityRequestMapper.ApplyKyc(r, d, user, _settings.AllowAlphanumericCnpj);
                    break;
                case OpportunityRequestStepEnum.Independencia:
                    OpportunityRequestMapper.ApplyIndependence(r, d, user);
                    break;
                case OpportunityRequestStepEnum.RiscoDrms:
                    OpportunityRequestMapper.ApplyRisk(r, d, user);
                    break;
                case OpportunityRequestStepEnum.OrcamentoPaf:
                    OpportunityRequestMapper.ApplyBudget(r, d, user);
                    break;
            }
        }

        /// <summary>Usuário fora do HUB não pode alterar campos exclusivos do HUB (comparação com o valor gravado).</summary>
        private static List<FieldErrorDto> CheckHubPermissions(OpportunityRequest r, OpportunityRequestStepEnum step, OpportunityRequestDto d, OpportunityUserContext user)
        {
            var errors = new List<FieldErrorDto>();
            if (user.IsHub) return errors;

            void Check<T>(T stored, T incoming, string field, string label)
            {
                if (!EqualityComparer<T>.Default.Equals(stored, incoming))
                    errors.Add(new FieldErrorDto { Field = field, Message = $"Somente o time do HUB pode alterar {label}." });
            }

            static string? N(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

            switch (step)
            {
                case OpportunityRequestStepEnum.DadosGerais:
                    Check(r.HubRiscosUserId, d.HubRiscosUserId, "HubRiscosUserId", "Responsável Hub Riscos");
                    Check(r.HubFinanceUserId, d.HubFinanceUserId, "HubFinanceUserId", "Responsável Hub Finance");
                    break;
                case OpportunityRequestStepEnum.KycBck:
                    Check(N(r.Kyc?.StatusDescription), N(d.Kyc?.StatusDescription), "Kyc.StatusDescription", "o Status");
                    Check(r.Kyc?.BckStatus, d.Kyc?.BckStatus, "Kyc.BckStatus", "o BCK");
                    break;
                case OpportunityRequestStepEnum.Independencia:
                    Check(r.Independence?.DescStatus, d.Independence?.DescStatus, "Independence.DescStatus", "o DESC");
                    Check(r.Independence?.SrmStatus, d.Independence?.SrmStatus, "Independence.SrmStatus", "o SRM");
                    Check(r.Independence?.DccsStatus, d.Independence?.DccsStatus, "Independence.DccsStatus", "o DCCS");
                    break;
                case OpportunityRequestStepEnum.RiscoDrms:
                    Check(r.Risk?.PmrStatus, d.Risk?.PmrStatus, "Risk.PmrStatus", "o PMR");
                    Check(r.Risk?.DrmsStatus, d.Risk?.DrmsStatus, "Risk.DrmsStatus", "o DRMS");
                    break;
                case OpportunityRequestStepEnum.OrcamentoPaf:
                    Check(r.Budget?.PropostaStatus, d.Budget?.PropostaStatus, "Budget.PropostaStatus", "a Proposta");
                    Check(r.Budget?.PafStatus, d.Budget?.PafStatus, "Budget.PafStatus", "a PAF");
                    Check(r.Budget?.EngagementStatus, d.Budget?.EngagementStatus, "Budget.EngagementStatus", "o Engagement");
                    Check(N(r.Budget?.EngagementNumber), N(d.Budget?.EngagementNumber), "Budget.EngagementNumber", "o Número do engagement criado");
                    break;
            }

            return errors;
        }

        /// <summary>Campos de pessoa da etapa (chave do campo → usuário).</summary>
        private static Dictionary<string, int?> PeopleOfStep(OpportunityRequest r, OpportunityRequestStepEnum step)
        {
            var map = new Dictionary<string, int?>();
            switch (step)
            {
                case OpportunityRequestStepEnum.DadosGerais:
                    map["GerenteSuplenteUserId"] = r.GerenteSuplenteUserId;
                    map["SalesManagerUserId"] = r.SalesManagerUserId;
                    map["SalesPartnerUserId"] = r.SalesPartnerUserId;
                    map["HubRiscosUserId"] = r.HubRiscosUserId;
                    map["HubFinanceUserId"] = r.HubFinanceUserId;
                    break;
                case OpportunityRequestStepEnum.BasicInformation:
                    map["BasicInfo.OpportunityLeaderUserId"] = r.BasicInfo?.OpportunityLeaderUserId;
                    break;
                case OpportunityRequestStepEnum.SplitInformation:
                    map["SplitSettings.ReferredByUserId"] = r.SplitSettings?.ReferredByUserId;
                    var splits = r.Splits.OrderBy(s => s.SortOrder).ToList();
                    for (var i = 0; i < splits.Count; i++)
                    {
                        map[$"Splits[{i}].SplitLeaderUserId"] = splits[i].SplitLeaderUserId;
                        map[$"Splits[{i}].SplitManagerUserId"] = splits[i].SplitManagerUserId;
                    }
                    break;
                case OpportunityRequestStepEnum.KycBck:
                    map["Kyc.AnalystUserId"] = r.Kyc?.AnalystUserId;
                    break;
                case OpportunityRequestStepEnum.Independencia:
                    map["Independence.LcspUserId"] = r.Independence?.LcspUserId;
                    map["Independence.DccsAnalystUserId"] = r.Independence?.DccsAnalystUserId;
                    break;
                case OpportunityRequestStepEnum.RiscoDrms:
                    map["Risk.DrmsAnalystUserId"] = r.Risk?.DrmsAnalystUserId;
                    break;
            }
            return map;
        }

        /// <summary>
        /// Pessoas novas/alteradas devem existir e estar ativas no diretório (item 8.2: sem texto livre).
        /// Valores já gravados não são revalidados, para não travar o fluxo se alguém for desativado.
        /// </summary>
        private async Task<IEnumerable<ValidationError>> ValidateChangedPeopleAsync(Dictionary<string, int?> before, Dictionary<string, int?> after)
        {
            var changed = after
                .Where(kv => kv.Value.HasValue && (!before.TryGetValue(kv.Key, out var old) || old != kv.Value))
                .ToList();
            if (changed.Count == 0) return Array.Empty<ValidationError>();

            var found = (await _people.GetByIdsAsync(changed.Select(c => c.Value!.Value).Distinct()))
                .Where(p => p.IsActive)
                .Select(p => p.UserId)
                .ToHashSet();

            return changed
                .Where(c => !found.Contains(c.Value!.Value))
                .Select(c => new ValidationError(c.Key, "Selecione uma pessoa ativa do diretório corporativo."))
                .ToList();
        }

        /// <summary>Tamanho máximo dos textos conforme [StringLength] das entidades da etapa.</summary>
        private static IEnumerable<ValidationError> ValidateLengths(OpportunityRequest r, OpportunityRequestStepEnum step)
        {
            var targets = new List<(object? Entity, string Prefix)>();
            switch (step)
            {
                case OpportunityRequestStepEnum.DadosGerais: targets.Add((r, "")); break;
                case OpportunityRequestStepEnum.BasicInformation:
                case OpportunityRequestStepEnum.RelatedDetails: targets.Add((r.BasicInfo, "BasicInfo.")); break;
                case OpportunityRequestStepEnum.SplitInformation:
                    targets.Add((r.SplitSettings, "SplitSettings."));
                    targets.AddRange(r.Splits.OrderBy(s => s.SortOrder).Select((s, i) => ((object?)s, $"Splits[{i}].")));
                    break;
                case OpportunityRequestStepEnum.KycBck:
                    targets.Add((r.Kyc, "Kyc."));
                    targets.AddRange(r.KycAdditionalClients.Select((c, i) => ((object?)c, $"KycAdditionalClients[{i}].")));
                    targets.AddRange(r.KycAdditionalSearches.Select((c, i) => ((object?)c, $"KycAdditionalSearches[{i}].")));
                    break;
                case OpportunityRequestStepEnum.Independencia: targets.Add((r.Independence, "Independence.")); break;
                case OpportunityRequestStepEnum.RiscoDrms: targets.Add((r.Risk, "Risk.")); break;
                case OpportunityRequestStepEnum.OrcamentoPaf: targets.Add((r.Budget, "Budget.")); break;
            }

            foreach (var (entity, prefix) in targets.Where(t => t.Entity != null))
            {
                foreach (var prop in entity!.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.PropertyType == typeof(string)))
                {
                    var max = prop.GetCustomAttribute<StringLengthAttribute>()?.MaximumLength;
                    if (max == null) continue;
                    var value = prop.GetValue(entity) as string;
                    if (value != null && value.Length > max)
                        yield return new ValidationError(prefix + prop.Name, $"Limite de {max} caracteres excedido ({value.Length}).");
                }
            }
        }

        #endregion

        #region Portal de Clientes

        public async Task<ClientLookupResultDto> LookupClientAsync(ClientLookupRequestDto input, OpportunityUserContext user)
        {
            OpportunityRequest? request = null;
            if (input.OpportunityRequestId > 0)
            {
                request = await _repository.GetAggregateAsync(input.OpportunityRequestId.Value);
                if (request == null || !CanAccess(request, user))
                    return new ClientLookupResultDto { Result = ClientLookupResultEnum.ErroIntegracao, Message = "Solicitação não encontrada." };
            }

            var normalized = DocumentNumberRules.Normalize(input.DocumentTypeId, input.DocumentNumber, _settings.AllowAlphanumericCnpj);
            var stopwatch = Stopwatch.StartNew();
            ClientPortalLookupResult result;

            var documentError = DocumentNumberRules.Validate(input.DocumentTypeId, input.DocumentNumber, _settings.AllowAlphanumericCnpj);
            if (documentError != null)
            {
                result = new ClientPortalLookupResult { Result = ClientLookupResultEnum.DocumentoInvalido, Message = documentError };
            }
            else
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(OpportunityRequestLimits.ClientLookupTimeoutSeconds));
                result = await _clientPortal.FindByDocumentAsync(input.DocumentTypeId!.Value, normalized, input.ClientName, cts.Token);
            }

            stopwatch.Stop();
            var now = DateTime.UtcNow;

            if (request != null)
            {
                var documentChanged = request.DocumentTypeId != input.DocumentTypeId ||
                                      !string.Equals(request.DocumentNumber ?? "", normalized, StringComparison.OrdinalIgnoreCase);

                request.DocumentTypeId = input.DocumentTypeId;
                request.DocumentNumber = OpportunityRequestMapper.NullIfEmpty(normalized);
                if (!string.IsNullOrWhiteSpace(input.ClientName)) request.ClientName = input.ClientName.Trim();

                request.ClientLookupResult = result.Result;
                request.ClientLookupMessage = Truncate(result.Message, 500);
                request.ClientLookupAt = now;
                request.ClientLookupDocumentNumber = OpportunityRequestMapper.NullIfEmpty(normalized);

                // Toda nova consulta exige nova confirmação do usuário.
                request.ClientConfirmation = ClientConfirmationEnum.Pendente;
                request.ClientConfirmedAt = null;
                request.ClientConfirmedByUserId = null;

                if (result.Result == ClientLookupResultEnum.Localizado && result.Client != null)
                {
                    var c = result.Client;
                    request.PortalClientId = c.ClientId;
                    request.PortalOrgId = c.OrgId;
                    request.PortalOrgName = Truncate(c.OrgName, 250);
                    request.PortalEntityName = Truncate(c.EntityName, 250);
                    request.PortalTaxId = Truncate(c.TaxId, 30);
                    request.PortalAddress = Truncate(c.Address, 500);
                    request.PortalCity = Truncate(c.City, 150);
                    request.PortalState = Truncate(c.State, 50);
                    request.PortalGup = Truncate(c.Gup, 250);
                    request.PortalClientStatus = Truncate(c.Status, 100);
                }
                else if (result.Result is ClientLookupResultEnum.NaoLocalizado or ClientLookupResultEnum.DocumentoInvalido || documentChanged)
                {
                    // Indisponibilidade/erro técnico não apagam um cadastro já localizado para o mesmo documento.
                    OpportunityRequestMapper.ClearPortalClient(request);
                }

                request.ModifiedByUserId = user.UserId;
                request.ModifiedAt = now;
            }

            await _repository.AddClientLookupLogAsync(new OpportunityRequestClientLookupLog
            {
                OpportunityRequestId = request?.OpportunityRequestId,
                DocumentTypeId = input.DocumentTypeId,
                DocumentNumber = Truncate(normalized, 30),
                ClientName = Truncate(input.ClientName, 250),
                Result = result.Result,
                Message = Truncate(result.Message, 500),
                ResponsePayload = result.RawPayload,
                DurationMs = stopwatch.ElapsedMilliseconds,
                UserId = user.UserId,
                CreatedAt = now
            });

            await _unitOfWork.SaveChangesAsync();

            return new ClientLookupResultDto
            {
                Result = result.Result,
                Message = result.Message,
                CanRetry = result.Result is ClientLookupResultEnum.PortalIndisponivel or ClientLookupResultEnum.TempoExcedido or ClientLookupResultEnum.ErroIntegracao,
                Client = result.Client == null ? null : new PortalClientDto
                {
                    ClientId = result.Client.ClientId,
                    OrgId = result.Client.OrgId,
                    OrgName = result.Client.OrgName,
                    EntityName = result.Client.EntityName,
                    TaxId = result.Client.TaxId,
                    Address = result.Client.Address,
                    City = result.Client.City,
                    State = result.Client.State,
                    Gup = result.Client.Gup,
                    Status = result.Client.Status
                },
                View = request == null ? null : await BuildViewAsync(request, user)
            };
        }

        public async Task<ClientConfirmationResultDto> SetClientConfirmationAsync(int opportunityRequestId, ClientConfirmationActionEnum action, OpportunityUserContext user)
        {
            var request = await _repository.GetAggregateAsync(opportunityRequestId);
            if (request == null || !CanAccess(request, user))
                return new ClientConfirmationResultDto { Success = false, Message = "Solicitação não encontrada." };

            var sameDocument = string.Equals(request.DocumentNumber ?? "", request.ClientLookupDocumentNumber ?? "", StringComparison.OrdinalIgnoreCase);
            var now = DateTime.UtcNow;

            switch (action)
            {
                case ClientConfirmationActionEnum.Confirm:
                case ClientConfirmationActionEnum.RequestUpdate:
                    if (request.ClientLookupResult != ClientLookupResultEnum.Localizado || !sameDocument || request.PortalClientId == null)
                        return new ClientConfirmationResultDto { Success = false, Message = "Consulte o cliente no Portal de Clientes antes de confirmar ou atualizar os dados." };

                    if (action == ClientConfirmationActionEnum.Confirm)
                    {
                        // 4.1: registra a confirmação e associa o cliente à oportunidade.
                        request.ClientConfirmation = ClientConfirmationEnum.Confirmado;
                        request.ClientConfirmedByUserId = user.UserId;
                        request.ClientConfirmedAt = now;
                    }
                    else
                    {
                        // 4.2: avanço bloqueado até a atualização ser concluída, consultada e confirmada.
                        request.ClientConfirmation = ClientConfirmationEnum.AtualizacaoSolicitada;
                        request.ClientConfirmedByUserId = null;
                        request.ClientConfirmedAt = null;
                    }
                    break;

                case ClientConfirmationActionEnum.RequestNewRegistration:
                    if (request.ClientLookupResult != ClientLookupResultEnum.NaoLocalizado || !sameDocument)
                        return new ClientConfirmationResultDto { Success = false, Message = "O novo cadastro só é permitido quando o cliente não foi localizado no Portal de Clientes." };

                    // 5: o cadastro não é criado automaticamente; depende do formulário do Portal de Clientes.
                    request.ClientConfirmation = ClientConfirmationEnum.NovoCadastroSolicitado;
                    break;

                default:
                    return new ClientConfirmationResultDto { Success = false, Message = "Ação inválida." };
            }

            request.ModifiedByUserId = user.UserId;
            request.ModifiedAt = now;
            await _unitOfWork.SaveChangesAsync();

            return new ClientConfirmationResultDto
            {
                Success = true,
                Message = action == ClientConfirmationActionEnum.Confirm ? "Dados do cliente confirmados e associados à oportunidade." : null,
                View = await BuildViewAsync(request, user)
            };
        }

        #endregion

        #region Listas de apoio

        public async Task<IReadOnlyList<PersonDto>> SearchPeopleAsync(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 3) return Array.Empty<PersonDto>();
            var people = await _people.SearchActiveAsync(term.Trim(), 20);
            return people.Select(OpportunityRequestMapper.ToDto).ToList();
        }

        public async Task<IReadOnlyList<LookupItemDto>> GetLookupsAsync(string category, string? parentCode)
        {
            if (!OpportunityLookupCategory.All.Contains(category, StringComparer.OrdinalIgnoreCase))
                return Array.Empty<LookupItemDto>();

            var items = await _lookupRepository.GetActiveAsync(category);
            return items
                .Where(i => string.IsNullOrWhiteSpace(parentCode) || string.Equals(i.ParentCode, parentCode, StringComparison.OrdinalIgnoreCase))
                .OrderBy(i => i.SortOrder).ThenBy(i => i.Description)
                .Select(i => new LookupItemDto { Code = i.Code, Description = i.Description, ParentCode = i.ParentCode })
                .ToList();
        }

        #endregion

        #region Anexos

        public static OpportunityRequestStepEnum StepOfAttachment(OpportunityAttachmentTypeEnum type) => type switch
        {
            OpportunityAttachmentTypeEnum.Bck or OpportunityAttachmentTypeEnum.Qsa => OpportunityRequestStepEnum.KycBck,
            OpportunityAttachmentTypeEnum.DescPesquisa or OpportunityAttachmentTypeEnum.SrmAprovado or
            OpportunityAttachmentTypeEnum.DccsResultado or OpportunityAttachmentTypeEnum.DccsAcoes => OpportunityRequestStepEnum.Independencia,
            OpportunityAttachmentTypeEnum.Pmr or OpportunityAttachmentTypeEnum.PropostaDraft or OpportunityAttachmentTypeEnum.PafDraft or
            OpportunityAttachmentTypeEnum.Memorando or OpportunityAttachmentTypeEnum.DrmsAprovado => OpportunityRequestStepEnum.RiscoDrms,
            _ => OpportunityRequestStepEnum.OrcamentoPaf
        };

        public async Task<AttachmentResultDto> UploadAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type, AttachmentUploadDto upload, OpportunityUserContext user)
        {
            if (!Enum.IsDefined(typeof(OpportunityAttachmentTypeEnum), type))
                return new AttachmentResultDto { Success = false, Message = "Tipo de anexo inválido." };

            var request = await _repository.GetAggregateAsync(opportunityRequestId);
            if (request == null || !CanAccess(request, user))
                return new AttachmentResultDto { Success = false, Message = "Solicitação não encontrada." };

            var step = StepOfAttachment(type);
            if (!StepFlowPolicy.IsApplicable(step, request.UsesExistingDrms) || !StepFlowPolicy.CanOpen(step, request.CurrentStep, request.UsesExistingDrms))
                return new AttachmentResultDto { Success = false, Message = $"A etapa {StepFlowPolicy.Labels[step]} não está liberada." };

            var fileName = Path.GetFileName(upload?.FileName ?? string.Empty);
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(fileName) || !OpportunityRequestLimits.AllowedAttachmentExtensions.Contains(extension))
                return new AttachmentResultDto { Success = false, Message = "Formato não aceito. Envie PDF, JPG ou PNG." };

            byte[] content;
            try
            {
                content = Convert.FromBase64String(upload!.Base64Content ?? string.Empty);
            }
            catch (FormatException)
            {
                return new AttachmentResultDto { Success = false, Message = "Arquivo inválido." };
            }

            if (content.Length == 0)
                return new AttachmentResultDto { Success = false, Message = "O arquivo está vazio." };
            if (content.Length > OpportunityRequestLimits.MaxAttachmentBytes)
                return new AttachmentResultDto { Success = false, Message = "O arquivo excede o limite de 10 MB." };

            var detectedType = DetectContentType(content);
            if (detectedType == null || !MatchesExtension(detectedType, extension))
                return new AttachmentResultDto { Success = false, Message = "O conteúdo do arquivo não corresponde a um PDF, JPG ou PNG válido." };

            var attachment = new OpportunityRequestAttachment
            {
                OpportunityRequestId = opportunityRequestId,
                AttachmentType = type,
                FileName = Truncate(fileName, 260)!,
                ContentType = detectedType,
                SizeBytes = content.LongLength,
                Content = content,
                UploadedByUserId = user.UserId,
                UploadedAt = DateTime.UtcNow
            };

            await _repository.ReplaceAttachmentAsync(attachment);
            request.ModifiedByUserId = user.UserId;
            request.ModifiedAt = attachment.UploadedAt;
            await _unitOfWork.SaveChangesAsync();

            return new AttachmentResultDto
            {
                Success = true,
                Message = "Arquivo anexado.",
                Attachment = new AttachmentInfoDto
                {
                    AttachmentType = type,
                    FileName = attachment.FileName,
                    ContentType = attachment.ContentType,
                    SizeBytes = attachment.SizeBytes,
                    UploadedByUserId = attachment.UploadedByUserId,
                    UploadedAt = attachment.UploadedAt
                }
            };
        }

        public async Task<AttachmentContentDto?> GetAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type, OpportunityUserContext user)
        {
            var request = await _repository.GetAggregateAsync(opportunityRequestId);
            if (request == null || !CanAccess(request, user)) return null;

            var attachment = await _repository.GetAttachmentAsync(opportunityRequestId, type);
            if (attachment == null) return null;

            return new AttachmentContentDto
            {
                FileName = attachment.FileName,
                ContentType = attachment.ContentType,
                Base64Content = Convert.ToBase64String(attachment.Content)
            };
        }

        public async Task<AttachmentResultDto> DeleteAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type, OpportunityUserContext user)
        {
            var request = await _repository.GetAggregateAsync(opportunityRequestId);
            if (request == null || !CanAccess(request, user))
                return new AttachmentResultDto { Success = false, Message = "Solicitação não encontrada." };

            var step = StepOfAttachment(type);
            if (!StepFlowPolicy.CanOpen(step, request.CurrentStep, request.UsesExistingDrms))
                return new AttachmentResultDto { Success = false, Message = $"A etapa {StepFlowPolicy.Labels[step]} não está liberada." };

            var removed = await _repository.RemoveAttachmentAsync(opportunityRequestId, type);
            if (!removed) return new AttachmentResultDto { Success = false, Message = "Anexo não encontrado." };

            request.ModifiedByUserId = user.UserId;
            request.ModifiedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
            return new AttachmentResultDto { Success = true, Message = "Anexo removido." };
        }

        /// <summary>Confere a assinatura do arquivo (não confia na extensão/Content-Type enviados).</summary>
        private static string? DetectContentType(byte[] c)
        {
            if (c.Length >= 5 && c[0] == 0x25 && c[1] == 0x50 && c[2] == 0x44 && c[3] == 0x46 && c[4] == 0x2D) return "application/pdf";
            if (c.Length >= 8 && c[0] == 0x89 && c[1] == 0x50 && c[2] == 0x4E && c[3] == 0x47 && c[4] == 0x0D && c[5] == 0x0A && c[6] == 0x1A && c[7] == 0x0A) return "image/png";
            if (c.Length >= 3 && c[0] == 0xFF && c[1] == 0xD8 && c[2] == 0xFF) return "image/jpeg";
            return null;
        }

        private static bool MatchesExtension(string contentType, string extension) => contentType switch
        {
            "application/pdf" => extension == ".pdf",
            "image/png" => extension == ".png",
            "image/jpeg" => extension is ".jpg" or ".jpeg",
            _ => false
        };

        #endregion

        #region Montagem da tela

        private async Task<OpportunityRequestViewDto> BuildViewAsync(
            OpportunityRequest request,
            OpportunityUserContext user,
            IReadOnlyList<OpportunityLookup>? lookups = null,
            IReadOnlyList<AttachmentInfo>? attachments = null)
        {
            lookups ??= await _lookupRepository.GetActiveAsync(OpportunityLookupCategory.StageRequiredField);
            attachments ??= await _repository.GetAttachmentsInfoAsync(request.OpportunityRequestId);

            var completed = request.GetCompletedSteps();
            var unlocked = request.BasicInfo?.AdvancedStagesUnlocked == true;
            var extraByStage = ExtraRequiredByStage(lookups);

            var personIds = OpportunityRequestMapper.ReferencedUserIds(request)
                .Concat(attachments.Select(a => a.UploadedByUserId))
                .Distinct()
                .ToList();
            var people = personIds.Count == 0 ? Array.Empty<PersonInfo>() : await _people.GetByIdsAsync(personIds);

            return new OpportunityRequestViewDto
            {
                Request = OpportunityRequestMapper.ToDto(request),
                IsHub = user.IsHub,
                AllowAlphanumericCnpj = _settings.AllowAlphanumericCnpj,
                Steps = StepFlowPolicy.Ordered.Select(s => new StepStateDto
                {
                    Step = s,
                    Label = StepFlowPolicy.Labels[s],
                    Applicable = StepFlowPolicy.IsApplicable(s, request.UsesExistingDrms),
                    Completed = completed.Contains(s),
                    CanOpen = s == OpportunityRequestStepEnum.DadosGerais || StepFlowPolicy.CanOpen(s, request.CurrentStep, request.UsesExistingDrms),
                    NotApplicableReason = StepFlowPolicy.IsApplicable(s, request.UsesExistingDrms)
                        ? null
                        : "Não aplicável: será utilizado um DRMS existente."
                }).ToList(),
                People = people.Select(OpportunityRequestMapper.ToDto).ToList(),
                Attachments = attachments.Select(OpportunityRequestMapper.ToDto).ToList(),
                Stages = Enum.GetValues<OpportunityStageEnum>().Select(s => new StageOptionDto
                {
                    Stage = s,
                    Label = StagePolicy.Labels[s],
                    Probability = StagePolicy.Probability(s) ?? 0,
                    Enabled = StagePolicy.IsAvailable(s, unlocked),
                    IsClosed = StagePolicy.IsClosed(s),
                    RequiresCompetitor = StagePolicy.RequiresCompetitor(s)
                }).ToList(),
                RequiredFieldsByStage = Enum.GetValues<OpportunityStageEnum>().ToDictionary(
                    s => ((int)s).ToString(),
                    s => StagePolicy.RequiredFields(s, extraByStage.TryGetValue(s, out var extra) ? extra : null)
                        .Select(OpportunityRequestValidator.BasicFieldKey)
                        .ToList()),
                HubStatusOptions = Enum.GetValues<HubStatusFieldEnum>().ToDictionary(
                    f => f.ToString(),
                    f => HubStatusCatalog.AllowedFor(f)
                        .Select(v => new OptionDto { Value = ((int)v).ToString(), Text = HubStatusCatalog.Labels[v] })
                        .ToList()),
                DccsRequired = OpportunityRequestValidator.IsDccsRequired(request),
                PmrAttachmentRequired = RiskPolicy.RequiresPmrAttachment(RiskPolicy.FinalRisk(request.Risk?.ClientRisk, request.Risk?.WorkRisk))
            };
        }

        private OpportunityValidationContext BuildValidationContext(OpportunityUserContext user, IReadOnlyList<OpportunityLookup> lookups, IReadOnlyList<AttachmentInfo> attachments)
        {
            var index = lookups
                .GroupBy(l => l.Category, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            return new OpportunityValidationContext
            {
                IsHub = user.IsHub,
                AllowAlphanumericCnpj = _settings.AllowAlphanumericCnpj,
                AttachmentsPresent = attachments.Select(a => a.AttachmentType).ToHashSet(),
                ExtraRequiredByStage = ExtraRequiredByStage(lookups),
                L3Descriptions = index.TryGetValue(OpportunityLookupCategory.L3, out var l3)
                    ? l3.GroupBy(x => x.Code, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First().Description, StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, string>(),
                IsValidLookup = (category, parent, code) =>
                    index.TryGetValue(category, out var items) &&
                    items.Any(i => string.Equals(i.Code, code, StringComparison.OrdinalIgnoreCase) &&
                                   (string.IsNullOrWhiteSpace(parent) || string.Equals(i.ParentCode, parent, StringComparison.OrdinalIgnoreCase)))
            };
        }

        private static Dictionary<OpportunityStageEnum, IReadOnlyCollection<string>> ExtraRequiredByStage(IEnumerable<OpportunityLookup> lookups) =>
            lookups
                .Where(l => string.Equals(l.Category, OpportunityLookupCategory.StageRequiredField, StringComparison.OrdinalIgnoreCase))
                .Select(l => new { Ok = int.TryParse(l.ParentCode, out var stage) && Enum.IsDefined(typeof(OpportunityStageEnum), stage), Stage = (OpportunityStageEnum)(int.TryParse(l.ParentCode, out var s2) ? s2 : 0), l.Code })
                .Where(x => x.Ok)
                .GroupBy(x => x.Stage)
                .ToDictionary(g => g.Key, g => (IReadOnlyCollection<string>)g.Select(x => x.Code).Distinct(StringComparer.OrdinalIgnoreCase).ToList());

        #endregion

        #region Helpers

        /// <summary>HUB acessa todas; demais usuários, as que criaram ou em que foram indicados.</summary>
        private static bool CanAccess(OpportunityRequest r, OpportunityUserContext user) =>
            user.IsHub || r.CreatedByUserId == user.UserId || OpportunityRequestMapper.ReferencedUserIds(r).Contains(user.UserId);

        private static SaveStepResultDto Fail(string message, List<FieldErrorDto>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors ?? new List<FieldErrorDto>() };

        private static string? Truncate(string? value, int max) =>
            value == null ? null : value.Length <= max ? value : value[..max];

        private static string StatusLabel(OpportunityRequestStatusEnum status) => status switch
        {
            OpportunityRequestStatusEnum.Rascunho => "Rascunho",
            OpportunityRequestStatusEnum.EmAndamento => "Em andamento",
            OpportunityRequestStatusEnum.Concluida => "Concluída",
            _ => status.ToString()
        };

        #endregion
    }
}
