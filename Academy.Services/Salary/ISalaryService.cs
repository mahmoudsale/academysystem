using Academy.Model.Dto.Salary;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Salary
{
    public interface ISalaryService
    {
        Task<ServiceResponse<TeacherSalaryDto>> Insert(TeacherSalaryDto dto);
        Task<ServiceResponse<TeacherSalaryDto>> GetById(int Id);
        Task<ServiceResponse<TeacherResponseSalaryDto>> FindById(int Id);
        Task<ServiceResponse<List<TeacherResponseSalaryDto>>> GetAll(SalarySearchDto? dto);
        Task<ServiceResponse<TeacherSalaryDto>> Update(TeacherSalaryDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}
