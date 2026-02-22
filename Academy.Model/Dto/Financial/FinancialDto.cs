using Academy.Models.Models;
using Academy.Model.Resources;
using System.ComponentModel.DataAnnotations;

namespace Academy.Model.Dto.Financial
{
    public class FinancialDto : EntityBase
    {
        public int Id { get; set; }

        [Required(ErrorMessageResourceName = "SubledgerTypeIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "SubledgerType", ResourceType = typeof(ModelResources))]

        public int SubledgerType { get; set; }
        [Required(ErrorMessageResourceName = "SubledgerIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Subledger", ResourceType = typeof(ModelResources))]
        public int SubledgerId { get; set; }
        [Required(ErrorMessageResourceName = "MonthIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Month", ResourceType = typeof(ModelResources))]
        public int MonthId { get; set; }
        [Required(ErrorMessageResourceName = "YearIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Year", ResourceType = typeof(ModelResources))]
        public int YearId { get; set; }
        [Required(ErrorMessageResourceName = "AmountIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Amount", ResourceType = typeof(ModelResources))]
        public decimal Amount { get; set; }
        [Required(ErrorMessageResourceName = "DateIsRequired", ErrorMessageResourceType = typeof(ModelResources))]
        [Display(Name = "Date", ResourceType = typeof(ModelResources))]
        public DateTime Date { get; set; }

        public decimal AdditionalAmount { get; set; }
        public decimal DisountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string Note { get; set; }

    }

    public enum PaymentType
    {
        Invoice = 0,
        Additional = 1
    }
}
