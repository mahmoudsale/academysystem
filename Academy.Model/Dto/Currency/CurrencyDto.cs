using Academy.Model.Resources;
using Academy.Models.Models;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Currency
{
    public class CurrencyDto : EntityBase
    {
        public int Id { get; set; }
        [Required(ErrorMessageResourceName = "NameIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Name", ResourceType = typeof(ModelResources))]
        public string Name { get; set; }
        [Required(ErrorMessageResourceName = "RateIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Rate", ResourceType = typeof(ModelResources))]
        public decimal Rate { get; set; }

    }
}
