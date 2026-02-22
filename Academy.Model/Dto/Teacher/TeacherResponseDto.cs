namespace Academy.Model.Dto.Teacher
{
    public class TeacherResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }
        public double TeacherHourAmount { get; set; } = 0;

        public string ZoomLink { get; set; }
        public int Code { get; set; }
        public string AnotherEmail { get; set; }
        public string AnotherPhone { get; set; }
        public string WalletNumber { get; set; }
        public string AnotherWalletNumber { get; set; }

        public string RelativePhoneNumber { get; set; }
        public string AnotherRelativePhoneNumber { get; set; }
        public bool ReciveWhatsAppMessages { get; set; }
        public bool IsActive { get; set; } = true;
        public int RelatedAcademy { get; set; }

        public int CityId { get; set; }
        public string CityName { get; set; }
        public string Timezone { get; set; }
        public string TimeDifferenceUTC { get; set; }
        public string TimeDifferenceLocaltime { get; set; }

        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string ZoomEmail { get; set; }
        public string ZoomPassword { get; set; }
        public int StudentCount { get; set; }

        public string Language { get; set; }
    }
}
