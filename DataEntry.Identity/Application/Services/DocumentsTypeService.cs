using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Application.Services
{
    public class DocumentsTypeService(
        IDocumentsTypeDomainService documentsTypeDomainService, 
        IMapper mapper) : GenericApplicationService<DocumentsType, DocumentsTypeDto, IDocumentsTypeDomainService>(documentsTypeDomainService, mapper), IDocumentsTypeService
    {
        private readonly IDocumentsTypeDomainService _documentsTypeDomainService = documentsTypeDomainService ?? throw new ArgumentNullException(nameof(documentsTypeDomainService));
        private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

        public async Task<IEnumerable<DocumentsTypeDto>> GetActiveDocumentTypesAsync()
        {
            var activeDocumentTypes = await _documentsTypeDomainService.GetActiveDocumentTypesAsync();
            return _mapper.Map<IEnumerable<DocumentsTypeDto>>(activeDocumentTypes);
        }

        public async Task<DocumentsTypeDto?> GetByCodeAsync(string code)
        {
            var documentType = await _documentsTypeDomainService.GetByCodeAsync(code);
            return _mapper.Map<DocumentsTypeDto?>(documentType);
        }
    }
}
