using Academy.Model.Dto.WhatsApp;

namespace Academy.MVC.Models
{
    public class WhatsAppMessagesDropdownViewModel
    {
        public List<WhatsAppConversationDto> Conversations { get; set; } = new List<WhatsAppConversationDto>();
        public int UnreadMessagesCount { get; set; }
    }
}