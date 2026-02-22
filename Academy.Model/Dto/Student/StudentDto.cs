using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Student
{
    public class StudentDto : EntityBase
    {
        public int Id { get; set; }


        [Required(ErrorMessageResourceName = "CodeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Code", ResourceType = typeof(ModelResources))]
        public int Code { get; set; }

        [Required(ErrorMessageResourceName = "FullNameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "FullName", ResourceType = typeof(ModelResources))]
        public string FullName { get; set; }



        [Required(ErrorMessageResourceName = "EmailIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Email", ResourceType = typeof(ModelResources))]
        public string Email { get; set; }


        [Required(ErrorMessageResourceName = "PhoneIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Phone", ResourceType = typeof(ModelResources))]
        public string Phone { get; set; }

        [Required(ErrorMessageResourceName = "StudentHourAmountIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "StudentHourAmount", ResourceType = typeof(ModelResources))]
        public double StudentHourAmount { get; set; } = 0;


        [Required(ErrorMessageResourceName = "CityIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "City", ResourceType = typeof(ModelResources))]
        public int CityId { get; set; }


        //[Display(Name = "Family", ResourceType = typeof(ModelResources))]
        public int? FamilyId { get; set; }


        [Required(ErrorMessageResourceName = "CurrencyIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Currency", ResourceType = typeof(ModelResources))]
        public int CurrencyId { get; set; }


        [Display(Name = "StudentUrl", ResourceType = typeof(ModelResources))]
        public string? Url { get; set; }

        [Display(Name = "Image", ResourceType = typeof(ModelResources))]
        public IFormFile? Image { get; set; }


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

        //[Display(Name = "RelatedAcademy", ResourceType = typeof(ModelResources))]
        //public int RelatedAcademy { get; set; }

        [Required(ErrorMessageResourceName = "LanguageIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Language", ResourceType = typeof(ModelResources))]
        public int Language { get; set; }

        [ValidateNever]
        public List<SelectListItem> CityList { get; set; }


        [ValidateNever]
        public List<SelectListItem> LanguageList { get; set; }

        [ValidateNever]
        public List<SelectListItem> CurrencyList { get; set; }

        [ValidateNever]
        public List<SelectListItem> FamilyList { get; set; }
        [ValidateNever]
        public bool IsCityChanged { get; set; }
        [ValidateNever]
        public string? OldCityTimeZone { get; set; }

    }


    public class StudentLink
    {
        public int Id { get; set; }
        public int StudentLinkId { get; set; }
        public int StudentFromId { get; set; }
        public int StudentToId { get; set; }
        public int ParentId { get; set; }

    }
    public enum RelatedAcademy
    {
        [Display(Name = "Afwah", ResourceType = typeof(ModelResources))]
        Afwah = 1,
        [Display(Name = "Shorouq", ResourceType = typeof(ModelResources))]
        Shorouq = 2
    }
}
