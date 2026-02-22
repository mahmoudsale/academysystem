using Academy.Model.Dto.Post;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Post
{
    public interface IPostService
    {
        Task<ServiceResponse<PostDto>> Insert(PostDto dto);
        Task<ServiceResponse<PostDto>> GetById(int Id);
        Task<ServiceResponse<PostResponseDto>> FindById(int Id);
        Task<ServiceResponse<List<PostResponseDto>>> GetAll(PostSearchDto dto);
        Task<ServiceResponse<List<PostCategory>>> GetPostCategories();
        Task<ServiceResponse<PostDto>> Update(PostDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}
