namespace Academy.Model.Dto.Dashboard
{
    public class DashboardSummary
    {
        public int TotalSessions { get; set; }

        public int YearId { get; set; }
        public int MonthId { get; set; }
        public int TotalClasses { get; set; }
        public int TeacherApologized { get; set; }

        public int Finished { get; set; }
        public int Waiting { get; set; }
        public int Attended { get; set; }
        public int Pending { get; set; }
        public int StudentAbsent { get; set; }
        public int TeacherAbsent { get; set; }
        public int StudentApplogized { get; set; }
        public int AdminCancelled { get; set; }
        public int Unpaid { get; set; }
        public int Running { get; set; }
        public int Alternate { get; set; }
        public int Rescheduled { get; set; }
        public decimal CurrentMonthSalary { get; set; }
        public decimal DuesInvoiceForStudent { get; set; }
        public decimal DuesSalaryForTeacher { get; set; }

        #region admin part
        public decimal NotSentInvoice { get; set; }
        public decimal SentInvoice { get; set; }
        public decimal PaidInvoice { get; set; }

        #endregion




    }
}
