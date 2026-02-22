using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Session
{
    public class SessionRescheduleDto
    {
        public int Id { get; set; }

        [Required(ErrorMessageResourceName = "NewDateIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "NewDate", ResourceType = typeof(ModelResources))]
        public DateTime NewDate { get; set; }


        [Required(ErrorMessageResourceName = "NewTimeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "NewTime", ResourceType = typeof(ModelResources))]
        public string NewTime { get; set; }


        [Display(Name = "Notes", ResourceType = typeof(ModelResources))]
        public string? CreationNote { get; set; }
    }
}
