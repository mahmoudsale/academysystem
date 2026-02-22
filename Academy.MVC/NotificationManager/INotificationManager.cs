using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;

namespace Academy.MVC.NotificationManager
{
    public interface INotificationManager
    {
        //Task SendAsync<T>(NotificationDto dto, T model, string lang = "English") where T : BaseNotification;
        Task SendAsync<T, W>(NotificationDto dto, T model, W whatsappModel, string lang = "English") where T : BaseNotification where W : BaseNotification;
    }
}
