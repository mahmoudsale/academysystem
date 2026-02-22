namespace Academy.Models.Models
{
    public class SessionAttachment : EntityBase
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public string FileName { get; set; }
        public string FileLink { get; set; }
        public string FileUrl { get; set; }

    }
}
