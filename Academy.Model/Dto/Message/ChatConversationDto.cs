namespace Academy.Model.Dto.Message
{
    public class ChatConversationDto
    {
        public int ConversationUserId { get; set; }
        public string ContactName { get; set; }
        public string LastMessageText { get; set; }
        public DateTime LastMessageDate { get; set; }
        public int UnreadCount { get; set; }
    }
}