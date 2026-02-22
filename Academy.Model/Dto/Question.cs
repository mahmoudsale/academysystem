
using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Models.Models
{
    public class Question : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "TitleArabicIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleArabic", ResourceType = typeof(ModelResources))]
        public string TitleAr { get; set; }

        [Required(ErrorMessageResourceName = "TitleEnglishIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleEnglish", ResourceType = typeof(ModelResources))]
        public string TitleEng { get; set; }

        [Required(ErrorMessageResourceName = "AnswerArIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "AnswerAr", ResourceType = typeof(ModelResources))]
        public string AnswerAr { get; set; }

        [Required(ErrorMessageResourceName = "AnswerEngIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "AnswerEng", ResourceType = typeof(ModelResources))]
        public string AnswerEng { get; set; }

    }
}
