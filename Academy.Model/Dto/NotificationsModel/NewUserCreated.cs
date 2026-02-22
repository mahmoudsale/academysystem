namespace Academy.Model.Dto.NotificationsModel
{
    public class NewUserCreated : BaseNotification
    {
        public string Fullname { get; set; }
        public string UserEmail { get; set; }
        public string Password { get; set; }
        public string LoginLink { get; set; }
        public string UserName { get; set; }
    }
    public class NewUserCreatedWhatsApp : BaseNotification
    {
        public string Fullname { get; set; }
        public string UserEmail { get; set; }
        public string Password { get; set; }
        public string LoginLink { get; set; }
        public string UserName { get; set; }
    }
}
