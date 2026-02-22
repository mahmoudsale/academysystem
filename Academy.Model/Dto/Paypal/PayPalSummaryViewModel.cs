namespace Academy.Model.Dto.Paypal
{
    public class PayPalSummaryViewModel
    {
        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string CaptureId { get; set; }
    }

}
