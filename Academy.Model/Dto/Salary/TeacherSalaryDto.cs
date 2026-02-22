using Academy.Models.Models;

namespace Academy.Model.Dto.Salary
{
    public class TeacherSalaryDto : EntityBase
    {
        public int Id { get; set; }
        public int TeacherId { get; set; }

        public decimal? FixedSalary { get; set; }

        public int YearId { get; set; }

        public int MonthId { get; set; }

        public int TotalSessions { get; set; }

        public decimal TotalHours { get; set; }

        public decimal TotalSalary { get; set; }
        public string? Notes { get; set; }
    }

}
