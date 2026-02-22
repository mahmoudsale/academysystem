using Academy.Model.Dto.Student;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Student
{
    public interface IStudentService
    {
        Task<ServiceResponse<StudentDto>> Insert(StudentDto dto);
        Task<ServiceResponse<StudentDto>> GetById(int Id);
        Task<ServiceResponse<StudentBalance>> GetCurrentBalance(int Id);
        Task<ServiceResponse<StudentResponseDto>> FindById(int Id);

        Task<ServiceResponse<List<StudentResponseDto>>> GetAll(StudentSearchDto? dto);
        Task<ServiceResponse<StudentDto>> Update(StudentDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
        Task<ServiceResponse<StudentBalance>> ModifyBalance(StudentBalance studentBalance);
    }
}
