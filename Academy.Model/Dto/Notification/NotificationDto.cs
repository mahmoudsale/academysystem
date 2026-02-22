using Academy.Models.Models;

namespace Academy.Model.Dto.Notification
{
    public class NotificationDto : EntityBase
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string RecipientUserId { get; set; }
        public string RecipientUserPhone { get; set; }
        public string TemplateName { get; set; }
        public string? EmailMessage { get; set; }
        public string? WhatsAppMessage { get; set; }
        public string? SmsMessage { get; set; }
        public bool IsSent { get; set; }
        public bool IsWhatsAppSent { get; set; }
        public bool IsSmsSent { get; set; }
        public string? Link { get; set; }
        public DateTime? SentDate { get; set; }


    }
    public class NotificationRequestDto
    {
        public string Title { get; set; }
        public string RecipientUserId { get; set; }
        public string TemplateName { get; set; }
        public string EmailMessage { get; set; }
        public string WhahtsAooMessage { get; set; }
        public string SmsMessage { get; set; }

    }
}
