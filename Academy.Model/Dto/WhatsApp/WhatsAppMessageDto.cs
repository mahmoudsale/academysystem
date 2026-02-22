using Academy.Models.Models;

namespace Academy.Model.Dto.WhatsApp
{
    public class WhatsAppMessageDto : EntityBase
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public int? FromUserId { get; set; }
        public int? ToUserId { get; set; }
        public string PhoneNumber { get; set; }
        public string ToPhoneNumber { get; set; }
        public string MessageText { get; set; }
        public string Direction { get; set; } // 'IN' or 'OUT'
        public DateTime SendDate { get; set; }
        public bool IsRead { get; set; }
        public string MessageStatus { get; set; } // Sent, Delivered, Read, Failed
        public string ExternalMessageId { get; set; }
    }
}