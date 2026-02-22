using Academy.Model.Dto.Document;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IDocumentRepository
    {

        Task<DocumentDto> Insert(DocumentDto dto);
        Task<DocumentDto> Update(DocumentDto dto);
        Task<DocumentResponseDto> GetById(int Id);
        Task<RepositoryResponse<List<DocumentResponseDto>>> GetAll(DocumentSearchDto dto);
        Task<int> Delete(int Id);

    }
}
