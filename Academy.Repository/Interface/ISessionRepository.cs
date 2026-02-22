using Academy.Model.Dto.Dashboard;
using Academy.Model.Dto.Session;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface ISessionRepository
    {

        Task<SessionDto> Insert(SessionDto dto);

        Task<SessionDto> Update(SessionDto dto);
        Task<SessionDto> GetById(int Id);
        Task<SessionResponseDto> FindById(int Id);
        Task<bool> TeacherHasOverlap(DateTime fromDate, DateTime toDate, int TeacehrId);
        Task<bool> StudentHasOverlap(DateTime fromDate, DateTime toDate, int StudentId);
        Task<RepositoryResponse<List<SessionResponseDto>>> GetAll(SessionSearchDto dto);
        Task<int> Delete(int Id);
        Task<DashboardSummary> DashboardSummary(int yearId, int monthId, int UserType, int UserContextId);
    }
}
