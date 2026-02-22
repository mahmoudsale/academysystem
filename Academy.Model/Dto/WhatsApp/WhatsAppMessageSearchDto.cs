namespace Academy.Model.Dto.WhatsApp
{
    public class WhatsAppMessageSearchDto : SearchDto
    {
        public int? ConversationId { get; set; }
        public string PhoneNumber { get; set; }
        public string Direction { get; set; }
        public bool? IsRead { get; set; }
    }
}