namespace Academy.MVC.Models
{
    public class MessagesDropdownViewModel
    {
        public List<ChatConversationViewModel> Conversations { get; set; } = new List<ChatConversationViewModel>();
        public int UnreadMessagesCount { get; set; }
    }
}