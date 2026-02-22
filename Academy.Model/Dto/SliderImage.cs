
using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Models.Models
{
    public class SliderImage : EntityBase
    {
        [Required(ErrorMessageResourceName = "TitleArabicIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleArabic", ResourceType = typeof(ModelResources))]
        public string TitleAr { get; set; }

        [Required(ErrorMessageResourceName = "TitleEnglishIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleEnglish", ResourceType = typeof(ModelResources))]
        public string TitleEng { get; set; }
        public string FileName { get; set; }


    }
}
