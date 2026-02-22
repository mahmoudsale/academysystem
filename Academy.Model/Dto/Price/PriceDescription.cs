using Academy.Models.Models;

namespace Academy.Model.Dto.Price
{
    public class PriceDescription : EntityBase
    {

        public int Id { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionEng { get; set; }

    }
}
