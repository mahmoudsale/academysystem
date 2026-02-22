using Academy.Models.Models;

namespace Academy.Model.Dto.NotificationsModel
{
    public class SessionReport : BaseNotification
    {
        public string CourseName { get; set; }
        public string SessionDate { get; set; }
        public string SessionTime { get; set; }
        public string SessionDuration { get; set; }
        public string TeacherName { get; set; }
        public string StudentName { get; set; }
        public string Message { get; set; }
        public string HomeWork { get; set; }
        public string AttendenceStatus { get; set; }
        public List<SessionAttachment> Attachments { get; set; }
        public string SessionLink { get; set; }
    }
    public class SessionReportWhatsApp : BaseNotification
    {
        public string CourseName { get; set; }
        public string SessionDate { get; set; }
        public string SessionTime { get; set; }
        public string SessionDuration { get; set; }
        public string TeacherName { get; set; }
        public string StudentName { get; set; }
        public string Message { get; set; }
        public string HomeWork { get; set; }
        public string AttendenceStatus { get; set; }
        public string Attachments { get; set; }
    }
}
