using Academy.Model.Dto.Notification;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Notification
{
    public interface INotificationService
    {
        Task<ServiceResponse<NotificationDto>> Insert(NotificationDto dto);
        Task<ServiceResponse<NotificationResponseDto>> GetById(int Id);
        Task<ServiceResponse<List<NotificationDto>>> GetAll(NotificationSearchDto? dto);
        Task<ServiceResponse<NotificationDto>> Update(NotificationDto dto);
        Task<ServiceResponse<int>> Delete(int Id);
    }
}
