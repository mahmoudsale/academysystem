using Academy.Model.Dto.Notification;
using Academy.Shared.GenericResponse;

namespace Academy.Repository.Interface
{
    public interface INotificationRepository
    {

        Task<NotificationDto> Insert(NotificationDto dto);
        Task<NotificationDto> Update(NotificationDto dto);
        Task<NotificationResponseDto> GetById(int Id);
        Task<RepositoryResponse<List<NotificationDto>>> GetAll(NotificationSearchDto dto);
        Task<int> Delete(int Id);
    }
}
