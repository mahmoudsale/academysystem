using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Session
{
    public class StartSessionDto
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "StartSessionNoteIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "StartSessionNote", ResourceType = typeof(ModelResources))]
        public string StartNote { get; set; }
    }
}
