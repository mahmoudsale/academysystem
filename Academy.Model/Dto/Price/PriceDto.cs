using Academy.Models.Models;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Price
{
    public class PriceDto : EntityBase
    {
        public int Id { get; set; }

        [Required(ErrorMessageResourceName = "TitleArabicIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "TitleArabic", ResourceType = typeof(Resources.ModelResources))]
        public string TitleAr { get; set; }

        [Required(ErrorMessageResourceName = "TitleEnglishIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "TitleEnglish", ResourceType = typeof(Resources.ModelResources))]
        public string TitleEng { get; set; }

        [Required(ErrorMessageResourceName = "PriceNoteIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "PriceNote", ResourceType = typeof(Resources.ModelResources))]
        public string PriceNote { get; set; }

        [Required(ErrorMessageResourceName = "MinutesCategoryIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "MinutesCategory", ResourceType = typeof(Resources.ModelResources))]
        public MinutesCategory MinutesCategory { get; set; }

        [Required(ErrorMessageResourceName = "NumberOfClassPerMonthIsRequired", ErrorMessageResourceType = typeof(Resources.ModelResources))]
        [Display(Name = "NumberOfClassPerMonth", ResourceType = typeof(Resources.ModelResources))]
        public string NumberOfClassPerMonth { get; set; }
    }


    public enum MinutesCategory
    {
        ThirtyMinutes = 30,
        FourtyFiveMinutes = 45,
        OneHour = 60

    }
}
