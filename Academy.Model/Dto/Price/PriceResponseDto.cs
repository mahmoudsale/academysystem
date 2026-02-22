using Academy.Models.Models;

namespace Academy.Model.Dto.Price
{
    public class PriceResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string TitleAr { get; set; }
        public string TitleEng { get; set; }
        public string PriceNote { get; set; }
        public string MinutesCategory { get; set; }
        public string NumberOfClassPerMonth { get; set; }
    }
}
