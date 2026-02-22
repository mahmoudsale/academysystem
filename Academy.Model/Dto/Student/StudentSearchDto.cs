namespace Academy.Model.Dto.Student
{
    public class StudentSearchDto : SearchDto
    {
        public int? CityId { get; set; }
        public int? TeacherId { get; set; }
        public int? FamilyId { get; set; }
    }
}
