using Academy.Models.Models;

namespace Academy.Repository.Interface
{
    public interface IApplicationUserDocumentRepository
    {
        void CreateApplicationUserDocument(ApplicationUserDocument applicationUserDocument);
        Task<IEnumerable<ApplicationUserDocument>> ListUserDocumentAsync(Guid UserId);
        Task<bool> UserhasDocument(Guid userId, int documentId);
        void RemoveDocumentFromUser(ApplicationUserDocument applicationUserDocument);
        Task<ApplicationUserDocument> FindByDocumentIdandUserId(int DocumetnId, Guid userId);
    }


    public interface IApplicationUserDocumentCategoryRepository
    {
        Task<IEnumerable<ApplicationUserDocumentCategory>> ListUserDocumentCategoryAsync(Guid UserId);
        Task<bool> UserhasCategory(Guid userId, int categoryId);
        Task<ApplicationUserDocumentCategory> FindByCategoryIdandUserId(int CategoryId, Guid userId);
        void RemoveCategoryFromUser(ApplicationUserDocumentCategory applicationUserDocumentCategory);
        void CreateApplicationUserDocumentCategory(ApplicationUserDocumentCategory ApplicationUserDocumentCategory);
    }



}
