using Academy.Shared.ConnectionFactory;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace Academy.Repository
{
    public class TimeZoneConverter : ITimeZoneConverter
    {
        private readonly IConfiguration _configuration;
        private readonly IGenericConnectionFactory _connectionFactory;
        private double? _cachedOffsetHours;

        public TimeZoneConverter(IConfiguration configuration, IGenericConnectionFactory connectionFactory)
        {
            _configuration = configuration;
            _connectionFactory = connectionFactory;
        }

        public DateTime ConvertToCityTime(DateTime utcDate)
        {
            // If value is already local (Kind == Local), return as is
            if (utcDate.Kind == DateTimeKind.Local)
                return utcDate;

            var offset = GetCityOffsetHours();
            return utcDate.AddHours(offset);
        }

        private double GetCityOffsetHours()
        {
            // Use cached value if already loaded
            if (_cachedOffsetHours.HasValue)
                return _cachedOffsetHours.Value;

            var cityIdStr = _configuration["AppSettings:CityId"];
            if (!int.TryParse(cityIdStr, out var cityId))
                cityId = 1; // fallback to default city

            using (var connection = _connectionFactory.GetConnection())
            {
                var sql = @"
                SELECT tz.TimeZoneValue 
                FROM Cities c
                JOIN TimeZones tz ON tz.Id = c.TimeZoneId
                WHERE c.Id = @CityId";

                var timeZoneValue = connection.QueryFirstOrDefault<string>(sql, new { CityId = cityId });
                if (string.IsNullOrEmpty(timeZoneValue))
                {
                    _cachedOffsetHours = 0;
                    return 0;
                }

                // Example format: "+3:00" or "-5:30"
                if (TimeSpan.TryParseExact(timeZoneValue, "h\\:mm", CultureInfo.InvariantCulture, out var offsetSpan))
                {
                    _cachedOffsetHours = offsetSpan.TotalHours;
                    return _cachedOffsetHours.Value;
                }

                if (double.TryParse(timeZoneValue.Replace(":", "."), out var parsed))
                {
                    _cachedOffsetHours = parsed;
                    return _cachedOffsetHours.Value;
                }

                _cachedOffsetHours = 0;
                return 0;
            }
        }
    }
}
