namespace Academy.Model.Dto.Salary
{
    public class TeacherResponseSalaryDto
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }

        public string TeacherName { get; set; }

        public decimal? FixedSalary { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public int TotalSessions { get; set; }

        public decimal TotalHours { get; set; }

        public decimal TotalSalary { get; set; }
        public int StatusId { get; set; }

        public string? StatusAr { get; set; }

        public string? StatusEng { get; set; }
        public string? Notes { get; set; }
        public string CurrencyName { get; set; }
    }
}
