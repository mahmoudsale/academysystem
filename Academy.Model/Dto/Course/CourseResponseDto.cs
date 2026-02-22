using Academy.Models.Models;

namespace Academy.Model.Dto.Course
{
    public class CourseResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string TitleAr { get; set; }
        public string TitleEng { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionEng { get; set; }
        public string ImageUrl { get; set; }
    }
}
