namespace Academy.Model.Dto.Salary
{
    public class SalarySearchDto : SearchDto
    {
        public int? YearId { get; set; }
        public int? MonthId { get; set; }
        public int? SubledgerId { get; set; }
        public int? StatusId { get; set; }

    }
}
