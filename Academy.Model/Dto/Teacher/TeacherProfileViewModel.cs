using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.Salary;

namespace Academy.Model.Dto.Teacher
{
    public class TeacherProfileViewModel
    {
        public TeacherProfileViewModel()
        {
            TeacherDetails = new TeacherResponseDto();
            CalendersList = new List<CalenderResponseDto>();
            Invoices = new List<TeacherResponseSalaryDto>();
            Notifications = new List<NotificationDto>();
        }
        public TeacherResponseDto TeacherDetails { get; set; }
        public List<CalenderResponseDto> CalendersList { get; set; }
        public List<TeacherResponseSalaryDto> Invoices { get; set; }
        public List<NotificationDto> Notifications { get; set; }


    }

    public class TeacherInvoice
    {
        public int Id { get; set; }                  // Salary/Invoice ID
        public int MonthId { get; set; }             // Month number
        public int YearId { get; set; }              // Year number
        public decimal FixedSalary { get; set; }     // Fixed salary amount
        public int SessionsCount { get; set; }       // Number of sessions
        public decimal TotalHours { get; set; }      // Total hours worked
        public decimal DeductedAmount { get; set; }  // Deducted amount
        public decimal AdditionalAmount { get; set; }// Gift or additional amount
        public decimal NetSalary { get; set; }       // Net salary after deductions/additions
        public string SalaryStatus { get; set; }     // "Paid", "Pending", etc.
        public string SalaryStatusTitle { get; set; } // Display text for status badge

        // Optional: flags for UI rendering, can be added if needed
        // public bool ShowCheckBoxColumn { get; set; }
        // public bool ShowCreateSalaryButton { get; set; }
        // public bool ShowEditSalaryButton { get; set; }
        // public bool ShowMarkAsPaidSalaryButton { get; set; }
        // public bool ShowDeleteSalaryButton { get; set; }
        // public bool ShowDetailsSalaryButton { get; set; }
    }
}
