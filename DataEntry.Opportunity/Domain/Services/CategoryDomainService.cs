//using DataEntry.Opportunity.Domain.Entities;
//using DataEntry.Opportunity.Domain.Interfaces.Repositories;
//using DataEntry.Opportunity.Domain.Interfaces.Services;
//using DataEntry.Shared.Common.Interfaces;
//using DataEntry.Shared.Common.Services;

//namespace DataEntry.Opportunity.Domain.Services
//{
//    public class CategoryDomainService(
//        ICategoryRepository categoryRepository, 
//        IUnitOfWork unitOfWork) : GenericDomainService<Category>(categoryRepository, unitOfWork), ICategoryDomainService
//    {
//        private ICategoryRepository _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
//    }
//}
