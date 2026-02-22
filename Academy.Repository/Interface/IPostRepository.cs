using Academy.Model.Dto.Post;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IPostRepository
    {
        Task<PostDto> Insert(PostDto dto);
        Task<PostDto> Update(PostDto dto);
        Task<PostDto> GetById(int Id);
        Task<PostResponseDto> FindById(int Id);
        Task<RepositoryResponse<List<PostResponseDto>>> GetAll(PostSearchDto dto);
        Task<RepositoryResponse<List<PostCategory>>> GetPostCategories();
        Task<int> Delete(int Id);

    }
}
