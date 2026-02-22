
namespace Academy.Model.Dto.Message
{
    public class ChatMessageSearchDto : SearchDto
    {
        public int? FromUser { get; set; }
        public int? ToUser { get; set; }
        public bool? IsRead { get; set; }
    }
}
