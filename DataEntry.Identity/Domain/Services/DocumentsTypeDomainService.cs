using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class DocumentsTypeDomainService(
        IDocumentsTypeRepository documentsTypeRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<DocumentsType>(documentsTypeRepository, unitOfWork), IDocumentsTypeDomainService
    {
        private readonly IDocumentsTypeRepository _documentsTypeRepository = documentsTypeRepository ?? throw new ArgumentNullException(nameof(documentsTypeRepository));

        public async Task<IEnumerable<DocumentsType>> GetActiveDocumentTypesAsync()
        {
            return await _documentsTypeRepository.GetActiveDocumentTypesAsync();
        }

        public async Task<DocumentsType?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Código não pode ser nulo ou vazio", nameof(code));

            return await _documentsTypeRepository.GetByCodeAsync(code);
        }
    }
}
