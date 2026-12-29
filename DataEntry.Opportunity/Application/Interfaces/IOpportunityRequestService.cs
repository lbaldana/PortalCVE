using DataEntry.Opportunity.Application.DTOs.OpportunityRequests;
using DataEntry.Opportunity.Domain.Enums;

namespace DataEntry.Opportunity.Application.Interfaces
{
    /// <summary>Fluxo de criação de oportunidade (Dados para Oportunidade → Orçamento - PAF).</summary>
    public interface IOpportunityRequestService
    {
        Task<IReadOnlyList<OpportunityRequestSummaryDto>> ListAsync(OpportunityUserContext user);

        Task<OpportunityRequestViewDto> CreateAsync(OpportunityUserContext user);

        /// <summary>Retorna null quando não existe ou o usuário não tem acesso.</summary>
        Task<OpportunityRequestViewDto?> GetAsync(int opportunityRequestId, OpportunityUserContext user);

        /// <summary>advance = false → Salvar Rascunho; advance = true → Continuar.</summary>
        Task<SaveStepResultDto> SaveStepAsync(int opportunityRequestId, OpportunityRequestStepEnum step, OpportunityRequestDto payload, bool advance, OpportunityUserContext user);

        Task<ClientLookupResultDto> LookupClientAsync(ClientLookupRequestDto request, OpportunityUserContext user);

        Task<ClientConfirmationResultDto> SetClientConfirmationAsync(int opportunityRequestId, ClientConfirmationActionEnum action, OpportunityUserContext user);

        Task<IReadOnlyList<PersonDto>> SearchPeopleAsync(string term);

        Task<IReadOnlyList<LookupItemDto>> GetLookupsAsync(string category, string? parentCode);

        Task<AttachmentResultDto> UploadAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type, AttachmentUploadDto upload, OpportunityUserContext user);

        Task<AttachmentContentDto?> GetAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type, OpportunityUserContext user);

        Task<AttachmentResultDto> DeleteAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type, OpportunityUserContext user);
    }
}
