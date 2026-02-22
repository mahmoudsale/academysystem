namespace Academy.Model.Dto.Family
{
    public class FamilyResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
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
        public string Language { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public bool IsFamilyActive => IsActive & !IsDeleted;
        public string Timezone { get; set; }
        public string TimeDifferenceUTC { get; set; }
        public string TimeDifferenceLocaltime { get; set; }
    }
}