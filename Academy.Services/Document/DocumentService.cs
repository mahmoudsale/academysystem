using Academy.Model.Dto.Document;
using Academy.Repository.Interface;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Document
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly IDocumentCategoryRepository _documentCategoryRepository;

        public DocumentService(IDocumentRepository documentRepository, IDocumentCategoryRepository documentCategoryRepository)
        {
            _documentRepository = documentRepository;
            _documentCategoryRepository = documentCategoryRepository;
        }

        // Document methods
        public async Task<ServiceResponse<DocumentDto>> InsertDocument(DocumentDto dto)
        {
            var result = await _documentRepository.Insert(dto);
            return new ServiceResponse<DocumentDto>(result);
        }

        public async Task<ServiceResponse<DocumentDto>> UpdateDocument(DocumentDto dto)
        {
            var result = await _documentRepository.Update(dto);
            return new ServiceResponse<DocumentDto>(result);
        }

        public async Task<ServiceResponse<int>> DeleteDocument(int Id)
        {
            var result = await _documentRepository.Delete(Id);
            return new ServiceResponse<int>(result);
        }

        public async Task<ServiceResponse<DocumentResponseDto>> GetDocumentById(int Id)
        {
            var result = await _documentRepository.GetById(Id);
            return new ServiceResponse<DocumentResponseDto>(result);
        }

        public async Task<ServiceResponse<List<DocumentResponseDto>>> GetAllDocuments(DocumentSearchDto? dto)
        {
            var result = await _documentRepository.GetAll(dto ?? new DocumentSearchDto());
            return new ServiceResponse<List<DocumentResponseDto>>(result.Data, result.TotalCount);
        }

        // DocumentCategory methods
        public async Task<ServiceResponse<DocumentCategoryDto>> InsertDocumentCategory(DocumentCategoryDto dto)
        {
            var result = await _documentCategoryRepository.Insert(dto);
            return new ServiceResponse<DocumentCategoryDto>(result);
        }

        public async Task<ServiceResponse<DocumentCategoryDto>> UpdateDocumentCategory(DocumentCategoryDto dto)
        {
            var result = await _documentCategoryRepository.Update(dto);
            return new ServiceResponse<DocumentCategoryDto>(result);
        }

        public async Task<ServiceResponse<int>> DeleteDocumentCategory(int Id)
        {
            var result = await _documentCategoryRepository.Delete(Id);
            return new ServiceResponse<int>(result);
        }

        public async Task<ServiceResponse<DocumentCategoryResponseDto>> GetDocumentCategoryById(int Id)
        {
            var result = await _documentCategoryRepository.GetById(Id);
            return new ServiceResponse<DocumentCategoryResponseDto>(result);
        }

        public async Task<ServiceResponse<List<DocumentCategoryResponseDto>>> GetAllDocumentCategories(DocumentCategorySearchDto? dto)
        {
            var result = await _documentCategoryRepository.GetAll(dto ?? new DocumentCategorySearchDto());
            return new ServiceResponse<List<DocumentCategoryResponseDto>>(result.Data, result.TotalCount);
        }
    }
}
