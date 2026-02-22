using Academy.Model.Dto.Notification;
using Academy.Model.Dto.Student;
using Academy.Model.Dto.StudentInvoice;

namespace Academy.Model.Dto.Family
{
    public class FamilyProfileViewModel
    {
        public FamilyResponseDto FamilyDetails { get; set; }
        public List<StudentResponseDto> Students { get; set; } = new();
        public List<NotificationDto> Notifications { get; set; } = new();
        public List<StudentInvoiceResponseDto> Invoices { get; set; } = new();
    }
}