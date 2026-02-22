namespace Academy.MVC.Models
{
    public class ChatConversationViewModel
    {
        public int ConversationUserId { get; set; }
        public string ContactName { get; set; }
        public string LastMessageText { get; set; }
        public DateTime LastMessageDate { get; set; }
        public int UnreadCount { get; set; }
        public string TimeAgo { get; set; }
    }
}