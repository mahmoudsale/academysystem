namespace Academy.Model.Dto.NotificationsModel
{
    public class PasswordResetEmail : BaseNotification
    {
        public string Fullname { get; set; }
        public string ResetLink { get; set; }
    }
}