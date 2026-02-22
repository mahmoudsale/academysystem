using Academy.Models.Models;

namespace Academy.Model.Dto.City
{
    public class CityTimeZone : EntityBase
    {
        public int Id { get; set; }
        public string TimeZoneName { get; set; }
        public string TimeZoneValue { get; set; }

    }
}
