using DataEntry.Opportunity.Application.DTOs.OpportunityRequests;
using DataEntry.Opportunity.Domain.Constants;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Enums;
using DataEntry.Opportunity.Domain.Interfaces.Gateways;
using DataEntry.Opportunity.Domain.Rules;

namespace DataEntry.Opportunity.Application.Services
{
    /// <summary>
    /// Conversões entidade ↔ DTO. A escrita é sempre por etapa (Apply*): só os campos da etapa
    /// salva são alterados, e campos exclusivos do HUB só são aplicados para usuários do HUB.
    /// </summary>
    internal static class OpportunityRequestMapper
    {
        #region Leitura

        public static OpportunityRequestDto ToDto(OpportunityRequest r)
        {
            var b = r.BasicInfo ?? new OpportunityRequestBasicInfo();
            var ss = r.SplitSettings ?? new OpportunityRequestSplitSettings();
            var k = r.Kyc ?? new OpportunityRequestKyc();
            var i = r.Independence ?? new OpportunityRequestIndependence();
            var rk = r.Risk ?? new OpportunityRequestRisk();
            var bd = r.Budget ?? new OpportunityRequestBudget();

            return new OpportunityRequestDto
            {
                OpportunityRequestId = r.OpportunityRequestId,
                Status = r.Status,
                CurrentStep = r.CurrentStep,
                CompletedSteps = r.GetCompletedSteps().ToList(),

                DocumentTypeId = r.DocumentTypeId,
                DocumentNumber = r.DocumentNumber,
                ClientName = r.ClientName,
                ClientLookupResult = r.ClientLookupResult,
                ClientLookupMessage = r.ClientLookupMessage,
                ClientLookupAt = r.ClientLookupAt,
                ClientLookupDocumentNumber = r.ClientLookupDocumentNumber,
                PortalClient = r.PortalClientId == null ? null : new PortalClientDto
                {
                    ClientId = r.PortalClientId.Value,
                    OrgId = r.PortalOrgId,
                    OrgName = r.PortalOrgName,
                    EntityName = r.PortalEntityName,
                    TaxId = r.PortalTaxId,
                    Address = r.PortalAddress,
                    City = r.PortalCity,
                    State = r.PortalState,
                    Gup = r.PortalGup,
                    Status = r.PortalClientStatus
                },
                ClientConfirmation = r.ClientConfirmation,
                ClientConfirmedByUserId = r.ClientConfirmedByUserId,
                ClientConfirmedAt = r.ClientConfirmedAt,
                UsesExistingDrms = r.UsesExistingDrms,
                ExistingDrmsNumber = r.ExistingDrmsNumber,
                GerenteSuplenteUserId = r.GerenteSuplenteUserId,
                SalesManagerUserId = r.SalesManagerUserId,
                SalesManagerPercentage = r.SalesManagerPercentage,
                SalesPartnerUserId = r.SalesPartnerUserId,
                SalesPartnerPercentage = r.SalesPartnerPercentage,
                GipCode = r.GipCode,
                HubRiscosUserId = r.HubRiscosUserId,
                HubRiscosChangedByUserId = r.HubRiscosChangedByUserId,
                HubRiscosChangedAt = r.HubRiscosChangedAt,
                HubFinanceUserId = r.HubFinanceUserId,
                HubFinanceChangedByUserId = r.HubFinanceChangedByUserId,
                HubFinanceChangedAt = r.HubFinanceChangedAt,

                BasicInfo = new BasicInfoDto
                {
                    OpportunityLeaderUserId = b.OpportunityLeaderUserId,
                    OpportunityName = b.OpportunityName,
                    OpportunityDescription = b.OpportunityDescription,
                    Stage = b.Stage,
                    Probability = StagePolicy.Probability(b.Stage),
                    AdvancedStagesUnlocked = b.AdvancedStagesUnlocked,
                    SourceOfOpportunityCode = b.SourceOfOpportunityCode,
                    OpportunityType = b.OpportunityType,
                    PredecessorOpportunityCode = b.PredecessorOpportunityCode,
                    // Account Name pré-preenchido com o cliente vinculado na etapa Dados Gerais.
                    AccountName = b.AccountName ?? r.PortalOrgName ?? r.ClientName,
                    EnglishAccountName = b.EnglishAccountName,
                    ClosedReasonCode = b.ClosedReasonCode,
                    ClosedComments = b.ClosedComments,
                    CompetitorCode = b.CompetitorCode,
                    ContractingCurrencyCode = b.ContractingCurrencyCode,
                    TotalGlobalOpportunityAmount = b.TotalGlobalOpportunityAmount,
                    IsRecurring = b.IsRecurring,
                    RecurringYears = b.RecurringYears,
                    EligibleForRenewal = b.EligibleForRenewal,
                    ExpectedCloseDate = b.ExpectedCloseDate,
                    ProjectStartDate = b.ProjectStartDate,
                    ProposalDueDate = b.ProposalDueDate,
                    ProjectEndDate = b.ProjectEndDate
                },
                Sgo = Codes(r, OpportunitySelectionCategory.Sgo),
                BillingArrangement = Codes(r, OpportunitySelectionCategory.BillingArrangement),
                RecurringYears = r.RecurringYears.OrderBy(y => y.YearNumber)
                    .Select(y => new RecurringYearDto { YearNumber = y.YearNumber, Amount = y.Amount }).ToList(),

                SplitSettings = new SplitSettingsDto
                {
                    IsParentFramework = ss.IsParentFramework,
                    IsChildFramework = ss.IsChildFramework,
                    ExpectedFrameworkAmount = ss.ExpectedFrameworkAmount,
                    FrameworkStartDate = ss.FrameworkStartDate,
                    FrameworkEndDate = ss.FrameworkEndDate,
                    FrameworkParentOpportunityCode = ss.FrameworkParentOpportunityCode,
                    AccessType = string.IsNullOrWhiteSpace(ss.AccessType) ? "Default" : ss.AccessType,
                    AccessTypeConfirmed = ss.AccessTypeConfirmed,
                    TagCode = ss.TagCode,
                    ReferredByUserId = ss.ReferredByUserId
                },
                Splits = r.Splits.OrderBy(s => s.SortOrder).Select(s => new SplitDto
                {
                    OpportunityRequestSplitId = s.OpportunityRequestSplitId,
                    SplitLeaderUserId = s.SplitLeaderUserId,
                    SplitManagerUserId = s.SplitManagerUserId,
                    L1Code = s.L1Code,
                    L2Code = s.L2Code,
                    L3Code = s.L3Code,
                    L4Code = s.L4Code,
                    LocalClientServiceLevelCode = s.LocalClientServiceLevelCode,
                    GeographyCode = s.GeographyCode,
                    Amount = s.Amount,
                    Percentage = s.Percentage,
                    AssetsInvolved = s.AssetsInvolved,
                    AssetsDetail = s.AssetsDetail,
                    AllianceInvolved = s.AllianceInvolved,
                    AllianceDetail = s.AllianceDetail
                }).ToList(),

                Kyc = new KycDto
                {
                    StatusDescription = k.StatusDescription,
                    BckStatus = k.BckStatus,
                    // GUP: preenchido automaticamente pelo cadastro do cliente, editável.
                    Gup = string.IsNullOrWhiteSpace(k.Gup) ? r.PortalGup : k.Gup,
                    BckRequestNumber = k.BckRequestNumber,
                    BckRequestDate = k.BckRequestDate,
                    BckCompletionDate = k.BckCompletionDate,
                    AnalystUserId = k.AnalystUserId
                },
                KycAdditionalClients = r.KycAdditionalClients.OrderBy(c => c.OpportunityRequestKycClientId)
                    .Select(c => new KycClientDto { CompanyName = c.CompanyName, DocumentTypeId = c.DocumentTypeId, DocumentNumber = c.DocumentNumber }).ToList(),
                KycAdditionalSearches = r.KycAdditionalSearches.OrderBy(c => c.OpportunityRequestKycSearchId)
                    .Select(c => new KycSearchDto { FullName = c.FullName, Role = c.Role }).ToList(),

                Independence = new IndependenceDto
                {
                    DescStatus = i.DescStatus,
                    SrmStatus = i.SrmStatus,
                    DccsStatus = i.DccsStatus,
                    Conditions = OpportunityRequestValidator.Conditions(r).ToList(),
                    NoConditionConfirmed = i.NoConditionConfirmed,
                    ClientInDesc = i.ClientInDesc,
                    LcspUserId = i.LcspUserId,
                    SrmLink = i.SrmLink,
                    DccsNumber = i.DccsNumber,
                    DccsStartDate = i.DccsStartDate,
                    DccsEndDate = i.DccsEndDate,
                    DccsAnalystUserId = i.DccsAnalystUserId,
                    DccsNotes = i.DccsNotes
                },
                Risk = new RiskDto
                {
                    PmrStatus = rk.PmrStatus,
                    DrmsStatus = rk.DrmsStatus,
                    ClientRisk = rk.ClientRisk,
                    WorkRisk = rk.WorkRisk,
                    FinalRisk = RiskPolicy.FinalRisk(rk.ClientRisk, rk.WorkRisk),
                    DrmsNumber = rk.DrmsNumber,
                    DrmsStartDate = rk.DrmsStartDate,
                    DrmsCompletionDate = rk.DrmsCompletionDate,
                    DrmsAnalystUserId = rk.DrmsAnalystUserId,
                    Notes = rk.Notes
                },
                Budget = new BudgetDto
                {
                    PropostaStatus = bd.PropostaStatus,
                    PafStatus = bd.PafStatus,
                    EngagementStatus = bd.EngagementStatus,
                    PafSubmissionNumber = bd.PafSubmissionNumber,
                    EngagementNumber = bd.EngagementNumber,
                    ExpenseReimbursement = bd.ExpenseReimbursement,
                    Notes = bd.Notes
                },

                CreatedByUserId = r.CreatedByUserId,
                CreatedAt = r.CreatedAt,
                ModifiedByUserId = r.ModifiedByUserId,
                ModifiedAt = r.ModifiedAt
            };
        }

        public static AttachmentInfoDto ToDto(AttachmentInfo a) => new()
        {
            AttachmentType = a.AttachmentType,
            FileName = a.FileName,
            ContentType = a.ContentType,
            SizeBytes = a.SizeBytes,
            UploadedByUserId = a.UploadedByUserId,
            UploadedAt = a.UploadedAt
        };

        public static PersonDto ToDto(PersonInfo p) => new()
        {
            UserId = p.UserId,
            Name = p.Name,
            Email = p.Email,
            IsActive = p.IsActive
        };

        private static List<string> Codes(OpportunityRequest r, string category) =>
            r.Selections.Where(s => s.Category == category).OrderBy(s => s.OpportunityRequestSelectionId).Select(s => s.Code).ToList();

        /// <summary>Todos os usuários referenciados pela solicitação (para exibir nome e e-mail).</summary>
        public static IEnumerable<int> ReferencedUserIds(OpportunityRequest r)
        {
            var ids = new List<int?>
            {
                r.CreatedByUserId, r.ModifiedByUserId, r.ClientConfirmedByUserId,
                r.GerenteSuplenteUserId, r.SalesManagerUserId, r.SalesPartnerUserId,
                r.HubRiscosUserId, r.HubRiscosChangedByUserId, r.HubFinanceUserId, r.HubFinanceChangedByUserId,
                r.BasicInfo?.OpportunityLeaderUserId, r.SplitSettings?.ReferredByUserId,
                r.Kyc?.AnalystUserId, r.Independence?.LcspUserId, r.Independence?.DccsAnalystUserId,
                r.Risk?.DrmsAnalystUserId
            };
            ids.AddRange(r.Splits.SelectMany(s => new[] { s.SplitLeaderUserId, s.SplitManagerUserId }));
            return ids.Where(id => id.HasValue && id.Value > 0).Select(id => id!.Value).Distinct();
        }

        #endregion

        #region Escrita por etapa

        public static void ApplyDadosGerais(OpportunityRequest r, OpportunityRequestDto d, OpportunityUserContext user, bool allowAlphanumericCnpj, DateTime now)
        {
            var normalized = DocumentNumberRules.Normalize(d.DocumentTypeId, d.DocumentNumber, allowAlphanumericCnpj);
            var documentChanged = r.DocumentTypeId != d.DocumentTypeId ||
                                  !string.Equals(r.DocumentNumber ?? string.Empty, normalized, StringComparison.OrdinalIgnoreCase);

            r.DocumentTypeId = d.DocumentTypeId;
            r.DocumentNumber = NullIfEmpty(normalized);
            r.ClientName = NullIfEmpty(d.ClientName);

            // Documento alterado após a consulta: invalida a consulta e a confirmação.
            if (documentChanged && r.ClientLookupResult != ClientLookupResultEnum.NaoConsultado)
                ResetClientLookup(r);

            // DRMS (itens 7.2 a 7.4).
            var previousDrms = r.UsesExistingDrms;
            r.UsesExistingDrms = d.UsesExistingDrms;
            r.ExistingDrmsNumber = d.UsesExistingDrms == true ? NullIfEmpty(d.ExistingDrmsNumber) : null;

            if (previousDrms != r.UsesExistingDrms)
                RecalculateFlow(r, now);

            // Pessoas.
            r.GerenteSuplenteUserId = d.GerenteSuplenteUserId;
            r.SalesManagerUserId = d.SalesManagerUserId;
            r.SalesManagerPercentage = d.SalesManagerPercentage;
            r.SalesPartnerUserId = d.SalesPartnerUserId;
            r.SalesPartnerPercentage = d.SalesPartnerPercentage;
            r.GipCode = NullIfEmpty(d.GipCode);

            if (user.IsHub)
            {
                if (r.HubRiscosUserId != d.HubRiscosUserId)
                {
                    r.HubRiscosUserId = d.HubRiscosUserId;
                    r.HubRiscosChangedByUserId = user.UserId;
                    r.HubRiscosChangedAt = now;
                }

                if (r.HubFinanceUserId != d.HubFinanceUserId)
                {
                    r.HubFinanceUserId = d.HubFinanceUserId;
                    r.HubFinanceChangedByUserId = user.UserId;
                    r.HubFinanceChangedAt = now;
                }
            }
        }

        public static void ResetClientLookup(OpportunityRequest r)
        {
            r.ClientLookupResult = ClientLookupResultEnum.NaoConsultado;
            r.ClientLookupMessage = null;
            r.ClientLookupAt = null;
            r.ClientLookupDocumentNumber = null;
            ClearPortalClient(r);
            r.ClientConfirmation = ClientConfirmationEnum.Pendente;
            r.ClientConfirmedAt = null;
            r.ClientConfirmedByUserId = null;
        }

        public static void ClearPortalClient(OpportunityRequest r)
        {
            r.PortalClientId = null;
            r.PortalOrgId = null;
            r.PortalOrgName = null;
            r.PortalEntityName = null;
            r.PortalTaxId = null;
            r.PortalAddress = null;
            r.PortalCity = null;
            r.PortalState = null;
            r.PortalGup = null;
            r.PortalClientStatus = null;
        }

        /// <summary>Recalcula a sequência obrigatória quando a resposta do DRMS muda.</summary>
        public static void RecalculateFlow(OpportunityRequest r, DateTime now)
        {
            var completed = r.GetCompletedSteps();
            r.CurrentStep = StepFlowPolicy.RecalculateCurrent(completed, r.UsesExistingDrms);

            var allDone = StepFlowPolicy.AllApplicableCompleted(completed, r.UsesExistingDrms);
            if (r.Status == OpportunityRequestStatusEnum.Concluida && !allDone)
            {
                r.Status = OpportunityRequestStatusEnum.EmAndamento;
                r.CompletedAt = null;
            }
            else if (r.Status != OpportunityRequestStatusEnum.Concluida && allDone && completed.Count > 0)
            {
                r.Status = OpportunityRequestStatusEnum.Concluida;
                r.CompletedAt = now;
            }
        }

        public static void ApplyBasicInfo(OpportunityRequest r, OpportunityRequestDto d)
        {
            var b = r.BasicInfo ??= new OpportunityRequestBasicInfo { OpportunityRequestId = r.OpportunityRequestId };
            var src = d.BasicInfo ?? new BasicInfoDto();

            b.OpportunityLeaderUserId = src.OpportunityLeaderUserId;
            b.OpportunityName = NullIfEmpty(src.OpportunityName);
            b.OpportunityDescription = NullIfEmpty(src.OpportunityDescription);
            b.Stage = src.Stage;
            b.Probability = StagePolicy.Probability(src.Stage);
            b.SourceOfOpportunityCode = NullIfEmpty(src.SourceOfOpportunityCode);

            b.OpportunityType = src.OpportunityType;
            b.PredecessorOpportunityCode = src.OpportunityType is OpportunityTypeEnum.Renew or OpportunityTypeEnum.Expand
                ? NullIfEmpty(src.PredecessorOpportunityCode)
                : null;

            b.AccountName = NullIfEmpty(src.AccountName);
            b.EnglishAccountName = NullIfEmpty(src.EnglishAccountName);

            if (StagePolicy.IsClosed(src.Stage))
            {
                b.ClosedReasonCode = NullIfEmpty(src.ClosedReasonCode);
                b.ClosedComments = NullIfEmpty(src.ClosedComments);
            }
            else
            {
                b.ClosedReasonCode = null;
                b.ClosedComments = null;
            }

            b.CompetitorCode = StagePolicy.RequiresCompetitor(src.Stage) ? NullIfEmpty(src.CompetitorCode) : null;

            b.ContractingCurrencyCode = NullIfEmpty(src.ContractingCurrencyCode);
            b.TotalGlobalOpportunityAmount = src.TotalGlobalOpportunityAmount;
            b.EligibleForRenewal = src.EligibleForRenewal;
            b.ExpectedCloseDate = src.ExpectedCloseDate?.Date;
            b.ProjectStartDate = src.ProjectStartDate?.Date;
            b.ProposalDueDate = src.ProposalDueDate?.Date;
            b.ProjectEndDate = src.ProjectEndDate?.Date;

            // Recurring: anos e um valor por ano (RN-12..RN-16).
            b.IsRecurring = src.IsRecurring;
            if (src.IsRecurring == true)
            {
                b.RecurringYears = src.RecurringYears;
                var years = Math.Clamp(src.RecurringYears ?? 0, 0, OpportunityRequestLimits.MaxRecurringYears);

                foreach (var extra in r.RecurringYears.Where(y => y.YearNumber > years || y.YearNumber < 1).ToList())
                    r.RecurringYears.Remove(extra);

                for (var year = 1; year <= years; year++)
                {
                    var amount = d.RecurringYears?.FirstOrDefault(y => y.YearNumber == year)?.Amount;
                    var row = r.RecurringYears.FirstOrDefault(y => y.YearNumber == year);
                    if (row == null)
                        r.RecurringYears.Add(new OpportunityRequestRecurringYear { OpportunityRequestId = r.OpportunityRequestId, YearNumber = year, Amount = amount });
                    else
                        row.Amount = amount;
                }
            }
            else
            {
                b.RecurringYears = null;
                r.RecurringYears.Clear();
            }

            ReplaceSelections(r, OpportunitySelectionCategory.Sgo, d.Sgo);
            ReplaceSelections(r, OpportunitySelectionCategory.BillingArrangement, d.BillingArrangement);

            // Total alterado → recalcula o Split Percentage.
            RecalculateSplitPercentages(r);
        }

        public static void ApplySplit(OpportunityRequest r, OpportunityRequestDto d)
        {
            var s = r.SplitSettings ??= new OpportunityRequestSplitSettings { OpportunityRequestId = r.OpportunityRequestId };
            var src = d.SplitSettings ?? new SplitSettingsDto();

            s.IsParentFramework = src.IsParentFramework;
            s.IsChildFramework = src.IsChildFramework;

            if (src.IsParentFramework == true)
            {
                s.ExpectedFrameworkAmount = src.ExpectedFrameworkAmount;
                s.FrameworkStartDate = src.FrameworkStartDate?.Date;
                s.FrameworkEndDate = src.FrameworkEndDate?.Date;
            }
            else
            {
                s.ExpectedFrameworkAmount = null;
                s.FrameworkStartDate = null;
                s.FrameworkEndDate = null;
            }

            s.FrameworkParentOpportunityCode = src.IsChildFramework == true ? NullIfEmpty(src.FrameworkParentOpportunityCode) : null;

            s.AccessType = "Default";
            s.AccessTypeConfirmed = src.AccessTypeConfirmed;
            s.TagCode = NullIfEmpty(src.TagCode);
            s.ReferredByUserId = string.Equals(s.TagCode, "GIP", StringComparison.OrdinalIgnoreCase) ? src.ReferredByUserId : null;

            // Sincroniza as splits pelo Id (inclusão, alteração e exclusão).
            var incoming = d.Splits ?? new List<SplitDto>();
            var keepIds = incoming.Where(x => x.OpportunityRequestSplitId > 0).Select(x => x.OpportunityRequestSplitId!.Value).ToHashSet();
            foreach (var removed in r.Splits.Where(x => !keepIds.Contains(x.OpportunityRequestSplitId)).ToList())
                r.Splits.Remove(removed);

            for (var idx = 0; idx < incoming.Count; idx++)
            {
                var item = incoming[idx];
                var split = item.OpportunityRequestSplitId > 0
                    ? r.Splits.FirstOrDefault(x => x.OpportunityRequestSplitId == item.OpportunityRequestSplitId)
                    : null;

                if (split == null)
                {
                    split = new OpportunityRequestSplit { OpportunityRequestId = r.OpportunityRequestId };
                    r.Splits.Add(split);
                }

                split.SortOrder = idx;
                split.SplitLeaderUserId = item.SplitLeaderUserId;
                split.SplitManagerUserId = item.SplitManagerUserId;
                split.L1Code = NullIfEmpty(item.L1Code);
                split.L2Code = NullIfEmpty(item.L2Code);
                split.L3Code = NullIfEmpty(item.L3Code);
                split.L4Code = NullIfEmpty(item.L4Code);
                split.LocalClientServiceLevelCode = NullIfEmpty(item.LocalClientServiceLevelCode);
                split.GeographyCode = NullIfEmpty(item.GeographyCode);
                split.Amount = item.Amount;
                split.AssetsInvolved = item.AssetsInvolved;
                split.AssetsDetail = item.AssetsInvolved == true ? NullIfEmpty(item.AssetsDetail) : null;
                split.AllianceInvolved = item.AllianceInvolved;
                split.AllianceDetail = item.AllianceInvolved == true ? NullIfEmpty(item.AllianceDetail) : null;
            }

            RecalculateSplitPercentages(r);
        }

        public static void RecalculateSplitPercentages(OpportunityRequest r)
        {
            var total = r.BasicInfo?.TotalGlobalOpportunityAmount;
            foreach (var split in r.Splits)
                split.Percentage = SplitPolicy.Percentage(split.Amount, total);
        }

        public static void ApplyRelated(OpportunityRequest r, OpportunityRequestDto d)
        {
            var b = r.BasicInfo ??= new OpportunityRequestBasicInfo { OpportunityRequestId = r.OpportunityRequestId };
            b.CompetitorCode = StagePolicy.RequiresCompetitor(b.Stage) ? NullIfEmpty(d.BasicInfo?.CompetitorCode) : null;
        }

        public static void ApplyKyc(OpportunityRequest r, OpportunityRequestDto d, OpportunityUserContext user, bool allowAlphanumericCnpj)
        {
            var k = r.Kyc ??= new OpportunityRequestKyc { OpportunityRequestId = r.OpportunityRequestId };
            var src = d.Kyc ?? new KycDto();

            if (user.IsHub)
            {
                k.StatusDescription = NullIfEmpty(src.StatusDescription);
                k.BckStatus = src.BckStatus;
            }

            k.Gup = NullIfEmpty(src.Gup);
            k.BckRequestNumber = NullIfEmpty(src.BckRequestNumber);
            k.BckRequestDate = src.BckRequestDate?.Date;
            k.BckCompletionDate = src.BckCompletionDate?.Date;
            k.AnalystUserId = src.AnalystUserId;

            r.KycAdditionalClients.Clear();
            foreach (var c in d.KycAdditionalClients ?? new List<KycClientDto>())
            {
                r.KycAdditionalClients.Add(new OpportunityRequestKycClient
                {
                    OpportunityRequestId = r.OpportunityRequestId,
                    CompanyName = NullIfEmpty(c.CompanyName),
                    DocumentTypeId = c.DocumentTypeId,
                    DocumentNumber = NullIfEmpty(DocumentNumberRules.Normalize(c.DocumentTypeId, c.DocumentNumber, allowAlphanumericCnpj))
                });
            }

            r.KycAdditionalSearches.Clear();
            foreach (var p in d.KycAdditionalSearches ?? new List<KycSearchDto>())
            {
                r.KycAdditionalSearches.Add(new OpportunityRequestKycSearch
                {
                    OpportunityRequestId = r.OpportunityRequestId,
                    FullName = NullIfEmpty(p.FullName),
                    Role = NullIfEmpty(p.Role)
                });
            }
        }

        public static void ApplyIndependence(OpportunityRequest r, OpportunityRequestDto d, OpportunityUserContext user)
        {
            var i = r.Independence ??= new OpportunityRequestIndependence { OpportunityRequestId = r.OpportunityRequestId };
            var src = d.Independence ?? new IndependenceDto();

            if (user.IsHub)
            {
                i.DescStatus = src.DescStatus;
                i.SrmStatus = src.SrmStatus;
                i.DccsStatus = src.DccsStatus;
            }

            var conditions = (src.Conditions ?? new List<IndependenceConditionEnum>()).Distinct().ToList();
            ReplaceSelections(r, OpportunitySelectionCategory.IndependenceCondition, conditions.Select(c => ((int)c).ToString()));

            var onlyNone = conditions.Count == 1 && conditions[0] == IndependenceConditionEnum.NenhumaSeAplica;
            i.NoConditionConfirmed = onlyNone && src.NoConditionConfirmed;

            i.ClientInDesc = src.ClientInDesc;
            if (src.ClientInDesc == true)
            {
                i.LcspUserId = src.LcspUserId;
                i.SrmLink = NullIfEmpty(src.SrmLink);
            }
            else
            {
                i.LcspUserId = null;
                i.SrmLink = null;
            }

            if (OpportunityRequestValidator.IsDccsRequired(r))
            {
                i.DccsNumber = NullIfEmpty(src.DccsNumber);
                i.DccsStartDate = src.DccsStartDate?.Date;
                i.DccsEndDate = src.DccsEndDate?.Date;
                i.DccsAnalystUserId = src.DccsAnalystUserId;
                i.DccsNotes = NullIfEmpty(src.DccsNotes);
            }
            else
            {
                i.DccsNumber = null;
                i.DccsStartDate = null;
                i.DccsEndDate = null;
                i.DccsAnalystUserId = null;
                i.DccsNotes = null;
            }
        }

        public static void ApplyRisk(OpportunityRequest r, OpportunityRequestDto d, OpportunityUserContext user)
        {
            var k = r.Risk ??= new OpportunityRequestRisk { OpportunityRequestId = r.OpportunityRequestId };
            var src = d.Risk ?? new RiskDto();

            if (user.IsHub)
            {
                k.PmrStatus = src.PmrStatus;
                k.DrmsStatus = src.DrmsStatus;
            }

            k.ClientRisk = src.ClientRisk;
            k.WorkRisk = src.WorkRisk;
            k.FinalRisk = RiskPolicy.FinalRisk(src.ClientRisk, src.WorkRisk);
            k.DrmsNumber = NullIfEmpty(src.DrmsNumber);
            k.DrmsStartDate = src.DrmsStartDate?.Date;
            k.DrmsCompletionDate = src.DrmsCompletionDate?.Date;
            k.DrmsAnalystUserId = src.DrmsAnalystUserId;
            k.Notes = NullIfEmpty(src.Notes);
        }

        public static void ApplyBudget(OpportunityRequest r, OpportunityRequestDto d, OpportunityUserContext user)
        {
            var b = r.Budget ??= new OpportunityRequestBudget { OpportunityRequestId = r.OpportunityRequestId };
            var src = d.Budget ?? new BudgetDto();

            if (user.IsHub)
            {
                b.PropostaStatus = src.PropostaStatus;
                b.PafStatus = src.PafStatus;
                b.EngagementStatus = src.EngagementStatus;
                b.EngagementNumber = NullIfEmpty(src.EngagementNumber);
            }

            b.PafSubmissionNumber = NullIfEmpty(src.PafSubmissionNumber);
            b.ExpenseReimbursement = src.ExpenseReimbursement;
            b.Notes = NullIfEmpty(src.Notes);
        }

        private static void ReplaceSelections(OpportunityRequest r, string category, IEnumerable<string>? codes)
        {
            var wanted = (codes ?? Enumerable.Empty<string>())
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var removed in r.Selections.Where(s => s.Category == category && !wanted.Contains(s.Code, StringComparer.OrdinalIgnoreCase)).ToList())
                r.Selections.Remove(removed);

            foreach (var code in wanted.Where(c => !r.Selections.Any(s => s.Category == category && string.Equals(s.Code, c, StringComparison.OrdinalIgnoreCase))))
                r.Selections.Add(new OpportunityRequestSelection { OpportunityRequestId = r.OpportunityRequestId, Category = category, Code = code });
        }

        public static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        #endregion
    }
}
