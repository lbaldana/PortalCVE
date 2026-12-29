using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Enums;
using DataEntry.Opportunity.Domain.Interfaces.Gateways;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class OpportunityRequestRepository : GenericRepository<OpportunityRequest>, IOpportunityRequestRepository
    {
        public OpportunityRequestRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<OpportunityRequest?> GetAggregateAsync(int opportunityRequestId)
        {
            return await _context.Set<OpportunityRequest>()
                .Include(r => r.BasicInfo)
                .Include(r => r.SplitSettings)
                .Include(r => r.Kyc)
                .Include(r => r.Independence)
                .Include(r => r.Risk)
                .Include(r => r.Budget)
                .Include(r => r.Splits)
                .Include(r => r.RecurringYears)
                .Include(r => r.Selections)
                .Include(r => r.KycAdditionalClients)
                .Include(r => r.KycAdditionalSearches)
                .AsSplitQuery()
                .FirstOrDefaultAsync(r => r.OpportunityRequestId == opportunityRequestId);
        }

        public async Task<IReadOnlyList<OpportunityRequestSummary>> ListAsync(int? createdByUserId, int take)
        {
            var query = _context.Set<OpportunityRequest>().AsNoTracking();

            if (createdByUserId.HasValue)
                query = query.Where(r => r.CreatedByUserId == createdByUserId.Value);

            return await query
                .OrderByDescending(r => r.ModifiedAt ?? r.CreatedAt)
                .Take(take)
                .Select(r => new OpportunityRequestSummary
                {
                    OpportunityRequestId = r.OpportunityRequestId,
                    ClientName = r.PortalOrgName ?? r.ClientName,
                    DocumentNumber = r.DocumentNumber,
                    OpportunityName = r.BasicInfo != null ? r.BasicInfo.OpportunityName : null,
                    Status = r.Status,
                    CurrentStep = r.CurrentStep,
                    UsesExistingDrms = r.UsesExistingDrms,
                    CreatedByUserId = r.CreatedByUserId,
                    CreatedAt = r.CreatedAt,
                    ModifiedAt = r.ModifiedAt
                })
                .ToListAsync();
        }

        public async Task<IReadOnlyList<AttachmentInfo>> GetAttachmentsInfoAsync(int opportunityRequestId)
        {
            // Projeção sem o conteúdo binário.
            return await _context.Set<OpportunityRequestAttachment>()
                .AsNoTracking()
                .Where(a => a.OpportunityRequestId == opportunityRequestId)
                .Select(a => new AttachmentInfo
                {
                    AttachmentType = a.AttachmentType,
                    FileName = a.FileName,
                    ContentType = a.ContentType,
                    SizeBytes = a.SizeBytes,
                    UploadedByUserId = a.UploadedByUserId,
                    UploadedAt = a.UploadedAt
                })
                .ToListAsync();
        }

        public async Task<OpportunityRequestAttachment?> GetAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type)
        {
            return await _context.Set<OpportunityRequestAttachment>()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.OpportunityRequestId == opportunityRequestId && a.AttachmentType == type);
        }

        public async Task ReplaceAttachmentAsync(OpportunityRequestAttachment attachment)
        {
            await RemoveExistingAsync(attachment.OpportunityRequestId, attachment.AttachmentType);
            await _context.Set<OpportunityRequestAttachment>().AddAsync(attachment);
        }

        public async Task<bool> RemoveAttachmentAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type)
        {
            return await RemoveExistingAsync(opportunityRequestId, type) > 0;
        }

        public async Task AddClientLookupLogAsync(OpportunityRequestClientLookupLog log)
        {
            await _context.Set<OpportunityRequestClientLookupLog>().AddAsync(log);
        }

        /// <summary>Marca para exclusão pelo Id, sem carregar o conteúdo (a exclusão ocorre no SaveChanges da UoW).</summary>
        private async Task<int> RemoveExistingAsync(int opportunityRequestId, OpportunityAttachmentTypeEnum type)
        {
            var ids = await _context.Set<OpportunityRequestAttachment>()
                .AsNoTracking()
                .Where(a => a.OpportunityRequestId == opportunityRequestId && a.AttachmentType == type)
                .Select(a => a.OpportunityRequestAttachmentId)
                .ToListAsync();

            foreach (var id in ids)
            {
                var stub = new OpportunityRequestAttachment
                {
                    OpportunityRequestAttachmentId = id,
                    OpportunityRequestId = opportunityRequestId,
                    AttachmentType = type
                };
                _context.Set<OpportunityRequestAttachment>().Attach(stub);
                _context.Set<OpportunityRequestAttachment>().Remove(stub);
            }

            return ids.Count;
        }
    }

    public class OpportunityLookupRepository : IOpportunityLookupRepository
    {
        private readonly DataEntryDbContext _context;

        public OpportunityLookupRepository(DataEntryDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<OpportunityLookup>> GetActiveAsync(string? category = null)
        {
            var query = _context.Set<OpportunityLookup>().AsNoTracking().Where(l => l.IsActive);
            if (!string.IsNullOrWhiteSpace(category))
                query = query.Where(l => l.Category == category);

            return await query.OrderBy(l => l.Category).ThenBy(l => l.SortOrder).ThenBy(l => l.Description).ToListAsync();
        }
    }
}
