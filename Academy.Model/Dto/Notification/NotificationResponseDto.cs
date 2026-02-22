using Academy.Models.Models;

namespace Academy.Model.Dto.Notification
{
    public class NotificationResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string RecipientUserId { get; set; }
        public string TemplateName { get; set; }
        public string EmailMessage { get; set; }
        public string WhahtsAooMessage { get; set; }
        public string SmsMessage { get; set; }
        public bool IsSent { get; set; }
        public string Link { get; set; }
        public DateTime? SentDate { get; set; }

    }
}
