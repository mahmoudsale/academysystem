using Academy.Model.Dto.Post;
using Academy.Repository.Interface;

namespace Academy.Repository.Implementation
{
    public class PostCategoryRepository : IPostCategoryRepository
    {
        private readonly IGenericDapperRepository _unitOfWork;

        public PostCategoryRepository(IGenericDapperRepository genericConnectionFactory)
        {
            this._unitOfWork = genericConnectionFactory;
        }
        public void CreatePostCategory(PostCategory postCategory)
        {
            throw new NotImplementedException();
        }

        public void DeletePostCategory(PostCategory postCategory)
        {
            throw new NotImplementedException();
        }

        public Task<PostCategory> FindByIdAsync(int Id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PostCategory>> ListAsync()
        {
            throw new NotImplementedException();
        }

        public void UpdatePostCategory(PostCategory postCategory)
        {
            throw new NotImplementedException();
        }
    }
}
