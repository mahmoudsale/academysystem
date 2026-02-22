namespace Academy.Model.Dto
{
    public class SearchDto
    {
        public string SortDir { get; set; }
        public string SortBy { get; set; }
        public string SearchData { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
    }
}
