namespace Academy.Model.Dto.StudentInvoice
{
    public class StudentInvoiceDetails
    {
        public StudentInvoiceResponseDto InvoiceDetails { get; set; }
        public List<StudentInvoiceSessions> Sessions { get; set; }
    }
}
