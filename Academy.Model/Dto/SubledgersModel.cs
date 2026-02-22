using Academy.Model.Dto.Financial;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academy.Models.Models
{
    public class SubledgersModel
    {
        public int SubledgerId { get; set; }
        public int SubledgerType { get; set; }
        public string SubledgerName { get; set; }
        public virtual ICollection<FinancialDto> Financials { get; set; }
    }
}
