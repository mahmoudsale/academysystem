using Academy.Models.Models;

namespace Academy.Model.Dto.MonthlyInvoice
{
    public class MonthlyInvoiceDto : EntityBase
    {
        public int Id { get; set; }
        public int SubledgerType { get; set; }
        public int SubledgerId { get; set; }
        public int YearId { get; set; }
        public int MonthId { get; set; }
        public int InvoiceStatus { get; set; }
        public int SessionCount { get; set; }
        public string Message { get; set; }
        public double InvoiceAmount { get; set; }
        public decimal RequiredAmount { get; set; }

    }
}
