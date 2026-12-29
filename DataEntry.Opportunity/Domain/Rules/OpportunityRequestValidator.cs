using DataEntry.Opportunity.Domain.Constants;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Enums;
using System.Text.RegularExpressions;

namespace DataEntry.Opportunity.Domain.Rules
{
    public enum ValidationModeEnum
    {
        /// <summary>Salvar Rascunho: não exige obrigatórios, só bloqueia valores inválidos.</summary>
        Draft = 1,

        /// <summary>Continuar: executa todas as validações da etapa (RN-17).</summary>
        Continue = 2
    }

    /// <summary>Field = chave do campo na tela (atributo data-field) para destaque.</summary>
    public sealed record ValidationError(string Field, string Message);

    /// <summary>Dados externos ao agregado necessários para validar.</summary>
    public sealed class OpportunityValidationContext
    {
        public bool IsHub { get; init; }

        public bool AllowAlphanumericCnpj { get; init; }

        public ISet<OpportunityAttachmentTypeEnum> AttachmentsPresent { get; init; } = new HashSet<OpportunityAttachmentTypeEnum>();

        /// <summary>Complemento da matriz Stage × obrigatórios (lookup STAGE_REQUIRED_FIELD).</summary>
        public IReadOnlyDictionary<OpportunityStageEnum, IReadOnlyCollection<string>> ExtraRequiredByStage { get; init; } =
            new Dictionary<OpportunityStageEnum, IReadOnlyCollection<string>>();

        /// <summary>Descrições de L3 (para detectar M&amp;A).</summary>
        public IReadOnlyDictionary<string, string> L3Descriptions { get; init; } = new Dictionary<string, string>();

        /// <summary>Códigos ativos por categoria de lookup (para rejeitar texto livre fora das opções).</summary>
        public Func<string, string?, string, bool> IsValidLookup { get; init; } = (_, _, _) => true;
    }

    /// <summary>
    /// Validações por etapa. Opera sobre o agregado já com os dados da tela aplicados.
    /// Permissões do HUB são verificadas antes (no serviço), comparando com o valor gravado.
    /// </summary>
    public static class OpportunityRequestValidator
    {
        public static IReadOnlyList<ValidationError> Validate(
            OpportunityRequest request,
            OpportunityRequestStepEnum step,
            ValidationModeEnum mode,
            OpportunityValidationContext ctx)
        {
            var errors = new List<ValidationError>();
            var strict = mode == ValidationModeEnum.Continue;

            switch (step)
            {
                case OpportunityRequestStepEnum.DadosGerais:
                    ValidateDadosGerais(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.BasicInformation:
                    ValidateBasicInfo(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.SplitInformation:
                    ValidateSplit(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.OpportunityDetails:
                    break; // Sem campos definidos no documento.
                case OpportunityRequestStepEnum.RelatedDetails:
                    ValidateRelated(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.KycBck:
                    ValidateKyc(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.Independencia:
                    ValidateIndependence(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.RiscoDrms:
                    ValidateRisk(request, strict, ctx, errors);
                    break;
                case OpportunityRequestStepEnum.OrcamentoPaf:
                    ValidateBudget(request, strict, ctx, errors);
                    break;
            }

            return errors;
        }

        #region Dados Gerais

        private static void ValidateDadosGerais(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            // Documento: formato inválido bloqueia até no rascunho (não aceitar documento inválido).
            if (!string.IsNullOrWhiteSpace(r.DocumentNumber) || strict)
            {
                var docError = DocumentNumberRules.Validate(r.DocumentTypeId, r.DocumentNumber, ctx.AllowAlphanumericCnpj);
                if (docError != null)
                    e.Add(new(r.DocumentTypeId == null ? "DocumentTypeId" : "DocumentNumber", docError));
            }

            if (strict && string.IsNullOrWhiteSpace(r.ClientName))
                e.Add(new("ClientName", "Informe o nome ou a razão social do cliente."));

            if (strict)
            {
                // Resultado da consulta ao Portal de Clientes.
                var normalized = DocumentNumberRules.Normalize(r.DocumentTypeId, r.DocumentNumber, ctx.AllowAlphanumericCnpj);
                var lookedUpSameDocument = string.Equals(normalized, r.ClientLookupDocumentNumber, StringComparison.OrdinalIgnoreCase);

                switch (r.ClientLookupResult)
                {
                    case ClientLookupResultEnum.NaoConsultado:
                        e.Add(new("ClientLookup", "Consulte o cliente no Portal de Clientes antes de continuar."));
                        break;
                    case ClientLookupResultEnum.NaoLocalizado:
                        e.Add(new("ClientLookup", "Cliente não localizado. Conclua o cadastro no Portal de Clientes e consulte novamente."));
                        break;
                    case ClientLookupResultEnum.DocumentoInvalido:
                        e.Add(new("DocumentNumber", "O Portal de Clientes rejeitou o documento informado."));
                        break;
                    case ClientLookupResultEnum.PortalIndisponivel:
                    case ClientLookupResultEnum.TempoExcedido:
                    case ClientLookupResultEnum.ErroIntegracao:
                        e.Add(new("ClientLookup", "Não foi possível validar o cadastro no Portal de Clientes. Tente consultar novamente."));
                        break;
                    case ClientLookupResultEnum.Localizado when !lookedUpSameDocument:
                        e.Add(new("ClientLookup", "O documento foi alterado após a consulta. Consulte o cliente novamente."));
                        break;
                    case ClientLookupResultEnum.Localizado:
                        if (r.ClientConfirmation == ClientConfirmationEnum.AtualizacaoSolicitada)
                            e.Add(new("ClientConfirmation", "Conclua a atualização cadastral no Portal de Clientes, consulte novamente e confirme os dados."));
                        else if (r.ClientConfirmation != ClientConfirmationEnum.Confirmado)
                            e.Add(new("ClientConfirmation", "Confirme que os dados da conta estão atualizados ou selecione Atualizar conta."));
                        break;
                }
            }

            // DRMS (RN-07 / RN-08).
            if (strict && r.UsesExistingDrms == null)
                e.Add(new("UsesExistingDrms", "Informe se será utilizado um DRMS existente."));

            if (r.UsesExistingDrms == true && strict && string.IsNullOrWhiteSpace(r.ExistingDrmsNumber))
                e.Add(new("ExistingDrmsNumber", "Informe o Número do DRMS."));

            if (!string.IsNullOrWhiteSpace(r.ExistingDrmsNumber) && !Regex.IsMatch(r.ExistingDrmsNumber.Trim(), @"^[A-Za-z0-9\-/\.]{1,50}$"))
                e.Add(new("ExistingDrmsNumber", "Número do DRMS contém caracteres inválidos."));

            // Percentuais (RN-12 / RN-13).
            ValidatePercentage(r.SalesManagerPercentage, "SalesManagerPercentage", "Percentual Sales Manager", e);
            ValidatePercentage(r.SalesPartnerPercentage, "SalesPartnerPercentage", "Percentual Sales Partner", e);

            if (strict)
            {
                if (r.SalesManagerPercentage.HasValue && r.SalesManagerUserId == null)
                    e.Add(new("SalesManagerUserId", "Selecione o Sales Manager do percentual informado."));
                if (r.SalesPartnerPercentage.HasValue && r.SalesPartnerUserId == null)
                    e.Add(new("SalesPartnerUserId", "Selecione o Sales Partner do percentual informado."));

                var hasManager = r.SalesManagerUserId != null;
                var hasPartner = r.SalesPartnerUserId != null;

                if (hasManager && !r.SalesManagerPercentage.HasValue)
                    e.Add(new("SalesManagerPercentage", "Informe o Percentual Sales Manager."));
                if (hasPartner && !r.SalesPartnerPercentage.HasValue)
                    e.Add(new("SalesPartnerPercentage", "Informe o Percentual Sales Partner."));

                if (hasManager && hasPartner && r.SalesManagerPercentage.HasValue && r.SalesPartnerPercentage.HasValue)
                {
                    var total = r.SalesManagerPercentage.Value + r.SalesPartnerPercentage.Value;
                    if (total != 100m)
                    {
                        var msg = $"A soma dos percentuais de Sales Manager e Sales Partner deve totalizar 100% (atual: {total:0.00}%).";
                        e.Add(new("SalesManagerPercentage", msg));
                        e.Add(new("SalesPartnerPercentage", msg));
                    }
                }
                else if (hasManager && !hasPartner && r.SalesManagerPercentage.HasValue && r.SalesManagerPercentage.Value != 100m)
                {
                    e.Add(new("SalesManagerPercentage", "Com apenas o Sales Manager informado, o percentual deve ser 100%."));
                }
                else if (hasPartner && !hasManager && r.SalesPartnerPercentage.HasValue && r.SalesPartnerPercentage.Value != 100m)
                {
                    e.Add(new("SalesPartnerPercentage", "Com apenas o Sales Partner informado, o percentual deve ser 100%."));
                }
            }

            if (!string.IsNullOrWhiteSpace(r.GipCode) && !ctx.IsValidLookup(OpportunityLookupCategory.Gip, null, r.GipCode))
                e.Add(new("GipCode", "Selecione uma opção válida de GIP."));
        }

        private static void ValidatePercentage(decimal? value, string field, string label, List<ValidationError> e)
        {
            if (!value.HasValue) return;
            if (value.Value < 0m || value.Value > 100m)
                e.Add(new(field, $"{label} deve estar entre 0% e 100%."));
            else if (decimal.Round(value.Value, 2) != value.Value)
                e.Add(new(field, $"{label} aceita no máximo duas casas decimais."));
        }

        #endregion

        #region Basic Information

        private static void ValidateBasicInfo(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var b = r.BasicInfo ?? new OpportunityRequestBasicInfo();

            if (b.Stage.HasValue && !StagePolicy.IsAvailable(b.Stage.Value, b.AdvancedStagesUnlocked))
                e.Add(new("BasicInfo.Stage", "Os estágios posteriores a Request to Propose ficam disponíveis após o primeiro salvamento válido em Request to Propose."));

            if (b.Stage.HasValue && b.Probability != StagePolicy.Probability(b.Stage))
                e.Add(new("BasicInfo.Probability", "Probability inconsistente com o Stage."));

            if (b.TotalGlobalOpportunityAmount.HasValue && b.TotalGlobalOpportunityAmount.Value < 0)
                e.Add(new("BasicInfo.TotalGlobalOpportunityAmount", "Total Global Opportunity Amount não pode ser negativo."));

            ValidateLookup(ctx, OpportunityLookupCategory.SourceOfOpportunity, null, b.SourceOfOpportunityCode, "BasicInfo.SourceOfOpportunityCode", "Source of Opportunity", e);
            ValidateLookup(ctx, OpportunityLookupCategory.Currency, null, b.ContractingCurrencyCode, "BasicInfo.ContractingCurrencyCode", "Contracting Currency", e);

            foreach (var s in r.Selections.Where(x => x.Category == OpportunitySelectionCategory.Sgo))
                ValidateLookup(ctx, OpportunityLookupCategory.Sgo, null, s.Code, "BasicInfo.Sgo", "SGO", e);
            foreach (var s in r.Selections.Where(x => x.Category == OpportunitySelectionCategory.BillingArrangement))
                ValidateLookup(ctx, OpportunityLookupCategory.BillingArrangement, null, s.Code, "BasicInfo.BillingArrangement", "Billing Arrangement", e);

            // Recurring (RN-12..RN-16).
            if (b.IsRecurring == true)
            {
                if (b.RecurringYears.HasValue && (b.RecurringYears < 1 || b.RecurringYears > OpportunityRequestLimits.MaxRecurringYears))
                    e.Add(new("BasicInfo.RecurringYears", $"A duração do contrato deve ser um número inteiro entre 1 e {OpportunityRequestLimits.MaxRecurringYears}."));

                foreach (var y in r.RecurringYears.Where(y => y.Amount.HasValue && y.Amount.Value < 0))
                    e.Add(new($"RecurringYears[{y.YearNumber}]", $"Valor do Ano {y.YearNumber} não pode ser negativo."));

                if (strict)
                {
                    if (!b.RecurringYears.HasValue)
                        e.Add(new("BasicInfo.RecurringYears", "Informe a quantidade de anos de duração do contrato."));

                    for (var year = 1; year <= (b.RecurringYears ?? 0) && year <= OpportunityRequestLimits.MaxRecurringYears; year++)
                    {
                        var item = r.RecurringYears.FirstOrDefault(y => y.YearNumber == year);
                        if (item?.Amount == null)
                            e.Add(new($"RecurringYears[{year}]", $"Informe o valor do Ano {year}."));
                    }
                }
            }

            // Datas: Expected Close ≤ Project Start ≤ Project End (bloqueiam o save no Jupiter).
            if (b.ExpectedCloseDate.HasValue && b.ProjectStartDate.HasValue && b.ProjectStartDate.Value.Date < b.ExpectedCloseDate.Value.Date)
                e.Add(new("BasicInfo.ProjectStartDate", "Project Start Date não pode ser anterior à Expected Close Date."));
            if (b.ProjectStartDate.HasValue && b.ProjectEndDate.HasValue && b.ProjectEndDate.Value.Date < b.ProjectStartDate.Value.Date)
                e.Add(new("BasicInfo.ProjectEndDate", "Project End Date não pode ser anterior à Project Start Date."));

            if (!strict) return;

            // Obrigatórios gerais + específicos do Stage (RN-04 / RN-12).
            var extra = b.Stage.HasValue && ctx.ExtraRequiredByStage.TryGetValue(b.Stage.Value, out var list) ? list : null;
            foreach (var field in StagePolicy.RequiredFields(b.Stage, extra))
            {
                if (IsBasicFieldEmpty(r, b, field))
                    e.Add(new(BasicFieldKey(field), $"{BasicFieldLabel(field)} é obrigatório."));
            }

            // Opportunity Type (RN-04 / RN-05).
            if (b.OpportunityType is OpportunityTypeEnum.Renew or OpportunityTypeEnum.Expand &&
                string.IsNullOrWhiteSpace(b.PredecessorOpportunityCode))
                e.Add(new("BasicInfo.PredecessorOpportunityCode", "Informe o Código da Opportunity Predecessora."));

            // Closed (RN-07..RN-11).
            if (StagePolicy.IsClosed(b.Stage))
            {
                if (string.IsNullOrWhiteSpace(b.ClosedReasonCode))
                    e.Add(new("BasicInfo.ClosedReasonCode", "Selecione o Motivo do encerramento."));
                else
                    ValidateLookup(ctx, OpportunityLookupCategory.ClosedReason, ((int)b.Stage!.Value).ToString(), b.ClosedReasonCode,
                        "BasicInfo.ClosedReasonCode", "Motivo", e);

                if (string.IsNullOrWhiteSpace(b.ClosedComments))
                    e.Add(new("BasicInfo.ClosedComments", "Informe os Comentários do encerramento."));

                if (StagePolicy.RequiresCompetitor(b.Stage) && string.IsNullOrWhiteSpace(b.CompetitorCode))
                    e.Add(new("BasicInfo.CompetitorCode", "Selecione o competidor para encerrar como Closed Won/Closed Lost."));
            }
        }

        private static bool IsBasicFieldEmpty(OpportunityRequest r, OpportunityRequestBasicInfo b, string field) => field switch
        {
            BasicInfoFields.OpportunityLeader => b.OpportunityLeaderUserId == null,
            BasicInfoFields.OpportunityName => string.IsNullOrWhiteSpace(b.OpportunityName),
            BasicInfoFields.OpportunityDescription => string.IsNullOrWhiteSpace(b.OpportunityDescription),
            BasicInfoFields.Stage => b.Stage == null,
            BasicInfoFields.SourceOfOpportunity => string.IsNullOrWhiteSpace(b.SourceOfOpportunityCode),
            BasicInfoFields.OpportunityType => b.OpportunityType == null,
            BasicInfoFields.AccountName => string.IsNullOrWhiteSpace(b.AccountName),
            BasicInfoFields.EnglishAccountName => string.IsNullOrWhiteSpace(b.EnglishAccountName),
            BasicInfoFields.ContractingCurrency => string.IsNullOrWhiteSpace(b.ContractingCurrencyCode),
            BasicInfoFields.TotalGlobalAmount => b.TotalGlobalOpportunityAmount == null,
            BasicInfoFields.BillingArrangement => !r.Selections.Any(s => s.Category == OpportunitySelectionCategory.BillingArrangement),
            BasicInfoFields.Sgo => !r.Selections.Any(s => s.Category == OpportunitySelectionCategory.Sgo),
            BasicInfoFields.Recurring => b.IsRecurring == null,
            BasicInfoFields.EligibleForRenewal => b.EligibleForRenewal == null,
            BasicInfoFields.ExpectedCloseDate => b.ExpectedCloseDate == null,
            BasicInfoFields.ProjectStartDate => b.ProjectStartDate == null,
            BasicInfoFields.ProposalDueDate => b.ProposalDueDate == null,
            BasicInfoFields.ProjectEndDate => b.ProjectEndDate == null,
            _ => false
        };

        public static string BasicFieldKey(string field) => field switch
        {
            BasicInfoFields.OpportunityLeader => "BasicInfo.OpportunityLeaderUserId",
            BasicInfoFields.SourceOfOpportunity => "BasicInfo.SourceOfOpportunityCode",
            BasicInfoFields.ContractingCurrency => "BasicInfo.ContractingCurrencyCode",
            BasicInfoFields.TotalGlobalAmount => "BasicInfo.TotalGlobalOpportunityAmount",
            BasicInfoFields.Recurring => "BasicInfo.IsRecurring",
            _ => "BasicInfo." + field
        };

        public static string BasicFieldLabel(string field) => field switch
        {
            BasicInfoFields.OpportunityLeader => "Opportunity Leader",
            BasicInfoFields.OpportunityName => "Opportunity Name",
            BasicInfoFields.OpportunityDescription => "Opportunity Description",
            BasicInfoFields.SourceOfOpportunity => "Source of Opportunity",
            BasicInfoFields.OpportunityType => "Opportunity Type",
            BasicInfoFields.AccountName => "Account Name",
            BasicInfoFields.EnglishAccountName => "English Account Name",
            BasicInfoFields.ContractingCurrency => "Contracting Currency",
            BasicInfoFields.TotalGlobalAmount => "Total Global Opportunity Amount",
            BasicInfoFields.BillingArrangement => "Billing Arrangement",
            BasicInfoFields.Sgo => "SGO",
            BasicInfoFields.Recurring => "Recurring",
            BasicInfoFields.EligibleForRenewal => "Eligible for Renewal",
            BasicInfoFields.ExpectedCloseDate => "Expected Close Date",
            BasicInfoFields.ProjectStartDate => "Project Start Date",
            BasicInfoFields.ProposalDueDate => "Proposal Due Date",
            BasicInfoFields.ProjectEndDate => "Project End Date",
            _ => field
        };

        #endregion

        #region Split Information

        private static void ValidateSplit(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var splits = r.Splits.OrderBy(s => s.SortOrder).ToList();
            var settings = r.SplitSettings ?? new OpportunityRequestSplitSettings();

            for (var i = 0; i < splits.Count; i++)
            {
                var s = splits[i];
                var p = $"Splits[{i}].";
                var n = $"Split {i + 1}";

                if (s.Amount.HasValue && s.Amount.Value < 0)
                    e.Add(new(p + "Amount", $"{n}: Split Amount não pode ser negativo."));

                ValidateLookup(ctx, OpportunityLookupCategory.L1, null, s.L1Code, p + "L1Code", $"{n}: L1", e);
                ValidateLookup(ctx, OpportunityLookupCategory.L2, s.L1Code, s.L2Code, p + "L2Code", $"{n}: L2", e);
                ValidateLookup(ctx, OpportunityLookupCategory.L3, s.L2Code, s.L3Code, p + "L3Code", $"{n}: L3", e);
                ValidateLookup(ctx, OpportunityLookupCategory.L4, s.L3Code, s.L4Code, p + "L4Code", $"{n}: L4", e);
                ValidateLookup(ctx, OpportunityLookupCategory.LocalClientServiceLevel, null, s.LocalClientServiceLevelCode, p + "LocalClientServiceLevelCode", $"{n}: Local Client Service Level", e);
                ValidateLookup(ctx, OpportunityLookupCategory.SplitGeography, null, s.GeographyCode, p + "GeographyCode", $"{n}: Split Geography", e);

                if (!strict) continue;

                // Obrigatórios para integração com o Jupiter (item 5).
                if (s.SplitLeaderUserId == null) e.Add(new(p + "SplitLeaderUserId", $"{n}: Split Leader é obrigatório."));
                if (s.SplitManagerUserId == null) e.Add(new(p + "SplitManagerUserId", $"{n}: Split Manager é obrigatório."));
                if (string.IsNullOrWhiteSpace(s.L1Code)) e.Add(new(p + "L1Code", $"{n}: L1 é obrigatório."));
                if (string.IsNullOrWhiteSpace(s.L2Code)) e.Add(new(p + "L2Code", $"{n}: L2 é obrigatório."));
                if (string.IsNullOrWhiteSpace(s.L3Code)) e.Add(new(p + "L3Code", $"{n}: L3 é obrigatório."));
                if (string.IsNullOrWhiteSpace(s.L4Code)) e.Add(new(p + "L4Code", $"{n}: L4 é obrigatório."));
                if (string.IsNullOrWhiteSpace(s.LocalClientServiceLevelCode)) e.Add(new(p + "LocalClientServiceLevelCode", $"{n}: Local Client Service Level é obrigatório."));
                if (string.IsNullOrWhiteSpace(s.GeographyCode)) e.Add(new(p + "GeographyCode", $"{n}: Split Geography é obrigatório."));
                if (s.Amount == null) e.Add(new(p + "Amount", $"{n}: Split Amount é obrigatório."));

                // Assets / Alliance (RN-SPLIT-01..07).
                if (s.AssetsInvolved == null) e.Add(new(p + "AssetsInvolved", $"{n}: informe se há Assets envolvidos."));
                if (s.AssetsInvolved == true && string.IsNullOrWhiteSpace(s.AssetsDetail))
                    e.Add(new(p + "AssetsDetail", $"{n}: informe os detalhes dos Assets."));
                if (s.AllianceInvolved == null) e.Add(new(p + "AllianceInvolved", $"{n}: informe se há Alliance envolvida."));
                if (s.AllianceInvolved == true && string.IsNullOrWhiteSpace(s.AllianceDetail))
                    e.Add(new(p + "AllianceDetail", $"{n}: informe a Alliance."));
            }

            // Framework Agreement (RN-SPLIT-12..16).
            if (settings.IsParentFramework == true && settings.IsChildFramework == true)
                e.Add(new("SplitSettings.IsChildFramework", "Parent e Child não podem ser selecionados simultaneamente."));

            if (settings.ExpectedFrameworkAmount.HasValue && settings.ExpectedFrameworkAmount.Value < 0)
                e.Add(new("SplitSettings.ExpectedFrameworkAmount", "Expected Framework Amount não pode ser negativo."));

            if (settings.FrameworkStartDate.HasValue && settings.FrameworkEndDate.HasValue &&
                settings.FrameworkEndDate.Value.Date < settings.FrameworkStartDate.Value.Date)
                e.Add(new("SplitSettings.FrameworkEndDate", "Framework Duration End Date deve ser igual ou posterior à Start Date."));

            if (!string.Equals(settings.AccessType, "Default", StringComparison.OrdinalIgnoreCase))
                e.Add(new("SplitSettings.AccessType", "Access Type deve permanecer Default."));

            ValidateLookup(ctx, OpportunityLookupCategory.Tag, null, settings.TagCode, "SplitSettings.TagCode", "TAG", e);

            if (!strict) return;

            if (splits.Count == 0)
                e.Add(new("Splits", "Adicione pelo menos uma split."));

            // Estrutura consistente: soma das splits = Total Global Opportunity Amount (RN-SPLIT-11).
            var total = r.BasicInfo?.TotalGlobalOpportunityAmount;
            if (total == null)
            {
                e.Add(new("Splits", "Informe o Total Global Opportunity Amount na Basic Information para calcular o Split Percentage."));
            }
            else if (splits.Count > 0 && splits.All(s => s.Amount.HasValue))
            {
                var sum = splits.Sum(s => s.Amount!.Value);
                if (sum != total.Value)
                    e.Add(new("Splits", $"A soma das splits ({sum:N2}) deve ser igual ao Total Global Opportunity Amount ({total.Value:N2}). Diferença: {(sum - total.Value):N2}."));
            }

            if (settings.IsParentFramework == null)
                e.Add(new("SplitSettings.IsParentFramework", "Informe se é um Parent Framework Agreement."));
            if (settings.IsChildFramework == null)
                e.Add(new("SplitSettings.IsChildFramework", "Informe se é um Child Framework Agreement."));

            if (settings.IsParentFramework == true)
            {
                if (settings.ExpectedFrameworkAmount == null)
                    e.Add(new("SplitSettings.ExpectedFrameworkAmount", "Informe o Expected Framework Amount."));
                if (settings.FrameworkStartDate == null)
                    e.Add(new("SplitSettings.FrameworkStartDate", "Informe a Framework Duration Start Date."));
                if (settings.FrameworkEndDate == null)
                    e.Add(new("SplitSettings.FrameworkEndDate", "Informe a Framework Duration End Date."));
            }

            if (settings.IsChildFramework == true && string.IsNullOrWhiteSpace(settings.FrameworkParentOpportunityCode))
                e.Add(new("SplitSettings.FrameworkParentOpportunityCode", "Informe a Framework Parent Opportunity."));

            // Access Type quando L3 = M&A (RN-SPLIT-18/19).
            var hasMA = splits.Any(s => SplitPolicy.IsMergersAndAcquisitions(s.L3Code,
                s.L3Code != null && ctx.L3Descriptions.TryGetValue(s.L3Code, out var d) ? d : null));
            if (hasMA && !settings.AccessTypeConfirmed)
                e.Add(new("SplitSettings.AccessType", "L3 = M&A: confirme o Access Type (Default) antes de continuar."));

            // GIP: TAG = GIP exige Team Member com Role Referred By (RN-SPLIT-22..24).
            if (string.Equals(settings.TagCode, "GIP", StringComparison.OrdinalIgnoreCase) && settings.ReferredByUserId == null)
                e.Add(new("SplitSettings.ReferredByUserId", "Oportunidade GIP: informe o Team Member com Role Referred By."));
        }

        #endregion

        #region Related Details

        private static void ValidateRelated(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var b = r.BasicInfo ?? new OpportunityRequestBasicInfo();
            ValidateLookup(ctx, OpportunityLookupCategory.Competitor, null, b.CompetitorCode, "BasicInfo.CompetitorCode", "Competidor", e);

            if (strict && StagePolicy.RequiresCompetitor(b.Stage) && string.IsNullOrWhiteSpace(b.CompetitorCode))
                e.Add(new("BasicInfo.CompetitorCode", "Competidor é obrigatório para Closed Won/Closed Lost."));
        }

        #endregion

        #region KYC - BCK

        private static void ValidateKyc(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var k = r.Kyc ?? new OpportunityRequestKyc();

            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Bck, k.BckStatus))
                e.Add(new("Kyc.BckStatus", "Opção de BCK inválida."));

            if (k.BckRequestDate.HasValue && k.BckCompletionDate.HasValue && k.BckCompletionDate.Value.Date < k.BckRequestDate.Value.Date)
                e.Add(new("Kyc.BckCompletionDate", "A Data de conclusão do BCK não pode ser anterior à Data da solicitação."));

            var clients = r.KycAdditionalClients.ToList();
            for (var i = 0; i < clients.Count; i++)
            {
                var c = clients[i];
                if (!string.IsNullOrWhiteSpace(c.DocumentNumber))
                {
                    var err = DocumentNumberRules.Validate(c.DocumentTypeId, c.DocumentNumber, ctx.AllowAlphanumericCnpj);
                    if (err != null) e.Add(new($"KycAdditionalClients[{i}].DocumentNumber", $"Cliente adicional {i + 1}: {err}"));
                }

                if (!strict) continue;
                if (string.IsNullOrWhiteSpace(c.CompanyName))
                    e.Add(new($"KycAdditionalClients[{i}].CompanyName", $"Cliente adicional {i + 1}: informe a Razão Social."));
                if (string.IsNullOrWhiteSpace(c.DocumentNumber))
                    e.Add(new($"KycAdditionalClients[{i}].DocumentNumber", $"Cliente adicional {i + 1}: informe o CNPJ/CPF/NIF."));
            }

            if (!strict) return;

            var searches = r.KycAdditionalSearches.ToList();
            for (var i = 0; i < searches.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(searches[i].FullName))
                    e.Add(new($"KycAdditionalSearches[{i}].FullName", $"Pesquisado {i + 1}: informe o Nome completo."));
                if (string.IsNullOrWhiteSpace(searches[i].Role))
                    e.Add(new($"KycAdditionalSearches[{i}].Role", $"Pesquisado {i + 1}: informe a Função."));
            }

            // Status e BCK: obrigatórios apenas para quem pode preenchê-los (HUB).
            if (ctx.IsHub)
            {
                if (string.IsNullOrWhiteSpace(k.StatusDescription)) e.Add(new("Kyc.StatusDescription", "Informe o Status."));
                if (k.BckStatus == null) e.Add(new("Kyc.BckStatus", "Selecione o BCK."));
            }

            if (string.IsNullOrWhiteSpace(r.ClientName) && string.IsNullOrWhiteSpace(r.PortalOrgName))
                e.Add(new("Kyc.Client", "Cliente não vinculado à oportunidade (Dados Gerais)."));
            if (string.IsNullOrWhiteSpace(k.Gup)) e.Add(new("Kyc.Gup", "Informe o GUP."));
            if (string.IsNullOrWhiteSpace(k.BckRequestNumber)) e.Add(new("Kyc.BckRequestNumber", "Informe o Número da solicitação BCK."));
            if (k.BckRequestDate == null) e.Add(new("Kyc.BckRequestDate", "Informe a Data da solicitação."));
            if (k.BckCompletionDate == null) e.Add(new("Kyc.BckCompletionDate", "Informe a Data de conclusão do BCK."));
            if (k.AnalystUserId == null) e.Add(new("Kyc.AnalystUserId", "Selecione o Analista responsável."));

            RequireAttachment(ctx, OpportunityAttachmentTypeEnum.Bck, "BCK", e);
            RequireAttachment(ctx, OpportunityAttachmentTypeEnum.Qsa, "QSA", e);
        }

        #endregion

        #region Independência

        public static bool IsDccsRequired(OpportunityRequest r)
        {
            var conditions = Conditions(r);
            var anyCondition = conditions.Any(c => c != IndependenceConditionEnum.NenhumaSeAplica);
            return anyCondition || r.Independence?.ClientInDesc == false;
        }

        public static IReadOnlyList<IndependenceConditionEnum> Conditions(OpportunityRequest r) =>
            r.Selections
                .Where(s => s.Category == OpportunitySelectionCategory.IndependenceCondition)
                .Select(s => int.TryParse(s.Code, out var v) ? v : 0)
                .Where(v => Enum.IsDefined(typeof(IndependenceConditionEnum), v))
                .Select(v => (IndependenceConditionEnum)v)
                .Distinct()
                .ToList();

        private static void ValidateIndependence(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var i = r.Independence ?? new OpportunityRequestIndependence();
            var conditions = Conditions(r);

            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Desc, i.DescStatus)) e.Add(new("Independence.DescStatus", "Opção de DESC inválida."));
            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Srm, i.SrmStatus)) e.Add(new("Independence.SrmStatus", "Opção de SRM inválida."));
            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Dccs, i.DccsStatus)) e.Add(new("Independence.DccsStatus", "Opção de DCCS inválida."));

            // "Nenhuma das condições" é excludente.
            if (conditions.Contains(IndependenceConditionEnum.NenhumaSeAplica) && conditions.Count > 1)
                e.Add(new("Independence.Conditions", "\"Nenhuma das condições acima se aplica\" não pode ser selecionada junto com outras opções."));

            if (!string.IsNullOrWhiteSpace(i.SrmLink) && !Uri.TryCreate(i.SrmLink.Trim(), UriKind.Absolute, out _))
                e.Add(new("Independence.SrmLink", "Informe um link do SRM válido (ex.: https://...)."));

            if (i.DccsStartDate.HasValue && i.DccsEndDate.HasValue && i.DccsEndDate.Value.Date < i.DccsStartDate.Value.Date)
                e.Add(new("Independence.DccsEndDate", "Data Fim - DCCS não pode ser anterior à Data Início - DCCS."));

            if (!strict) return;

            if (ctx.IsHub)
            {
                if (i.DescStatus == null) e.Add(new("Independence.DescStatus", "Selecione o status do DESC."));
                if (i.SrmStatus == null) e.Add(new("Independence.SrmStatus", "Selecione o status do SRM."));
                if (i.DccsStatus == null) e.Add(new("Independence.DccsStatus", "Selecione o status do DCCS."));
            }

            if (conditions.Count == 0)
                e.Add(new("Independence.Conditions", "Selecione ao menos uma opção sobre as condições da oportunidade/serviço."));
            else if (conditions.SequenceEqual(new[] { IndependenceConditionEnum.NenhumaSeAplica }) && !i.NoConditionConfirmed)
                e.Add(new("Independence.Conditions", "Confirme que nenhuma das condições se aplica."));

            if (i.ClientInDesc == null)
                e.Add(new("Independence.ClientInDesc", "Informe se o cliente consta no DESC."));

            if (IsDccsRequired(r))
            {
                const string why = "DCCS obrigatório: ";
                if (string.IsNullOrWhiteSpace(i.DccsNumber)) e.Add(new("Independence.DccsNumber", why + "informe o Número DCCS."));
                if (i.DccsStartDate == null) e.Add(new("Independence.DccsStartDate", why + "informe a Data Início - DCCS."));
                if (i.DccsAnalystUserId == null) e.Add(new("Independence.DccsAnalystUserId", why + "selecione o Analista DCCS."));
            }
        }

        #endregion

        #region Risco - DRMS

        private static void ValidateRisk(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var k = r.Risk ?? new OpportunityRequestRisk();

            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Pmr, k.PmrStatus)) e.Add(new("Risk.PmrStatus", "Opção de PMR inválida."));
            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Drms, k.DrmsStatus)) e.Add(new("Risk.DrmsStatus", "Opção de DRMS inválida."));

            if (k.DrmsStartDate.HasValue && k.DrmsCompletionDate.HasValue && k.DrmsCompletionDate.Value.Date < k.DrmsStartDate.Value.Date)
                e.Add(new("Risk.DrmsCompletionDate", "A Data de conclusão do DRMS não pode ser anterior à Data de início."));

            if (!strict) return;

            if (ctx.IsHub)
            {
                if (k.PmrStatus == null) e.Add(new("Risk.PmrStatus", "Selecione o status do PMR."));
                if (k.DrmsStatus == null) e.Add(new("Risk.DrmsStatus", "Selecione o status do DRMS."));
            }

            if (k.ClientRisk == null) e.Add(new("Risk.ClientRisk", "Selecione o Risco do cliente."));
            if (k.WorkRisk == null) e.Add(new("Risk.WorkRisk", "Selecione o Risco do trabalho."));

            if (RiskPolicy.RequiresPmrAttachment(k.FinalRisk) && !ctx.AttachmentsPresent.Contains(OpportunityAttachmentTypeEnum.Pmr))
                e.Add(new("Attachments.Pmr", "Risco final acima do normal: anexe o PMR."));
        }

        #endregion

        #region Orçamento - PAF

        private static void ValidateBudget(OpportunityRequest r, bool strict, OpportunityValidationContext ctx, List<ValidationError> e)
        {
            var b = r.Budget ?? new OpportunityRequestBudget();

            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Proposta, b.PropostaStatus)) e.Add(new("Budget.PropostaStatus", "Opção de Proposta inválida."));
            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Paf, b.PafStatus)) e.Add(new("Budget.PafStatus", "Opção de PAF inválida."));
            if (!HubStatusCatalog.IsAllowed(HubStatusFieldEnum.Engagement, b.EngagementStatus)) e.Add(new("Budget.EngagementStatus", "Opção de Engagement inválida."));

            if (!strict) return;

            if (ctx.IsHub)
            {
                if (b.PropostaStatus == null) e.Add(new("Budget.PropostaStatus", "Selecione o status da Proposta."));
                if (b.PafStatus == null) e.Add(new("Budget.PafStatus", "Selecione o status da PAF."));
                if (b.EngagementStatus == null) e.Add(new("Budget.EngagementStatus", "Selecione o status do Engagement."));
            }

            if (b.ExpenseReimbursement == null)
                e.Add(new("Budget.ExpenseReimbursement", "Selecione como será o reembolso das despesas."));

            RequireAttachment(ctx, OpportunityAttachmentTypeEnum.PropostaFinal, "Proposta Final", e);
            RequireAttachment(ctx, OpportunityAttachmentTypeEnum.AceiteCliente, "Aceite do cliente", e);
        }

        #endregion

        #region Helpers

        private static void RequireAttachment(OpportunityValidationContext ctx, OpportunityAttachmentTypeEnum type, string label, List<ValidationError> e)
        {
            if (!ctx.AttachmentsPresent.Contains(type))
                e.Add(new($"Attachments.{type}", $"Anexe o documento {label}."));
        }

        private static void ValidateLookup(OpportunityValidationContext ctx, string category, string? parent, string? code, string field, string label, List<ValidationError> e)
        {
            if (string.IsNullOrWhiteSpace(code)) return;
            if (!ctx.IsValidLookup(category, parent, code))
                e.Add(new(field, $"{label}: selecione uma opção válida da lista."));
        }

        #endregion
    }
}
