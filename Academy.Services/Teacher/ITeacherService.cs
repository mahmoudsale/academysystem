using Academy.Model.Dto.Student;
using Academy.Model.Dto.Teacher;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Teacher
{
    public interface ITeacherService
    {
        Task<ServiceResponse<TeacherDto>> Insert(TeacherDto dto);
        Task<ServiceResponse<TeacherDto>> GetById(int Id);
        Task<ServiceResponse<TeacherResponseDto>> FindById(int Id);

        Task<ServiceResponse<List<TeacherResponseDto>>> GetAll(TeacherSearchDto? dto);
        Task<ServiceResponse<TeacherDto>> Update(TeacherDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
        Task<ServiceResponse<List<UnavailableSlotDto>>> GetUnavailableSlots(int teacherId);

        Task<ServiceResponse<UnavailableSlotDto>> InsertUnAvailableSlot(UnavailableSlotDto dto);
    }
}
