namespace Academy.Model.Dto.Paypal
{
    public class PaypalInvoices
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public string Number { get; set; }
        public decimal? Amount { get; set; }
        public string Currency { get; set; }
        public string BillingInfo { get; set; }
        public DateTime? InvoiceDate { get; set; }
    }
}
