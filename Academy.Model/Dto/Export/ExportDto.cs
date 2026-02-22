namespace Academy.Model.Dto.Export
{
    public class ExportDto<T>
    {
        public string AcademyName { get; set; }
        public string AcademyLogo { get; set; }
        public string CurrentYear { get; set; }
        public string AcademyPhone { get; set; }
        public string AcademyEmail { get; set; }

        public List<T> ReportDetails { get; set; } = new();
    }
    public class InvoicePdf<T>
    {
        public string AcademyName { get; set; }
        public string AcademyLogo { get; set; }
        public string CurrentYear { get; set; }
        public string AcademyPhone { get; set; }
        public string AcademyEmail { get; set; }

        public T ReportDetails { get; set; }
    }
}
