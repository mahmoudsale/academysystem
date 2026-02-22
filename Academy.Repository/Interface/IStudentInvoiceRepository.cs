using Academy.Model.Dto.StudentInvoice;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IStudentInvoiceRepository
    {
        Task<StudentInvoiceDto> Insert(StudentInvoiceDto dto);
        Task<StudentInvoiceDto> Update(StudentInvoiceDto dto);
        Task<StudentInvoiceDto> GetById(int Id);
        Task<StudentInvoiceResponseDto> FindById(int Id);

        Task<RepositoryResponse<List<StudentInvoiceResponseDto>>> GetAll(StudentInvoiceSearchDto dto);

        Task<RepositoryResponse<List<StudentInvoiceSessions>>> GetInvoiceDetails(StudentInvoiceSearchDto dto);
        Task<int> Delete(int Id);
    }
}
