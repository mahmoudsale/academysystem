namespace Academy.Model.Dto.Student
{
    public class StudentResponseDto
    {
        public int Id { get; set; }
        public int Code { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
        public double StudentHourAmount { get; set; } = 0;

        public int? CityId { get; set; }

        public string CityName { get; set; }

        public int? CurrencyId { get; set; }

        public string CurrencyName { get; set; }

        public string Url { get; set; }

        public string SecondEmail { get; set; }
        public string ThirdEmail { get; set; }
        public string SecondPhone { get; set; }
        public string WalletNumber { get; set; }
        public string SecondWalletNumber { get; set; }
        public string paypalEmail { get; set; }
        public string paypalEmailName { get; set; }
        public string SecondpaypalEmail { get; set; }
        public string SecondpaypalEmailName { get; set; }
        public bool ReciveWhatsAppMessages { get; set; }

        public int RelatedAcademy { get; set; }

        public string Note { get; set; }
        public string Timezone { get; set; }
        public string TimeDifferenceUTC { get; set; }
        public string TimeDifferenceLocaltime { get; set; }
        public string Language { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public bool IsStudentActive => IsActive & !IsDeleted;
        public decimal CurrentBalance { get; set; }

    }
}
