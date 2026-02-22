namespace Academy.Model.Dto.StudentInvoice
{
    public class StudentInvoiceSessions
    {
        public int Id { get; set; }

        public DateTime DateStudent { get; set; }

        public string? TeacherName { get; set; }

        public int SessionDurationForStudentInMonthlyInvoice { get; set; }
        public int InvoiceTypeForStudentInMonthlyInvoice { get; set; }

        public string? HomeWork { get; set; }

        public string? StatusAr { get; set; }

        public string? StatusEng { get; set; }

        public string? AttendenceStatusAr { get; set; }

        public string? AttendenceStatusEng { get; set; }

        public int? InvoiceTypeForStudent { get; set; }

        public string? InvoiceTypeForStudentAr { get; set; }

        public string? InvoiceTypeForStudentEng { get; set; }

        public decimal? SessionAmountForStudent { get; set; }

        public string? SessionDebitCredit { get; set; }
    }
}
