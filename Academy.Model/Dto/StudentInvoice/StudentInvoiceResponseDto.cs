namespace Academy.Model.Dto.StudentInvoice
{

    public class StudentInvoiceResponseDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int MonthId { get; set; }
        public string MonthAr { get; set; }
        public string MonthEng { get; set; }
        public int YearId { get; set; }

        public int? TotalSessions { get; set; }
        public decimal? TotalHours { get; set; }
        public decimal? TotalAmount { get; set; }

        public decimal? CreditHours { get; set; }
        public decimal? DebitHours { get; set; }
        public decimal? CreditAmount { get; set; }
        public decimal? DebitAmount { get; set; }

        public decimal? PrevCreditHours { get; set; }
        public decimal? PrevDebitHours { get; set; }
        public decimal? PrevCreditAmount { get; set; }
        public decimal? PrevDebitAmount { get; set; }

        public int? PrevMonthId { get; set; }
        public int? PrevYearId { get; set; }

        public decimal? NetAmount { get; set; }

        public int StatusId { get; set; }
        public string StatusCode { get; set; }
        public string InvoiceStatusAr { get; set; }
        public string InvoiceStatusEng { get; set; }

        public string Notes { get; set; }
        public decimal? CurrentBalance { get; set; }
        public string? BalanceType { get; set; }
        public StudentInvoiceDto ToStudentInvoiceDto()
        {
            return new StudentInvoiceDto
            {
                StudentId = this.StudentId,
                MonthId = this.MonthId,
                YearId = this.YearId,

                TotalSessions = this.TotalSessions,
                TotalHours = this.TotalHours,
                TotalAmount = this.TotalAmount,

                CreditHours = this.CreditHours,
                DebitHours = this.DebitHours,
                CreditAmount = this.CreditAmount,
                DebitAmount = this.DebitAmount,

                PrevCreditHours = this.PrevCreditHours,
                PrevDebitHours = this.PrevDebitHours,
                PrevCreditAmount = this.PrevCreditAmount,
                PrevDebitAmount = this.PrevDebitAmount,

                PrevMonthId = this.PrevMonthId,
                PrevYearId = this.PrevYearId,

                NetAmount = this.NetAmount,
                Notes = this.Notes,
                CurrentBalance = this.CurrentBalance,
                BalanceType = this.BalanceType,
            };
        }

    }

}
