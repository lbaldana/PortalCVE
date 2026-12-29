using DataEntry.Opportunity.Domain.Constants;
using DataEntry.Opportunity.Domain.Enums;
using System.Text.RegularExpressions;

namespace DataEntry.Opportunity.Domain.Rules
{
    #region Documento (CNPJ / CPF / NIF)

    /// <summary>Validação do Número do documento conforme o Tipo (item 3.3 / RN-02).</summary>
    public static class DocumentNumberRules
    {
        /// <summary>Remove máscara. CNPJ alfanumérico (IN RFB 2.229/2024) quando habilitado pela feature flag.</summary>
        public static string Normalize(OpportunityDocumentTypeEnum? type, string? value, bool allowAlphanumericCnpj)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            return type switch
            {
                OpportunityDocumentTypeEnum.CPF => Regex.Replace(value, @"\D", ""),
                OpportunityDocumentTypeEnum.CNPJ => allowAlphanumericCnpj
                    ? Regex.Replace(value, "[^a-zA-Z0-9]", "").ToUpperInvariant()
                    : Regex.Replace(value, @"\D", ""),
                _ => value.Trim().ToUpperInvariant()
            };
        }

        /// <summary>Retorna null quando válido; caso contrário a mensagem de erro.</summary>
        public static string? Validate(OpportunityDocumentTypeEnum? type, string? value, bool allowAlphanumericCnpj)
        {
            if (type == null) return "Selecione o tipo de documento.";
            if (string.IsNullOrWhiteSpace(value)) return "Informe o número do documento.";

            var normalized = Normalize(type, value, allowAlphanumericCnpj);

            switch (type)
            {
                case OpportunityDocumentTypeEnum.CPF:
                    if (normalized.Length != 11) return "CPF deve conter 11 dígitos.";
                    return IsValidCpf(normalized) ? null : "CPF inválido.";

                case OpportunityDocumentTypeEnum.CNPJ:
                    if (normalized.Length != 14) return "CNPJ deve conter 14 caracteres.";
                    return IsValidCnpj(normalized, allowAlphanumericCnpj) ? null : "CNPJ inválido.";

                case OpportunityDocumentTypeEnum.NIF:
                    // Sem regra por país disponível: valida preenchimento e limite técnico (item 3.3).
                    if (normalized.Length > OpportunityRequestLimits.NifMaxLength)
                        return $"NIF deve ter no máximo {OpportunityRequestLimits.NifMaxLength} caracteres.";
                    if (!Regex.IsMatch(normalized, @"^[A-Z0-9\-\./ ]+$"))
                        return "NIF contém caracteres inválidos.";
                    return null;

                default:
                    return "Tipo de documento inválido.";
            }
        }

        public static bool IsValidCpf(string cpf)
        {
            if (cpf.Length != 11 || !cpf.All(char.IsDigit)) return false;
            if (cpf.Distinct().Count() == 1) return false;

            int Digit(int length)
            {
                var sum = 0;
                for (var i = 0; i < length; i++) sum += (cpf[i] - '0') * (length + 1 - i);
                var rest = sum * 10 % 11;
                return rest == 10 ? 0 : rest;
            }

            return Digit(9) == cpf[9] - '0' && Digit(10) == cpf[10] - '0';
        }

        public static bool IsValidCnpj(string cnpj, bool allowAlphanumeric)
        {
            if (cnpj.Length != 14) return false;
            if (!allowAlphanumeric && !cnpj.All(char.IsDigit)) return false;
            if (!Regex.IsMatch(cnpj, "^[A-Z0-9]{12}[0-9]{2}$")) return false;
            if (cnpj.Distinct().Count() == 1) return false;

            // Valor do caractere = código ASCII - 48 (regra oficial do CNPJ alfanumérico; dígitos inalterados).
            int Value(char c) => c - '0';

            int Dv(string baseValue, int[] weights)
            {
                var sum = 0;
                for (var i = 0; i < weights.Length; i++) sum += Value(baseValue[i]) * weights[i];
                var rest = sum % 11;
                return rest < 2 ? 0 : 11 - rest;
            }

            int[] w1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] w2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            var dv1 = Dv(cnpj, w1);
            var dv2 = Dv(cnpj[..12] + dv1, w2);
            return cnpj[12] - '0' == dv1 && cnpj[13] - '0' == dv2;
        }
    }

    #endregion

    #region Stage / Probability

    public static class StagePolicy
    {
        private static readonly Dictionary<OpportunityStageEnum, decimal> ProbabilityByStage = new()
        {
            [OpportunityStageEnum.Identified] = 0m,
            [OpportunityStageEnum.Contacted] = 0m,
            [OpportunityStageEnum.Qualified] = 10m,
            [OpportunityStageEnum.RequestToPropose] = 25m,
            [OpportunityStageEnum.ProposalSubmitted] = 25m,
            [OpportunityStageEnum.Orals] = 50m,
            [OpportunityStageEnum.VerbalCommit] = 90m,
            [OpportunityStageEnum.ClosedWon] = 100m,
            // Não definidos no documento: oportunidade encerrada sem ganho = 0%. Conferir com o Jupiter.
            [OpportunityStageEnum.ClosedLost] = 0m,
            [OpportunityStageEnum.ClosedNotPursued] = 0m,
            [OpportunityStageEnum.ClosedClientCancelled] = 0m
        };

        public static readonly IReadOnlyDictionary<OpportunityStageEnum, string> Labels = new Dictionary<OpportunityStageEnum, string>
        {
            [OpportunityStageEnum.Identified] = "Identified",
            [OpportunityStageEnum.Contacted] = "Contacted",
            [OpportunityStageEnum.Qualified] = "Qualified",
            [OpportunityStageEnum.RequestToPropose] = "Request to Propose",
            [OpportunityStageEnum.ProposalSubmitted] = "Proposal Submitted",
            [OpportunityStageEnum.Orals] = "Orals",
            [OpportunityStageEnum.VerbalCommit] = "Verbal Commit",
            [OpportunityStageEnum.ClosedWon] = "Closed Won",
            [OpportunityStageEnum.ClosedLost] = "Closed Lost",
            [OpportunityStageEnum.ClosedNotPursued] = "Closed - Not Pursued",
            [OpportunityStageEnum.ClosedClientCancelled] = "Closed - Client Cancelled"
        };

        /// <summary>RN-05/RN-13: probabilidade sempre derivada do Stage.</summary>
        public static decimal? Probability(OpportunityStageEnum? stage) =>
            stage.HasValue && ProbabilityByStage.TryGetValue(stage.Value, out var p) ? p : null;

        public static bool IsClosed(OpportunityStageEnum? stage) =>
            stage is OpportunityStageEnum.ClosedWon or OpportunityStageEnum.ClosedLost
                or OpportunityStageEnum.ClosedNotPursued or OpportunityStageEnum.ClosedClientCancelled;

        /// <summary>RN-10 / RN-REL-02: competidor obrigatório em Closed Won e Closed Lost.</summary>
        public static bool RequiresCompetitor(OpportunityStageEnum? stage) =>
            stage is OpportunityStageEnum.ClosedWon or OpportunityStageEnum.ClosedLost;

        /// <summary>Estágios posteriores a Request to Propose (bloqueados até o primeiro save válido em RTP).</summary>
        public static bool IsAfterRequestToPropose(OpportunityStageEnum stage) =>
            (int)stage > (int)OpportunityStageEnum.RequestToPropose;

        /// <summary>RN-02/RN-03.</summary>
        public static bool IsAvailable(OpportunityStageEnum stage, bool advancedStagesUnlocked) =>
            advancedStagesUnlocked || !IsAfterRequestToPropose(stage);

        /// <summary>
        /// Base fixa de obrigatórios (campos com * nas telas). A matriz por Stage da reunião de 23/10
        /// complementa esta lista via OpportunityLookup (categoria STAGE_REQUIRED_FIELD).
        /// </summary>
        public static readonly IReadOnlyList<string> BaseRequiredFields = new[]
        {
            BasicInfoFields.OpportunityLeader,
            BasicInfoFields.OpportunityName,
            BasicInfoFields.OpportunityDescription,
            BasicInfoFields.Stage,
            BasicInfoFields.OpportunityType,
            BasicInfoFields.AccountName,
            BasicInfoFields.ContractingCurrency,
            BasicInfoFields.TotalGlobalAmount,
            BasicInfoFields.Recurring,
            BasicInfoFields.ExpectedCloseDate,
            BasicInfoFields.ProjectStartDate,
            BasicInfoFields.ProjectEndDate
        };

        public static IReadOnlyCollection<string> RequiredFields(OpportunityStageEnum? stage, IEnumerable<string>? extraForStage)
        {
            var set = new HashSet<string>(BaseRequiredFields, StringComparer.OrdinalIgnoreCase);
            if (stage.HasValue && extraForStage != null)
                foreach (var f in extraForStage) set.Add(f);
            return set;
        }
    }

    #endregion

    #region Status do HUB

    public static class HubStatusCatalog
    {
        private static readonly HubWorkflowStatusEnum[] Basic =
        {
            HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
            HubWorkflowStatusEnum.Emissao, HubWorkflowStatusEnum.Finalizado, HubWorkflowStatusEnum.NA
        };

        private static readonly Dictionary<HubStatusFieldEnum, HubWorkflowStatusEnum[]> Allowed = new()
        {
            [HubStatusFieldEnum.Bck] = Basic,
            [HubStatusFieldEnum.Desc] = Basic,
            [HubStatusFieldEnum.Pmr] = Basic,
            [HubStatusFieldEnum.Srm] = new[]
            {
                HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
                HubWorkflowStatusEnum.Lcsp, HubWorkflowStatusEnum.Finalizado, HubWorkflowStatusEnum.NA
            },
            [HubStatusFieldEnum.Dccs] = new[]
            {
                HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
                HubWorkflowStatusEnum.Emissao, HubWorkflowStatusEnum.Rework, HubWorkflowStatusEnum.Finalizado,
                HubWorkflowStatusEnum.NA
            },
            [HubStatusFieldEnum.Drms] = new[]
            {
                HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
                HubWorkflowStatusEnum.CaseAtivo, HubWorkflowStatusEnum.ErroDrms, HubWorkflowStatusEnum.DraftProposta,
                HubWorkflowStatusEnum.DraftPaf, HubWorkflowStatusEnum.Qrm, HubWorkflowStatusEnum.Socio,
                HubWorkflowStatusEnum.Rework, HubWorkflowStatusEnum.Finalizado, HubWorkflowStatusEnum.NA
            },
            [HubStatusFieldEnum.Proposta] = new[]
            {
                HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
                HubWorkflowStatusEnum.Finalizado, HubWorkflowStatusEnum.NA
            },
            [HubStatusFieldEnum.Paf] = new[]
            {
                HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
                HubWorkflowStatusEnum.Socio, HubWorkflowStatusEnum.Finalizado, HubWorkflowStatusEnum.NA
            },
            [HubStatusFieldEnum.Engagement] = new[]
            {
                HubWorkflowStatusEnum.Inicial, HubWorkflowStatusEnum.Hub, HubWorkflowStatusEnum.Gerente,
                HubWorkflowStatusEnum.Socio, HubWorkflowStatusEnum.Finalizado, HubWorkflowStatusEnum.NA
            }
        };

        public static readonly IReadOnlyDictionary<HubWorkflowStatusEnum, string> Labels = new Dictionary<HubWorkflowStatusEnum, string>
        {
            [HubWorkflowStatusEnum.Inicial] = "Inicial",
            [HubWorkflowStatusEnum.Hub] = "Hub",
            [HubWorkflowStatusEnum.Gerente] = "Gerente",
            [HubWorkflowStatusEnum.Emissao] = "Emissão",
            [HubWorkflowStatusEnum.Finalizado] = "Finalizado",
            [HubWorkflowStatusEnum.NA] = "N/A",
            [HubWorkflowStatusEnum.Lcsp] = "LCSP",
            [HubWorkflowStatusEnum.Rework] = "Rework",
            [HubWorkflowStatusEnum.Socio] = "Sócio",
            [HubWorkflowStatusEnum.CaseAtivo] = "Case Ativo",
            [HubWorkflowStatusEnum.ErroDrms] = "Erro DRMS",
            [HubWorkflowStatusEnum.DraftProposta] = "Draft proposta",
            [HubWorkflowStatusEnum.DraftPaf] = "Draft PAF",
            [HubWorkflowStatusEnum.Qrm] = "QRM"
        };

        public static IReadOnlyList<HubWorkflowStatusEnum> AllowedFor(HubStatusFieldEnum field) => Allowed[field];

        public static bool IsAllowed(HubStatusFieldEnum field, HubWorkflowStatusEnum? value) =>
            value == null || Allowed[field].Contains(value.Value);
    }

    #endregion

    #region Risco

    public static class RiskPolicy
    {
        /// <summary>Risco final = o maior entre risco do cliente e risco do trabalho.</summary>
        public static RiskLevelEnum? FinalRisk(RiskLevelEnum? clientRisk, RiskLevelEnum? workRisk)
        {
            if (clientRisk == null || workRisk == null) return null;
            return (RiskLevelEnum)Math.Max((int)clientRisk.Value, (int)workRisk.Value);
        }

        /// <summary>Risco final acima do normal exige anexo do PMR.</summary>
        public static bool RequiresPmrAttachment(RiskLevelEnum? finalRisk) =>
            finalRisk is RiskLevelEnum.MaiorQueNormal or RiskLevelEnum.MuitoMaiorQueNormal;
    }

    #endregion

    #region Split

    public static class SplitPolicy
    {
        /// <summary>
        /// Split Percentage = Split Amount ÷ Total Global Opportunity Amount × 100.
        /// Mesma lógica do painel "Soma das splits × Total Global Opportunity Amount" — validar com o Jupiter.
        /// </summary>
        public static decimal? Percentage(decimal? amount, decimal? totalGlobalAmount)
        {
            if (amount == null || totalGlobalAmount == null || totalGlobalAmount.Value <= 0) return null;
            return Math.Round(amount.Value / totalGlobalAmount.Value * 100m, 4, MidpointRounding.AwayFromZero);
        }

        public static bool IsMergersAndAcquisitions(string? l3Code, string? l3Description)
        {
            static bool Match(string? s) =>
                !string.IsNullOrWhiteSpace(s) &&
                (s.Contains("M&A", StringComparison.OrdinalIgnoreCase) ||
                 s.Contains("Mergers", StringComparison.OrdinalIgnoreCase));
            return Match(l3Code) || Match(l3Description);
        }
    }

    #endregion

    #region Fluxo de etapas

    public static class StepFlowPolicy
    {
        public static readonly IReadOnlyList<OpportunityRequestStepEnum> Ordered = Enum
            .GetValues<OpportunityRequestStepEnum>()
            .OrderBy(s => (int)s)
            .ToList();

        public static readonly IReadOnlyDictionary<OpportunityRequestStepEnum, string> Labels = new Dictionary<OpportunityRequestStepEnum, string>
        {
            [OpportunityRequestStepEnum.DadosGerais] = "Dados Gerais",
            [OpportunityRequestStepEnum.BasicInformation] = "Basic Information",
            [OpportunityRequestStepEnum.SplitInformation] = "Split Information",
            [OpportunityRequestStepEnum.OpportunityDetails] = "Opportunity Details",
            [OpportunityRequestStepEnum.RelatedDetails] = "Related Details",
            [OpportunityRequestStepEnum.KycBck] = "KYC - BCK",
            [OpportunityRequestStepEnum.Independencia] = "Independência",
            [OpportunityRequestStepEnum.RiscoDrms] = "Risco - DRMS",
            [OpportunityRequestStepEnum.OrcamentoPaf] = "Orçamento - PAF"
        };

        /// <summary>Etapas desabilitadas quando há DRMS existente (RN-09). Continuam visíveis, marcadas como N/A.</summary>
        public static bool IsDisabledByExistingDrms(OpportunityRequestStepEnum step) =>
            step is OpportunityRequestStepEnum.KycBck or OpportunityRequestStepEnum.Independencia or OpportunityRequestStepEnum.RiscoDrms;

        public static bool IsApplicable(OpportunityRequestStepEnum step, bool? usesExistingDrms) =>
            usesExistingDrms != true || !IsDisabledByExistingDrms(step);

        /// <summary>Próxima etapa aplicável; null quando a etapa atual é a última.</summary>
        public static OpportunityRequestStepEnum? Next(OpportunityRequestStepEnum step, bool? usesExistingDrms) =>
            Ordered.Where(s => (int)s > (int)step && IsApplicable(s, usesExistingDrms))
                   .Select(s => (OpportunityRequestStepEnum?)s)
                   .FirstOrDefault();

        /// <summary>
        /// Recalcula a sequência obrigatória (item 7.4): a etapa liberada passa a ser a primeira
        /// etapa aplicável ainda não concluída. Se todas estiverem concluídas, a última aplicável.
        /// </summary>
        public static OpportunityRequestStepEnum RecalculateCurrent(IEnumerable<OpportunityRequestStepEnum> completed, bool? usesExistingDrms)
        {
            var done = completed.ToHashSet();
            var applicable = Ordered.Where(s => IsApplicable(s, usesExistingDrms)).ToList();
            return applicable.FirstOrDefault(s => !done.Contains(s), applicable.Last());
        }

        /// <summary>A solicitação só é concluída quando todas as etapas aplicáveis foram concluídas.</summary>
        public static bool AllApplicableCompleted(IEnumerable<OpportunityRequestStepEnum> completed, bool? usesExistingDrms)
        {
            var done = completed.ToHashSet();
            return Ordered.Where(s => IsApplicable(s, usesExistingDrms)).All(done.Contains);
        }

        /// <summary>O usuário pode abrir etapas já liberadas (até a atual) e aplicáveis.</summary>
        public static bool CanOpen(OpportunityRequestStepEnum step, OpportunityRequestStepEnum current, bool? usesExistingDrms) =>
            IsApplicable(step, usesExistingDrms) && (int)step <= (int)current;
    }

    #endregion
}
