using Academy.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Post
{
    public class PostDto : EntityBase
    {
        public int Id { get; set; }

        [Required(ErrorMessageResourceName = "HeaderArabicIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "HeaderArabic", ResourceType = typeof(Resources.ModelResources))]
        public string HeaderAr { get; set; }

        [Required(ErrorMessageResourceName = "HeaderEnglishIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "HeaderEnglish", ResourceType = typeof(Resources.ModelResources))]
        public string HeaderEng { get; set; }

        [Required(ErrorMessageResourceName = "ContentArabicIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "ContentArabic", ResourceType = typeof(Resources.ModelResources))]
        public string ContentAr { get; set; }

        [Required(ErrorMessageResourceName = "ContentEnglishIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "ContentEnglish", ResourceType = typeof(Resources.ModelResources))]
        public string ContentEng { get; set; }

        [Required(ErrorMessageResourceName = "CategoryIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "Category", ResourceType = typeof(Resources.ModelResources))]
        public int CategoryId { get; set; }

        [ValidateNever]
        public List<SelectListItem> Categories { get; set; }
        public IFormFile? Image { get; set; }

        public string? ImagePath { get; set; }


        [Required(ErrorMessageResourceName = "DescriptionArabicIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "DescriptionArabic", ResourceType = typeof(Resources.ModelResources))]
        public string DescriptionAr { get; set; }

        [Required(ErrorMessageResourceName = "DescriptionEnglishIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "DescriptionEnglish", ResourceType = typeof(Resources.ModelResources))]
        public string DescriptionEng { get; set; }

        //[Required(ErrorMessageResourceName = "StatusIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        //[Display(Name = "Status", ResourceType = typeof(Resources.ModelResources))]
        public int? Status { get; set; }
    }
    public class PostResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string HeaderAr { get; set; }
        public string HeaderEng { get; set; }
        public string ContentAr { get; set; }
        public string ContentEng { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionEng { get; set; }
        public int Status { get; set; }
        public string StatusAr { get; set; }
        public string StatusEng { get; set; }
        public string CategoryNameAr { get; set; }
        public string CategoryNameEng { get; set; }
        public string ImageUrl { get; set; }
        public string ImagePath { get; set; }

    }
}
