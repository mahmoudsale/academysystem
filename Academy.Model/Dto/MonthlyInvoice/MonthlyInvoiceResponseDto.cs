using Academy.Models.Models;

namespace Academy.Model.Dto.MonthlyInvoice
{
    public class MonthlyInvoiceResponseDto : EntityBase
    {
        public int Id { get; set; }
        public int SubledgerType { get; set; }
        public int SubledgerId { get; set; }
        public string SubledgerName { get; set; }
        public int YearId { get; set; }
        public int MonthId { get; set; }
        public string MonthNameAr { get; set; }
        public string MonthNameEng { get; set; }
        public int InvoiceStatus { get; set; }
        public int SessionCount { get; set; }
        public string Message { get; set; }
        public double InvoiceAmount { get; set; }
        public decimal RequiredAmount { get; set; }

    }
}
