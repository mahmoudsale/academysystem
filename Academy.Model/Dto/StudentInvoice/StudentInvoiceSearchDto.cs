namespace Academy.Model.Dto.StudentInvoice
{
    public class StudentInvoiceSearchDto : SearchDto
    {
        public int? YearId { get; set; }
        public int? MonthId { get; set; }
        public int? StudentId { get; set; }
        public int? StatusId { get; set; }
        public int? PrevMonthId { get; set; }
        public int? PrevYearId { get; set; }
        public int? FamilyId { get; set; }
    }
}
