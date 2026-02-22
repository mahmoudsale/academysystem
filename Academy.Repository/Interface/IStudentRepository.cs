using Academy.Model.Dto.Student;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface IStudentRepository
    {

        Task<StudentDto> Insert(StudentDto dto);
        Task<StudentDto> Update(StudentDto dto);
        Task<StudentDto> GetById(int Id);
        Task<StudentBalance> GetCurrentBalance(int Id);
        Task<StudentResponseDto> FindById(int Id);

        Task<RepositoryResponse<List<StudentResponseDto>>> GetAll(StudentSearchDto dto);
        Task<int> Delete(int Id);
        Task<StudentBalance> ModifyBalance(StudentBalance studentBalance);
    }
}
