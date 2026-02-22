using Academy.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Document
{

    public class DocumentDto : EntityBase
    {
        public int Id { get; set; }

        [Required(ErrorMessageResourceName = "TitleArIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "TitleAr", ResourceType = typeof(Resources.ModelResources))]
        public string TitleAr { get; set; }

        [Required(ErrorMessageResourceName = "TitleEngIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "TitleEng", ResourceType = typeof(Resources.ModelResources))]
        public string TitleEng { get; set; }

        [Required(ErrorMessageResourceName = "DescriptionArIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "DescriptionAr", ResourceType = typeof(Resources.ModelResources))]
        public string DescriptionAr { get; set; }

        [Required(ErrorMessageResourceName = "DescriptionEngIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "DescriptionEng", ResourceType = typeof(Resources.ModelResources))]
        public string DescriptionEng { get; set; }

        [Required(ErrorMessageResourceName = "FileIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "File", ResourceType = typeof(Resources.ModelResources))]
        public IFormFile FileName { get; set; }

        [Required(ErrorMessageResourceName = "CategoryIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "Category", ResourceType = typeof(Resources.ModelResources))]
        public int DocumentCategoryId { get; set; }
        [ValidateNever]
        public List<SelectListItem> DocumentCategoryList { get; set; }
    }
}
