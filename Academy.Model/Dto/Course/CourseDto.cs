using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Course
{
    public class CourseDto : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "TitleArabicIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleArabic", ResourceType = typeof(ModelResources))]
        public string TitleAr { get; set; }
        [Display(Name = "TitleEnglish", ResourceType = typeof(ModelResources))]
        public string TitleEng { get; set; }
        [Display(Name = "DescriptionArabic", ResourceType = typeof(ModelResources))]
        public string DescriptionAr { get; set; }
        [Display(Name = "DescriptionEnglish", ResourceType = typeof(ModelResources))]
        public string DescriptionEng { get; set; }
        [Display(Name = "ImageWraper", ResourceType = typeof(ModelResources))]
        public IFormFile? ImageWraper { get; set; }
        public string? FileName { get; set; }
    }
}
