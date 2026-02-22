using Academy.Model.Resources;
using Academy.Models.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
//using Microsoft.AspNetCore.Mvc.Rendering;
namespace Academy.Model.Dto.City
{
    public class CityDto : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "NameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Name", ResourceType = typeof(ModelResources))]
        public string CityName { get; set; }


        [Required(ErrorMessageResourceName = "TimeZoneIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "TimemZone", ResourceType = typeof(ModelResources))]
        public int CityTimeZoneId { get; set; }
        [ValidateNever]
        public List<SelectListItem> TimeZonesList { get; set; }

        [ValidateNever]
        public bool? IsTimeZoneChanged { get; set; }
    }
}
