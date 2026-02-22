namespace Academy.Model.Dto.Calender
{
    public class CalenderSearchDto : SearchDto
    {
        public int? TeacherId { get; set; }
        public int? StudentId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
