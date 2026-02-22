using Academy.Model.Dto.Student;
using Academy.Model.Dto.Teacher;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ITeacherRepository
    {
        Task<TeacherDto> Insert(TeacherDto dto);
        Task<TeacherDto> Update(TeacherDto dto);
        Task<TeacherDto> GetById(int Id);
        Task<TeacherResponseDto> FindById(int Id);

        Task<RepositoryResponse<List<TeacherResponseDto>>> GetAll(TeacherSearchDto dto);
        Task<int> Delete(int Id);
        Task<RepositoryResponse<List<UnavailableSlotDto>>> GetUnavailableSlots(int teacherId);
        Task<UnavailableSlotDto> InsertUnAvailableSlot(UnavailableSlotDto dto);
    }
}
