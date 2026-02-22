using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.StudentInvoice;

namespace Academy.Model.Dto.Student
{
    public class StudentProfileViewModel
    {
        public StudentResponseDto StudentDetails { get; set; }
        public List<CalenderResponseDto> CalendersList { get; set; } = new();

        public List<StudentInvoiceResponseDto> Invoices { get; set; } = new();
        public List<NotificationDto> Notifications { get; set; } = new();
    }
}
