using Academy.Models.Models;

namespace Academy.Model.Dto.Session
{
    public class SessionDto : EntityBase
    {
        public int Id { get; set; }
        public int CalenderId { get; set; }
        public int StudentId { get; set; }
        public int TeacherId { get; set; }
        public int CourseId { get; set; }

        public DateTime Date { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime? DateStudent { get; set; }
        public DateTime? ToDateStudent { get; set; }

        public int Status { get; set; }
        public string? SessionLink { get; set; }
        public string? CreationNote { get; set; }
        public string? HomeWork { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? StartNote { get; set; }

        public double? TeacherHourAmount { get; set; }
        public double? StudentHourAmount { get; set; }

        public bool IsPaidForTeacher { get; set; }
        public bool IsPaidFromStudent { get; set; }

        public bool IsStudentNotified { get; set; }
        public DateTime? StudentNotifiedAtDate { get; set; }
        public bool IsTeacherNotified { get; set; }
        public DateTime? TeacherNotifiedAtDate { get; set; }

        public int ScheduleType { get; set; }
        public int InvoiceTypeForStudent { get; set; }
        public int InvoiceTypeForTeacher { get; set; }

        public bool IsNotClosedSessionNotified { get; set; }
        public DateTime? NotClosedSessionNotifiedNotifiedAtDate { get; set; }

        public int CurrentSessionEvaluation { get; set; }
        public int OldHomeWorkEvaluation { get; set; }
        public int SessionAttendenceStatus { get; set; }

        public int SessionDurationForStudent { get; set; }
        public int SessionDurationForTeacher { get; set; }

        public int InvoiceStatusForStudent { get; set; }
        public int InvoiceStatusForTeacher { get; set; }

        public int SessionType { get; set; }
        public int? InvoiceMonth { get; set; }
        public int? InvoiceYear { get; set; }
        public int? CreditMinues { get; set; }
        public double? CreditAmount { get; set; }
        public int? DebitMinutes { get; set; }
        public double? DebitAmount { get; set; }

        public bool IsActive { get; set; } = true;

        public int InvoiceTypeForStudentInMonthlyInvoice { get; set; }
        public int SessionDurationForStudentInMonthlyInvoice { get; set; }
        public DayOfWeek SessionDay { get; set; }


    }



    public enum UserTypeEnum
    {
        Teacher = 1,
        Student = 2,
        Family = 3,
        Admin = 0

    }



}
