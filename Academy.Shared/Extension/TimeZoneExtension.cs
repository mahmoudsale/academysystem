namespace Academy.Shared.Extension
{


    public static class TimeZoneExtension
    {

        // Helper function to calculate time difference between two timezones
        public static TimeSpan GetTimeDifference(string fromOffsetStr, string toOffsetStr)
        {
            TimeSpan fromOffset = ParseTimeZoneOffset(fromOffsetStr);
            TimeSpan toOffset = ParseTimeZoneOffset(toOffsetStr);

            return toOffset - fromOffset;
        }

        // Helper function to get current time in a specific timezone
        public static DateTime GetCurrentTimeInTimeZone(string timeZoneOffsetStr)
        {
            TimeSpan offset = ParseTimeZoneOffset(timeZoneOffsetStr);
            DateTime utcNow = DateTime.UtcNow;
            return utcNow + offset;
        }


        public static TimeSpan ParseTimeZoneOffset(string offsetStr)
        {
            if (string.IsNullOrEmpty(offsetStr))
                return TimeSpan.Zero;

            // Remove "UTC" prefix if exists and trim
            var cleanOffset = offsetStr.Replace("UTC", "").Trim();

            // Handle formats like "-10:00", "+05:30", "10:00"
            if (TimeSpan.TryParse(cleanOffset, out TimeSpan offset))
            {
                return offset;
            }

            // If parsing fails, try to handle formats without colon
            if (cleanOffset.StartsWith("+") || cleanOffset.StartsWith("-"))
            {
                if (int.TryParse(cleanOffset.Substring(1), out int hours))
                {
                    return TimeSpan.FromHours(cleanOffset.StartsWith("-") ? -hours : hours);
                }
            }
            else if (int.TryParse(cleanOffset, out int hoursOnly))
            {
                // Handle formats like "10", "-5"
                return TimeSpan.FromHours(hoursOnly);
            }

            return TimeSpan.Zero; // Default to UTC if parsing fails
        }
    }
}
