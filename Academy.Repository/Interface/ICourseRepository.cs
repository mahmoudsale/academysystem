using Academy.Model.Dto.Course;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ICourseRepository
    {
        Task<CourseDto> Insert(CourseDto dto);
        Task<CourseDto> Update(CourseDto dto);
        Task<CourseDto> GetById(int Id);
        Task<RepositoryResponse<List<CourseResponseDto>>> GetAll(CourseSearchDto dto);
        Task<int> Delete(int Id);

    }
}
