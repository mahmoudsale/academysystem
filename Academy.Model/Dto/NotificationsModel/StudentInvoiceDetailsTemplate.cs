using Academy.Model.Dto.StudentInvoice;

namespace Academy.Model.Dto.NotificationsModel
{
    public class StudentInvoiceDetailsTemplate : BaseNotification
    {
        //public StudentInvoiceDetails InvoiceDetails { get; set; }
        public StudentInvoiceResponseDto InvoiceDetails { get; set; }
        public string PdfUrl { get; set; }
    }
    public class StudentInvoiceDetailsTemplateWhatsApp : BaseNotification
    {
        public string StudentName { get; set; }
        public string InvoiceNumber { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string TotalSessions { get; set; }
        public string TotalHours { get; set; }
        public string TotalAmount { get; set; }
        public string NetAmount { get; set; }
        public string PdfUrl { get; set; }
    }

}
