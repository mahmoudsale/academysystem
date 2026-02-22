using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Teacher
{
    public class TeacherDto : EntityBase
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

        [Display(Name = "TeascherDescription", ResourceType = typeof(ModelResources))]
        public string? Description { get; set; }

        [Display(Name = "TeascherUrl", ResourceType = typeof(ModelResources))]
        public string? Url { get; set; }
        [Display(Name = "Image", ResourceType = typeof(ModelResources))]
        public IFormFile? Image { get; set; }


        [Required(ErrorMessageResourceName = "TeacherHourAmountIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TeacherHourAmount", ResourceType = typeof(ModelResources))]
        public double TeacherHourAmount { get; set; } = 0;


        [Required(ErrorMessageResourceName = "ZoomLinkIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "ZoomLink", ResourceType = typeof(ModelResources))]
        public string ZoomLink { get; set; }



        [Required(ErrorMessageResourceName = "CodeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Code", ResourceType = typeof(ModelResources))]
        public int Code { get; set; }

        [Display(Name = "AnotherEmail", ResourceType = typeof(ModelResources))]
        public string? AnotherEmail { get; set; }

        [Display(Name = "AnotherPhone", ResourceType = typeof(ModelResources))]
        public string? AnotherPhone { get; set; }

        [Display(Name = "WalletNumber", ResourceType = typeof(ModelResources))]
        public string? WalletNumber { get; set; }

        [Display(Name = "AnotherWalletNumber", ResourceType = typeof(ModelResources))]
        public string? AnotherWalletNumber { get; set; }

        [Display(Name = "RelativePhoneNumber", ResourceType = typeof(ModelResources))]
        public string? RelativePhoneNumber { get; set; }

        [Display(Name = "AnotherRelativePhoneNumber", ResourceType = typeof(ModelResources))]
        public string? AnotherRelativePhoneNumber { get; set; }


        [Display(Name = "ReciveWhatsAppMessages", ResourceType = typeof(ModelResources))]
        public bool ReciveWhatsAppMessages { get; set; }
        public bool IsActive { get; set; } = true;




        [Display(Name = "ZoomEmail", ResourceType = typeof(ModelResources))]
        public string? ZoomEmail { get; set; }

        [Display(Name = "ZoomPassword", ResourceType = typeof(ModelResources))]
        public string? ZoomPassword { get; set; }


        [Required(ErrorMessageResourceName = "CityIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "City", ResourceType = typeof(ModelResources))]
        public int CityId { get; set; }

        [Required(ErrorMessageResourceName = "CurrencyIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Currency", ResourceType = typeof(ModelResources))]
        public int CurrencyId { get; set; }


        [Required(ErrorMessageResourceName = "LanguageIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Language", ResourceType = typeof(ModelResources))]
        public int Language { get; set; }

        [ValidateNever]
        public List<SelectListItem> CityList { get; set; }

        [ValidateNever]
        public List<SelectListItem> CurrencyList { get; set; }
        [ValidateNever]
        public List<SelectListItem> LanguageList { get; set; }


        [ValidateNever]
        public bool IsCityChanged { get; set; }
        [ValidateNever]
        public string? OldCityTimeZone { get; set; }


    }
}
