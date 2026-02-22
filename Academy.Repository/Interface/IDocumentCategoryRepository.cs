using Academy.Model.Dto.Document;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IDocumentCategoryRepository
    {


        Task<DocumentCategoryDto> Insert(DocumentCategoryDto dto);
        Task<DocumentCategoryDto> Update(DocumentCategoryDto dto);
        Task<DocumentCategoryResponseDto> GetById(int Id);
        Task<RepositoryResponse<List<DocumentCategoryResponseDto>>> GetAll(DocumentCategorySearchDto dto);
        Task<int> Delete(int Id);
    }
}
