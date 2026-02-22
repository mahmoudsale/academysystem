using Academy.Model.Resources;
using Academy.Models.Models;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Post
{
    public class PostCategory : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "CategoryNameArabicIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "CategoryNameArabic", ResourceType = typeof(ModelResources))]

        public string NameAr { get; set; }

        [Required(ErrorMessageResourceName = "CategoryNameEnglishIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "CategoryNameEnglish", ResourceType = typeof(ModelResources))]

        public string NameEng { get; set; }
    }
}
