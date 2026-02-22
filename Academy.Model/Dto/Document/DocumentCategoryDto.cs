using Academy.Models.Models;
using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Document
{
    public class DocumentCategoryDto : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "TitleArIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleAr", ResourceType = typeof(ModelResources)), MaxLength(150)]
        public string TitleAr { get; set; }

        [Required(ErrorMessageResourceName = "TitleEngIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TitleEng", ResourceType = typeof(ModelResources)), MaxLength(150)]
        public string TitleEng { get; set; }

    }
}
