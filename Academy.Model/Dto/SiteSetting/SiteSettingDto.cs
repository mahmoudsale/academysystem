using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.SiteSetting
{

    public class SiteSettingDto : EntityBase
    {


        #region Academy Contact Information
        [Required(ErrorMessageResourceName = "AcademyNameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "AcademyName", ResourceType = typeof(ModelResources))]
        public string AcademyName { get; set; }

        [Required(ErrorMessageResourceName = "AcademyEmailIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "AcademyEmail", ResourceType = typeof(ModelResources))]
        public string AcademyEmail { get; set; }


        public string? EmailLogo { get; set; }

        [Required(ErrorMessageResourceName = "AcademyPhoneNumberIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "AcademyPhoneNumber", ResourceType = typeof(ModelResources))]
        public string AcademyPhoneNumber { get; set; }


        [Required(ErrorMessageResourceName = "CityIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "City", ResourceType = typeof(ModelResources))]
        public int CityId { get; set; }
        #endregion

        #region Email and Whatsapp

        [Display(Name = "IsWhatsAppEnabled", ResourceType = typeof(ModelResources))]
        public bool IsWhatsAppEnabled { get; set; }

        //[Display(Name = "WhatsAppSenderPhoneNumber", ResourceType = typeof(ModelResources))]
        public string? WhatsAppSenderPhoneNumber { get; set; }

        //[Display(Name = "WhatsAppAccessToken", ResourceType = typeof(ModelResources))]
        public string? WhatsAppAccessToken { get; set; }

        //[Display(Name = "WhatsAppApiVersion", ResourceType = typeof(ModelResources))]
        public string? WhatsAppApiVersion { get; set; } = "v18.0";

        //[Display(Name = "WhatsAppPhoneNumberId", ResourceType = typeof(ModelResources))]
        public string? WhatsAppPhoneNumberId { get; set; }

        //[Display(Name = "WhatsAppBusinessAccountId", ResourceType = typeof(ModelResources))]
        public string? WhatsAppBusinessAccountId { get; set; }

        [Display(Name = "IsEmailMessageEnabled", ResourceType = typeof(ModelResources))]
        public bool IsEmailMessageEnabled { get; set; }

        [Display(Name = "SenderEmailAddress", ResourceType = typeof(ModelResources))]
        public string? SenderEmailAddress { get; set; }

        [Display(Name = "SenderEmailPassword", ResourceType = typeof(ModelResources))]
        public string? SenderEmailPassword { get; set; }

        [Display(Name = "SenderEmailSmtpServer", ResourceType = typeof(ModelResources))]
        public string? SenderEmailSmtpServer { get; set; }

        [Display(Name = "SmtpPortNumber", ResourceType = typeof(ModelResources))]
        public int? SmtpPortNumber { get; set; }
        #endregion

        #region Session Settings

        [Display(Name = "AllowedMinutesBeforeSessionStart", ResourceType = typeof(ModelResources))]
        public int AllowedMinutesBeforeSessionStart { get; set; } = 0;

        [Display(Name = "AllowedMinutesBeforeCancellation", ResourceType = typeof(ModelResources))]
        public int AllowedMinutesBeforeCancellation { get; set; } = 0;

        [Display(Name = "AllowedMinutesBeforeReminder", ResourceType = typeof(ModelResources))]
        public int AllowedMinutesBeforeReminder { get; set; } = 0;

        [Display(Name = "AllowedMinutesBeforeAutomaticSessionCancellation", ResourceType = typeof(ModelResources))]
        public int AllowedMinutesBeforeAutomaticSessionCancellation { get; set; } = 0;


        [Display(Name = "AllowTeacherToSendSessionReminder", ResourceType = typeof(ModelResources))]
        public bool AllowTeacherToSendSessionReminder { get; set; } = false;

        [Display(Name = "AllowedMinutesBeforeEndSessionNotEnded", ResourceType = typeof(ModelResources))]
        public int AllowedMinutesBeforeEndSessionNotEnded { get; set; } = 0;


        [Display(Name = "GenerateSessionsForNextWeeksCount", ResourceType = typeof(ModelResources))]
        public int GenerateSessionsForNextWeeksCount { get; set; } = 0;

        [Display(Name = "StartMonthForTeacherFromDay", ResourceType = typeof(ModelResources))]

        public int StartMonthForTeacherFromDay { get; set; } = 0;

        [Display(Name = "EndMonthForTeacherToDay", ResourceType = typeof(ModelResources))]
        public int EndMonthForTeacherToDay { get; set; } = 0;


        [Display(Name = "SessionPolicyForStudentAr", ResourceType = typeof(ModelResources))]
        public string? SessionPolicyForStudentAr { get; set; }

        [Display(Name = "SessionPolicyStudentEng", ResourceType = typeof(ModelResources))]
        public string? SessionPolicyStudentEng { get; set; }

        [Display(Name = "SessionPolicyArForTeacher", ResourceType = typeof(ModelResources))]
        public string? SessionPolicyArForTeacher { get; set; }

        [Display(Name = "SessionPolicyEngForTeacher", ResourceType = typeof(ModelResources))]
        public string? SessionPolicyEngForTeacher { get; set; }
        #endregion

        #region Bank Accounts

        [Display(Name = "BankAccount1", ResourceType = typeof(ModelResources))]
        public string? BankAccount1 { get; set; }


        [Display(Name = "BankAccount2", ResourceType = typeof(ModelResources))]
        public string? BankAccount2 { get; set; }

        [Display(Name = "BankAccount3", ResourceType = typeof(ModelResources))]
        public string? BankAccount3 { get; set; }
        #endregion

        #region Misc 


        [Display(Name = "EnableCloudervice", ResourceType = typeof(ModelResources))]
        public bool EnableCloudervice { get; set; }

        #endregion

        [ValidateNever]
        public List<SelectListItem> CityList { get; set; }
        public string? AcademyLogo { get; set; }
        public string? CloudServiceBaseUrl { get; set; } = "test";
    }

}
