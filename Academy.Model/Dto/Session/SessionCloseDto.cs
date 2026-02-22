using Academy.Model.Resources;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Session
{
    public class SessionCloseDto
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "HomeWorkIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "HomeWork", ResourceType = typeof(ModelResources))]
        public string HomeWork { get; set; }


        [Required(ErrorMessageResourceName = "SessionAttendenceStatusIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "SessionAttendenceStatus", ResourceType = typeof(ModelResources))]
        public int SessionAttendenceStatus { get; set; }

        public bool SendNotification { get; set; }

        [ValidateNever]
        public List<SelectListItem> AttendenceStatusList { get; set; }
    }
}
