using Academy.Model.Resources;
using Academy.Models.CustomValidationAttribute;
using Academy.Models.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Calender
{
    public class CalenderDto : EntityBase
    {

        public CalenderDto()
        {
            Date = DateTime.Now;
        }
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "StudentIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Student", ResourceType = typeof(ModelResources))]
        public int StudentId { get; set; }


        [Required(ErrorMessageResourceName = "TeacherIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Teacher", ResourceType = typeof(ModelResources))]
        public int TeacherId { get; set; }



        [Required(ErrorMessageResourceName = "CourseIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Course", ResourceType = typeof(ModelResources))]
        public int CourseId { get; set; }


        //[FutureDateAttribute]
        [FutureDate(ErrorMessage = "Date must be today or in the future.")]
        [Required(ErrorMessageResourceName = "DateIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Date", ResourceType = typeof(ModelResources))]
        public DateTime Date { get; set; }




        [Display(Name = "SaturDay", ResourceType = typeof(ModelResources))]
        public bool SaturDay { get; set; }


        [Display(Name = "SaturDayFromTime", ResourceType = typeof(ModelResources))]
        [RequiredIf("SaturDay", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        public string? SaturDayFromTime { get; set; }


        [Display(Name = "SaturDayToTime", ResourceType = typeof(ModelResources))]
        [RequiredIf("SaturDay", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        public string? SaturDayToTime { get; set; }



        [Display(Name = "SunDay", ResourceType = typeof(ModelResources))]
        public bool SunDay { get; set; }

        [RequiredIf("SunDay", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "SunDayFromTime", ResourceType = typeof(ModelResources))]
        public string? SunDayFromTime { get; set; }


        [Display(Name = "SunDayToTime", ResourceType = typeof(ModelResources))]
        [RequiredIf("SunDay", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        public string? SunDayToTime { get; set; }


        [Display(Name = "MonDay", ResourceType = typeof(ModelResources))]
        public bool MonDay { get; set; }

        [RequiredIf("MonDay", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "MonDayFromTime", ResourceType = typeof(ModelResources))]
        public string? MonDayFromTime { get; set; }

        [RequiredIf("MonDay", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "MonDayToTime", ResourceType = typeof(ModelResources))]
        public string? MonDayToTime { get; set; }


        [Display(Name = "Tuesday", ResourceType = typeof(ModelResources))]
        public bool Tuesday { get; set; }

        [RequiredIf("Tuesday", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TuesDayFromTime", ResourceType = typeof(ModelResources))]
        public string? TuesDayFromTime { get; set; }

        [RequiredIf("Tuesday", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TuesDayToTime", ResourceType = typeof(ModelResources))]
        public string? TuesDayToTime { get; set; }


        [Display(Name = "Wednesday", ResourceType = typeof(ModelResources))]
        public bool Wednesday { get; set; }

        [RequiredIf("Wednesday", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "WednesdayFromTime", ResourceType = typeof(ModelResources))]
        public string? WednesdayFromTime { get; set; }

        [RequiredIf("Wednesday", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "WednesdayToTime", ResourceType = typeof(ModelResources))]
        public string? WednesdayToTime { get; set; }

        [Display(Name = "Thursday", ResourceType = typeof(ModelResources))]
        public bool Thursday { get; set; }

        [RequiredIf("Thursday", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "ThursdayFromTime", ResourceType = typeof(ModelResources))]
        public string? ThursdayFromTime { get; set; }

        [RequiredIf("Thursday", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "ThursdayToTime", ResourceType = typeof(ModelResources))]
        public string? ThursdayToTime { get; set; }


        [Display(Name = "Friday", ResourceType = typeof(ModelResources))]
        public bool Friday { get; set; }

        [RequiredIf("Friday", true, ErrorMessageResourceName = "FromTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "FridayFromTime", ResourceType = typeof(ModelResources))]
        public string? FridayFromTime { get; set; }

        [RequiredIf("Friday", true, ErrorMessageResourceName = "ToTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "FridayToTime", ResourceType = typeof(ModelResources))]
        public string? FridayToTime { get; set; }

        [Display(Name = "Note", ResourceType = typeof(ModelResources))]
        public string? CreationNote { get; set; }

        [Display(Name = "ZoomLink", ResourceType = typeof(ModelResources))]
        [Required(ErrorMessageResourceName = "ZoomLinkIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        public string SessionLink { get; set; }



        [ValidateNever]
        public List<SelectListItem> StudentList { get; set; }

        [ValidateNever]
        public List<SelectListItem> TeacherList { get; set; }
        [ValidateNever]
        public List<SelectListItem> CourseList { get; set; }

        //public List<SelectListItem> Teacher { get; set; }
    }

    //public class SessionDays : EntityBase
    //{
    //    public int MasterId { get; set; }
    //    public DayOfWeek DayOfWeek { get; set; }
    //    public string FromTime { get; set; }
    //    public string ToTime { get; set; }
    //    public string SessionLink { get; set; }

    //}
}
