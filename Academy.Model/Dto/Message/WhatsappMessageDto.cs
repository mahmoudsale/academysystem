using Academy.Models.Models;

namespace Academy.Model.Dto.Message
{
    public class WhatsappMessageDto : EntityBase
    {
        public int Id { get; set; }
        public string To { get; set; }
        public string From { get; set; }
        public DateTime SendDate { get; set; }
        public string SentMessage { get; set; }
        public string TemplateName { get; set; }
        public string Status { get; set; }
        public string ResultObject { get; set; }
        public string Type { get; set; } = "automatic";
        public bool IsRead { get; set; }
    }


    public class CustomDocumentMessageParameter
    {
        public string Link { get; set; }
        public string Filename { get; set; }
        public string Caption { get; set; }
    }
}
