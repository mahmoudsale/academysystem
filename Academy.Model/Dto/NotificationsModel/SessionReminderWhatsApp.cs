namespace Academy.Model.Dto.NotificationsModel
{
    public class SessionReminderWhatsApp : BaseNotification
    {
        public string CourseName { get; set; }
        public string SessionDate { get; set; }
        public string SessionTime { get; set; }
        public string SessionDuration { get; set; }
        public string TeacherName { get; set; }
        public string StudentName { get; set; }
        public string SessionLink { get; set; }
        public string Message { get; set; }
    }
}
