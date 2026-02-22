using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Family
{
    public class FamilyDto : EntityBase
    {
        public int Id { get; set; }

        [Required(ErrorMessageResourceName = "FullNameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "FullName", ResourceType = typeof(ModelResources))]
        public string FullName { get; set; }

        [Required(ErrorMessageResourceName = "EmailIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Email", ResourceType = typeof(ModelResources))]
        public string Email { get; set; }

        [Required(ErrorMessageResourceName = "PhoneIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Phone", ResourceType = typeof(ModelResources))]
        public string Phone { get; set; }

        [Display(Name = "SecondEmail", ResourceType = typeof(ModelResources))]
        public string? SecondEmail { get; set; }

        [Display(Name = "ThirdEmail", ResourceType = typeof(ModelResources))]
        public string? ThirdEmail { get; set; }

        [Display(Name = "SecondPhone", ResourceType = typeof(ModelResources))]
        public string? SecondPhone { get; set; }

        [Display(Name = "WalletNumber", ResourceType = typeof(ModelResources))]
        public string? WalletNumber { get; set; }

        [Display(Name = "SecondWalletNumber", ResourceType = typeof(ModelResources))]
        public string? SecondWalletNumber { get; set; }

        [Display(Name = "paypalEmail", ResourceType = typeof(ModelResources))]
        public string? paypalEmail { get; set; }

        [Display(Name = "paypalEmailName", ResourceType = typeof(ModelResources))]
        public string? paypalEmailName { get; set; }

        [Display(Name = "SecondpaypalEmail", ResourceType = typeof(ModelResources))]
        public string? SecondpaypalEmail { get; set; }

        [Display(Name = "SecondpaypalEmailName", ResourceType = typeof(ModelResources))]
        public string? SecondpaypalEmailName { get; set; }

        [Display(Name = "ReciveWhatsAppMessages", ResourceType = typeof(ModelResources))]
        public bool ReciveWhatsAppMessages { get; set; }
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessageResourceName = "LanguageIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Language", ResourceType = typeof(ModelResources))]
        public int Language { get; set; }

        [ValidateNever]
        public List<SelectListItem> LanguageList { get; set; }
    }
}