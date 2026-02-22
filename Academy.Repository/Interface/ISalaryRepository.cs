using Academy.Model.Dto.Salary;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ISalaryRepository
    {


        Task<TeacherSalaryDto> Insert(TeacherSalaryDto dto);
        Task<TeacherSalaryDto> Update(TeacherSalaryDto dto);
        Task<TeacherSalaryDto> GetById(int Id);
        Task<TeacherResponseSalaryDto> FindById(int Id);
        Task<RepositoryResponse<List<TeacherResponseSalaryDto>>> GetAll(SalarySearchDto dto);
        Task<int> Delete(int Id);

    }
}
