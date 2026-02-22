using Academy.Model.Dto.Course;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Course
{
    public interface ICourseService
    {
        Task<ServiceResponse<CourseDto>> Insert(CourseDto dto);
        Task<ServiceResponse<CourseDto>> GetById(int Id);
        Task<ServiceResponse<List<CourseResponseDto>>> GetAll(CourseSearchDto? dto);
        Task<ServiceResponse<CourseDto>> Update(CourseDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}
