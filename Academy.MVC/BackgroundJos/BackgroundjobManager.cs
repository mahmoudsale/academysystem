using Academy.Model.Dto.Notification;
using Academy.Services;

namespace Academy.MVC.BackgroundJos
{
    public class BackgroundjobManager
    {
        private readonly IServiceWrapper serviceWrapper;
        private readonly IMessageService _messageService;

        public BackgroundjobManager(IServiceWrapper serviceWrapper, IMessageService service)
        {
            this.serviceWrapper = serviceWrapper;
            this._messageService = service;
        }

        public async Task SendMessageRemindersAsync()
        {
            var siteSetting = await serviceWrapper.SiteSettingService.Get();

            var notificationResponse = await serviceWrapper.NotificationService.GetAll(new NotificationSearchDto
            {
                PageSize = -1,
                IsSent = false
            });


            if (notificationResponse.Success && notificationResponse.Data != null && notificationResponse.Data.Any())
            {
                var notifications = notificationResponse.Data;

                foreach (var notification in notifications)
                {
                    bool allEmailsSent = true;
                    bool allWhatsAppsSent = true;

                    // Split safely (ignore empty entries)
                    var emails = (notification.RecipientUserId ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var phones = (notification.RecipientUserPhone ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);

                    // Send all emails
                    foreach (var email in emails)
                    {
                        if (!notification.IsSent)
                        {
                            try
                            {
                                var result = await _messageService.SendEmailAsync(
                                    email.Trim(),
                                    notification.Title,
                                    notification.EmailMessage,
                                    siteSetting.Data);

                                if (!result)
                                    allEmailsSent = false;
                            }
                            catch (Exception ex)
                            {
                                allEmailsSent = false;
                                // Log error (optional)
                                // _logger.LogError(ex, $"Failed to send email to {email}");
                            }
                        }

                    }

                    // Send all WhatsApp messages
                    if (!notification.IsWhatsAppSent)
                    {
                        foreach (var phone in phones)
                        {
                            try
                            {
                                var result = await _messageService.SendWhatsAppMessageAsync(
                                    phone.Trim(),
                                    notification.WhatsAppMessage,
                                    siteSetting.Data);

                                if (!result)
                                    allWhatsAppsSent = false;
                            }
                            catch (Exception ex)
                            {
                                allWhatsAppsSent = false;
                                // _logger.LogError(ex, $"Failed to send WhatsApp to {phone}");
                            }
                        }
                    }


                    // Update only if all messages were sent successfully
                    notification.IsSent = allEmailsSent;
                    notification.IsWhatsAppSent = allWhatsAppsSent;
                    notification.SentDate = DateTime.UtcNow;

                    await serviceWrapper.NotificationService.Update(notification);
                }

            }
        }

    }
}
