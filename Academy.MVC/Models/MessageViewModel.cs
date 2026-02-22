namespace Academy.MVC.Models
{
    public class MessageViewModel
    {
        public int SenderId { get; set; }
        public string Sender { get; set; }
        public string Text { get; set; }
        public string AvatarUrl { get; set; }
        public string TimeAgo { get; set; }
    }
}