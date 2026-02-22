namespace Academy.Models.Models
{
    public class PaymentIndicator : EntityBase
    {
        public int SubledgerType { get; set; }
        public int SubledgerId { get; set; }
        public int YearId { get; set; }
        public int MonthId { get; set; }
        public int SessionId { get; set; }
        public decimal Duration { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public int MonthOfInvoice { get; set; }
        public int YearOfInvoice { get; set; }
        public int SessionState { get; set; }

    }
}
