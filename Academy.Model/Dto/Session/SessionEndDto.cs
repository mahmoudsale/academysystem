using Academy.Model.Resources;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Session
{
    public class SessionEndDto
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "HomeWorkIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "HomeWork", ResourceType = typeof(ModelResources))]
        public string HomeWork { get; set; }

        [Required(ErrorMessageResourceName = "SessionAttendenceStatusIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "SessionAttendenceStatus", ResourceType = typeof(ModelResources))]
        public int SessionAttendenceStatus { get; set; }

        [Required(ErrorMessageResourceName = "CurrentSessionEvaluationIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "CurrentSessionEvaluation", ResourceType = typeof(ModelResources))]
        public int CurrentSessionEvaluation { get; set; }

        [Required(ErrorMessageResourceName = "OldHomeWorkEvaluationIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "OldHomeWorkEvaluation", ResourceType = typeof(ModelResources))]
        public int OldHomeWorkEvaluation { get; set; }


        [Display(Name = "AnotherNote", ResourceType = typeof(ModelResources))]
        public string? AnotherNote { get; set; }

        [Required(ErrorMessageResourceName = "SessionDurationForStudentIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "SessionDurationForStudent", ResourceType = typeof(ModelResources))]
        public int SessionDurationForStudent { get; set; }

        [Required(ErrorMessageResourceName = "SessionDurationForTeacherIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "SessionDurationForTeacher", ResourceType = typeof(ModelResources))]
        public int SessionDurationForTeacher { get; set; }

        [ValidateNever]
        public List<SelectListItem> EvaluationsList { get; set; }
        [ValidateNever]
        public List<SelectListItem> DurationList { get; set; }

        [ValidateNever]
        public List<SelectListItem> AttendenceStatusList { get; set; }

        [ValidateNever]
        public List<IFormFile> Attachments { get; set; }
    }
}
