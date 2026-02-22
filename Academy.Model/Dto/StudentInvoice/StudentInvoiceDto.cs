using Academy.Models.Models;

namespace Academy.Model.Dto.StudentInvoice
{
    public class StudentInvoiceDto : EntityBase
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int MonthId { get; set; }
        public int YearId { get; set; }

        public int? TotalSessions { get; set; }
        public decimal? TotalHours { get; set; }
        public decimal? TotalAmount { get; set; }

        public decimal? CreditHours { get; set; }
        public decimal? DebitHours { get; set; }
        public decimal? CreditAmount { get; set; }
        public decimal? DebitAmount { get; set; }

        public decimal? PrevCreditHours { get; set; }
        public decimal? PrevDebitHours { get; set; }
        public decimal? PrevCreditAmount { get; set; }
        public decimal? PrevDebitAmount { get; set; }

        public int? PrevMonthId { get; set; }
        public int? PrevYearId { get; set; }
        public int StatusId { get; set; }
        public decimal? NetAmount { get; set; }
        public string Notes { get; set; }

        public decimal? CurrentBalance { get; set; }
        public string? BalanceType { get; set; }
    }
}
