namespace Academy.Model.Dto.Session
{
    public class SessionSearchDto : SearchDto
    {
        public int? TeacherId { get; set; }
        public int? StudentId { get; set; }
        public int? CalenderId { get; set; }
        public DateTime? SessionDate { get; set; }
        public int? YearId { get; set; }
        public int? MonthId { get; set; }
        public int? InvoiceYear { get; set; }
        public int? InvoiceMonth { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? DateStudent { get; set; }
        public DateTime? ToDateStudent { get; set; }
        public int? AttendenceStatusId { get; set; }
        public int? Status { get; set; }
        public string RequiredStatus { get; set; }
        public DayOfWeek? SessionDay { get; set; }
        public string NavigationDirection { get; set; }


    }
}
