using Academy.Model.Dto.Document;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Document
{
    public interface IDocumentService
    {
        // Document methods
        Task<ServiceResponse<DocumentDto>> InsertDocument(DocumentDto dto);
        Task<ServiceResponse<DocumentDto>> UpdateDocument(DocumentDto dto);
        Task<ServiceResponse<int>> DeleteDocument(int Id);
        Task<ServiceResponse<DocumentResponseDto>> GetDocumentById(int Id);
        Task<ServiceResponse<List<DocumentResponseDto>>> GetAllDocuments(DocumentSearchDto? dto);

        // DocumentCategory methods
        Task<ServiceResponse<DocumentCategoryDto>> InsertDocumentCategory(DocumentCategoryDto dto);
        Task<ServiceResponse<DocumentCategoryDto>> UpdateDocumentCategory(DocumentCategoryDto dto);
        Task<ServiceResponse<int>> DeleteDocumentCategory(int Id);
        Task<ServiceResponse<DocumentCategoryResponseDto>> GetDocumentCategoryById(int Id);
        Task<ServiceResponse<List<DocumentCategoryResponseDto>>> GetAllDocumentCategories(DocumentCategorySearchDto? dto);
    }
}
