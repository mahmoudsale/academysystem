using Academy.Model.Dto.StudentInvoice;
using Academy.Shared.GenericResponse;

namespace Academy.Services.StudentInvoice
{
    public interface IStudentInvoiceService
    {
        Task<ServiceResponse<StudentInvoiceDto>> Insert(StudentInvoiceDto dto);
        Task<ServiceResponse<StudentInvoiceDto>> GetById(int Id);
        Task<ServiceResponse<StudentInvoiceResponseDto>> FindById(int Id);

        Task<ServiceResponse<List<StudentInvoiceResponseDto>>> GetAll(StudentInvoiceSearchDto? dto);

        Task<ServiceResponse<List<StudentInvoiceSessions>>> GetInvoiceDetails(StudentInvoiceSearchDto? dto);
        Task<ServiceResponse<StudentInvoiceDto>> Update(StudentInvoiceDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
        Task<ServiceResponse<int>> SendInvoice(int studentId, int monthId, int yearId);
        Task<ServiceResponse<int>> RevokeInvoice(int Id);
        Task<ServiceResponse<int>> PayInvoice(int Id);

    }
}
