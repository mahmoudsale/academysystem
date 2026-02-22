using Academy.Model.Dto.Salary;

namespace Academy.Model.Dto.NotificationsModel
{
    public class TeacherSalaryTemplate : BaseNotification
    {
        public TeacherResponseSalaryDto Details { get; set; }
    }
    public class TeacherSalaryTemplateWhatsApp : BaseNotification
    {
        public string Month { get; set; }
        public string Year { get; set; }
        public string TotalSessions { get; set; }
        public string TotalHours { get; set; }
        public string FixedSalary { get; set; }
        public string TotalSalary { get; set; }
    }
}
