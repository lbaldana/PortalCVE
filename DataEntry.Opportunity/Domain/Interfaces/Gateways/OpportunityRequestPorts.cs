using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Opportunity.Domain.Interfaces.Gateways
{
    #region Modelos trocados com outros contextos

    public sealed class PortalClientInfo
    {
        public int ClientId { get; init; }
        public int? OrgId { get; init; }
        public string? OrgName { get; init; }
        public string? EntityName { get; init; }
        public string? TaxId { get; init; }
        public string? Address { get; init; }
        public string? City { get; init; }
        public string? State { get; init; }
        public string? Gup { get; init; }
        public string? Status { get; init; }
    }

    public sealed class ClientPortalLookupResult
    {
        public ClientLookupResultEnum Result { get; init; }
        public string Message { get; init; } = string.Empty;
        public PortalClientInfo? Client { get; init; }

        /// <summary>Retorno resumido da integração, gravado no log de rastreabilidade.</summary>
        public string? RawPayload { get; init; }
    }

    public sealed record PersonInfo(int UserId, string Name, string Email, bool IsActive);

    public sealed class OpportunityRequestSummary
    {
        public int OpportunityRequestId { get; init; }
        public string? ClientName { get; init; }
        public string? DocumentNumber { get; init; }
        public string? OpportunityName { get; init; }
        public OpportunityRequestStatusEnum Status { get; init; }
        public OpportunityRequestStepEnum CurrentStep { get; init; }
        public bool? UsesExistingDrms { get; init; }
        public int CreatedByUserId { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? ModifiedAt { get; init; }
    }

    public sealed class AttachmentInfo
    {
        public OpportunityAttachmentTypeEnum AttachmentType { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string ContentType { get; init; } = string.Empty;
        public long SizeBytes { get; init; }
        public int UploadedByUserId { get; init; }
        public DateTime UploadedAt { get; init; }
    }

    #endregion

    /// <summary>
    /// Porta para o Portal de Clientes (contexto Client). Implementada na Infrastructure,
    /// que orquestra os bounded contexts (mesmo padrão do ClientWorkflowService).
    /// </summary>
    public interface IClientPortalGateway
    {
        Task<ClientPortalLookupResult> FindByDocumentAsync(
            OpportunityDocumentTypeEnum documentType,
            string normalizedDocumentNumber,
            string? clientName,
            CancellationToken cancellationToken);
    }

    /// <summary>Porta para o diretório de pessoas (Identity.User).</summary>
    public interface IPeopleDirectoryGateway
    {
        /// <summary>Somente pessoas ativas, por nome ou e-mail.</summary>
        Task<IReadOnlyList<PersonInfo>> SearchActiveAsync(string term, int take);

        Task<IReadOnlyList<PersonInfo>> GetByIdsAsync(IEnumerable<int> userIds);
    }

    public interface IOpportunityRequestRepository : IRepository<OpportunityRequest>
    {
        /// <summary>Carrega o agregado completo com tracking (sem o conteúdo dos anexos).</summary>
        Task<OpportunityRequest?> GetAggregateAsync(int opportunityRequestId);

        Task<IReadOnlyList<OpportunityRequestSummary>> ListAsync(int? createdByUserId, int take);

        Task<IReadOnlyList<AttachmentInfo>> GetAttachmentsInfoAsync(int opportunityRequestId);

        Task<OpportunityRequestAttachment?> GetAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type);

        /// <summary>Substitui o anexo vigente do tipo (um por tipo).</summary>
        Task ReplaceAttachmentAsync(OpportunityRequestAttachment attachment);

        Task<bool> RemoveAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type);

        Task AddClientLookupLogAsync(OpportunityRequestClientLookupLog log);
    }

    public interface IOpportunityLookupRepository
    {
        Task<IReadOnlyList<OpportunityLookup>> GetActiveAsync(string? category = null);
    }
}
