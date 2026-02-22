using Academy.Models.Models;

namespace Academy.Model.Dto.City
{
    public class CityResponseDto : EntityBase
    {
        public int Id { get; set; }
        public string CityName { get; set; }
        public int CityTimeZoneId { get; set; }
        public string TimeZoneName { get; set; }
    }
}
