using Academy.Models.Models;

namespace Academy.Model.Dto.Message
{
    public class ChatMessageResponseDto : EntityBase
    {
        public int Id { get; set; }
        public int FromUser { get; set; }
        public int ToUser { get; set; }
        public string MessageText { get; set; }
        public DateTime SendDate { get; set; }
        public bool IsRead { get; set; }
    }
}
