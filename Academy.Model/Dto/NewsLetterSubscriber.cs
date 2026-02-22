namespace Academy.Models.Models
{
    public class NewsLetterSubscriber : EntityBase
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string EmailAdress { get; set; }
    }
}
