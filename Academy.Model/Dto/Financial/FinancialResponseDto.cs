using Academy.Models.Models;

namespace Academy.Model.Dto.Financial
{
    public class FinancialResponseDto : EntityBase
    {
        public int Id { get; set; }
        public int SubledgerType { get; set; }
        public string SubledgerTypeTitle { get; set; }
        public int SubledgerId { get; set; }
        public string SubledgerName { get; set; }
        public int MonthId { get; set; }
        public string Month { get; set; }
        public int YearId { get; set; }
        public string Year { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public decimal AdditionalAmount { get; set; }
        public decimal DisountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string Note { get; set; }

    }
}
