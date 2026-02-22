using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Models.Models
{
    public class ImportantLink : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "TitleArabicIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleArabic", ResourceType = typeof(ModelResources))]
        public string LinkTitleAr { get; set; }

        [Required(ErrorMessageResourceName = "TitleEnglishIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleEnglish", ResourceType = typeof(ModelResources))]
        public string LinkTitleENg { get; set; }



        [Required(ErrorMessageResourceName = "LinkRefIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "LinkRef", ResourceType = typeof(ModelResources))]
        public string LinkRef { get; set; }


    }


    public enum LinkRelatedTo
    {
        [Display(Name = "AfwahStudents", ResourceType = typeof(ModelResources))]
        AfwahStudents = 1,
        [Display(Name = "ShorouqStudents", ResourceType = typeof(ModelResources))]
        ShorouqStudents = 2,
        [Display(Name = "AfwahTeachers", ResourceType = typeof(ModelResources))]
        AfwahTeachers = 3,
        [Display(Name = "ShorouqTeachers", ResourceType = typeof(ModelResources))]
        ShorouqTeachers = 4,


    }
}
