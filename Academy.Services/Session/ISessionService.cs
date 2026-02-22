using Academy.Model.Dto.Dashboard;
using Academy.Model.Dto.Session;
using Academy.Models.Models;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Session
{
    public interface ISessionService
    {
        Task<ServiceResponse<SessionDto>> Insert(SessionDto dto);
        Task<ServiceResponse<SessionDto>> GetById(int Id);
        Task<ServiceResponse<SessionResponseDto>> FindById(int Id);
        Task<ServiceResponse<List<SessionResponseDto>>> GetAll(SessionSearchDto? dto);
        Task<ServiceResponse<SessionDto>> Update(SessionDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
        Task<ServiceResponse<DashboardSummary>> DashboardSummary(int yearId, int monthId, int UserType, int UserContextId);
        Task<ServiceResponse<SessionDto>> EndSession(SessionEndDto dto);
        Task<ServiceResponse<SessionDto>> UpdateSessionReport(SessionUpdateReport dto);
        Task<ServiceResponse<SessionDto>> CloseSession(SessionCloseDto dto);


        Task<ServiceResponse<SessionAttachment>> InsertAttachment(SessionAttachment dto);
        Task<ServiceResponse<List<SessionAttachment>>> GetAttachmentBySessionId(int sessionId);
        Task<ServiceResponse<SessionAttachment>> GetAttachmentByAttachmentId(int Id);
        Task<ServiceResponse<int>> DeleteAttachment(int attachmentId);
    }
}
