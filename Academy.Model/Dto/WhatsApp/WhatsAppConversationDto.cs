namespace Academy.Model.Dto.WhatsApp
{
    public class WhatsAppConversationDto
    {
        public int ConversationId { get; set; }
        public string PhoneNumber { get; set; }
        public string ContactName { get; set; }
        public string LastMessage { get; set; }
        public DateTime LastMessageDate { get; set; }
        public int UnreadCount { get; set; }
    }
}