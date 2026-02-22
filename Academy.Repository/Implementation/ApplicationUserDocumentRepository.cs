using Academy.Models.Models;
using Academy.Repository.Interface;

namespace Academy.Repository.Implementation
{
    public class ApplicationUserDocumentRepository : IApplicationUserDocumentRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public ApplicationUserDocumentRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public void CreateApplicationUserDocument(ApplicationUserDocument applicationUserDocument)
        {
            throw new NotImplementedException();
        }

        public Task<ApplicationUserDocument> FindByDocumentIdandUserId(int DocumetnId, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ApplicationUserDocument>> ListUserDocumentAsync(Guid UserId)
        {
            throw new NotImplementedException();
        }

        public void RemoveDocumentFromUser(ApplicationUserDocument applicationUserDocument)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UserhasDocument(Guid userId, int documentId)
        {
            throw new NotImplementedException();
        }
    }





    public class ApplicationUserDocumentCategoryRepository : IApplicationUserDocumentCategoryRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public ApplicationUserDocumentCategoryRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }

        public void CreateApplicationUserDocumentCategory(ApplicationUserDocumentCategory ApplicationUserDocumentCategory)
        {
            throw new NotImplementedException();
        }

        public Task<ApplicationUserDocumentCategory> FindByCategoryIdandUserId(int CategoryId, Guid userId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<ApplicationUserDocumentCategory>> ListUserDocumentCategoryAsync(Guid UserId)
        {
            throw new NotImplementedException();
        }

        public void RemoveCategoryFromUser(ApplicationUserDocumentCategory applicationUserDocumentCategory)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UserhasCategory(Guid userId, int categoryId)
        {
            throw new NotImplementedException();
        }
    }

}
