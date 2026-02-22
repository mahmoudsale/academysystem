using Academy.Model.Dto.Post;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Repository.Interface
{
    public interface IPostCategoryRepository
    {
        Task<IEnumerable<PostCategory>> ListAsync(); 
        void CreatePostCategory(PostCategory postCategory);
        void UpdatePostCategory(PostCategory postCategory);
         void DeletePostCategory(PostCategory postCategory);

        Task<PostCategory> FindByIdAsync(int Id);
    }
}
