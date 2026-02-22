namespace Academy.Services.Helper
{
    public static class SessionDateCalculator
    {
        // Main function to calculate teacher and student dates with string offsets
        public static SessionDates CalculateSessionDates(DateTime sessionDate, TimeSpan fromTime, TimeSpan toTime, string teacherOffsetStr, string studentOffsetStr)
        {
            // Convert string offsets to TimeSpan
            TimeSpan teacherOffset = ParseTimeZoneOffset(teacherOffsetStr);
            TimeSpan studentOffset = ParseTimeZoneOffset(studentOffsetStr);

            // Student local datetime
            DateTime studentDate = sessionDate.Date + fromTime;
            DateTime studentToDate = sessionDate.Date + toTime;

            // Convert student local time to UTC using offset
            DateTime studentDateUtc = studentDate - studentOffset;
            DateTime studentToDateUtc = studentToDate - studentOffset;

            // Convert UTC to teacher local time using offset
            DateTime teacherDate = studentDateUtc + teacherOffset;
            DateTime teacherToDate = studentToDateUtc + teacherOffset;

            return new SessionDates
            {
                TeacherDate = teacherDate,
                TeacherToDate = teacherToDate,
                StudentDate = studentDate,
                StudentToDate = studentToDate
            };
        }
        public static SessionDates CalculateSessionDates(DateTime sessionDate, DateTime sessionToDate, string teacherOffsetStr, string studentOffsetStr)
        {
            TimeSpan fromTime = GetTimeSpanFromDateTime(sessionDate);
            TimeSpan toTime = GetTimeSpanFromDateTime(sessionToDate);

            // Convert string offsets to TimeSpan
            TimeSpan teacherOffset = ParseTimeZoneOffset(teacherOffsetStr);
            TimeSpan studentOffset = ParseTimeZoneOffset(studentOffsetStr);

            // Student local datetime
            DateTime studentDate = sessionDate.Date + fromTime;
            DateTime studentToDate = sessionDate.Date + toTime;

            // Convert student local time to UTC using offset
            DateTime studentDateUtc = studentDate - studentOffset;
            DateTime studentToDateUtc = studentToDate - studentOffset;

            // Convert UTC to teacher local time using offset
            DateTime teacherDate = studentDateUtc + teacherOffset;
            DateTime teacherToDate = studentToDateUtc + teacherOffset;

            return new SessionDates
            {
                TeacherDate = teacherDate,
                TeacherToDate = teacherToDate,
                StudentDate = studentDate,
                StudentToDate = studentToDate
            };
        }
        public static SessionNewDates ConvertSessionToNewTimeZone(DateTime sessionFrom, DateTime sessionTo, string oldOffsetstr, string newOffsetstr)
        {
            TimeSpan oldOffset = ParseTimeZoneOffset(oldOffsetstr);
            TimeSpan newOffset = ParseTimeZoneOffset(newOffsetstr);
            // 1️⃣ Convert original session to "UTC" using old timezone offset
            DateTime utcFrom = sessionFrom - oldOffset;
            DateTime utcTo = sessionTo - oldOffset;

            // 2️⃣ Apply new timezone offset
            DateTime newFrom = utcFrom + newOffset;
            DateTime newTo = utcTo + newOffset;

            // 3️⃣ Return converted dates
            return new SessionNewDates
            {
                FormDate = newFrom,
                ToDate = newTo,
            };
        }



        // Helper method to parse timezone offset strings like "-10:00", "+05:30"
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

        // Helper function to convert a DateTime from one timezone to another
        public static DateTime ConvertDateTimeBetweenTimezones(DateTime dateTime, string fromOffsetStr, string toOffsetStr)
        {
            TimeSpan fromOffset = ParseTimeZoneOffset(fromOffsetStr);
            TimeSpan toOffset = ParseTimeZoneOffset(toOffsetStr);

            // Convert to UTC first, then to target timezone
            DateTime utcDateTime = dateTime - fromOffset;
            DateTime targetDateTime = utcDateTime + toOffset;

            return targetDateTime;
        }

        public static DateTime ConvertTimeBetweenOffsetsWithDayName(string studentDayName, string timeStr, string fromOffsetStr, string toOffsetStr)
        {
            if (string.IsNullOrWhiteSpace(timeStr))
                throw new ArgumentException("Time cannot be null or empty", nameof(timeStr));

            if (!TimeSpan.TryParse(timeStr, out var time))
                throw new ArgumentException("Invalid time format", nameof(timeStr));

            // Map day name to a date in this week (arbitrary reference, e.g., Sunday = 2025-01-05)
            var today = DateTime.Today;
            DayOfWeek studentDay = studentDayName.ToLower() switch
            {
                "sunday" => DayOfWeek.Sunday,
                "monday" => DayOfWeek.Monday,
                "tuesday" => DayOfWeek.Tuesday,
                "wednesday" => DayOfWeek.Wednesday,
                "thursday" => DayOfWeek.Thursday,
                "friday" => DayOfWeek.Friday,
                "saturday" => DayOfWeek.Saturday,
                _ => throw new ArgumentException("Invalid day name", nameof(studentDayName))
            };

            // Get the date of that day in the current week
            int diff = (7 + (studentDay - today.DayOfWeek)) % 7;
            DateTime studentDate = today.AddDays(diff).Date + time;

            // Parse timezone offsets
            TimeSpan fromOffset = ParseTimeZoneOffset(fromOffsetStr);
            TimeSpan toOffset = ParseTimeZoneOffset(toOffsetStr);

            // Convert to UTC
            DateTime utcDateTime = studentDate - fromOffset;

            // Convert to teacher timezone
            DateTime teacherDateTime = utcDateTime + toOffset;

            return teacherDateTime;
        }


        // Helper function to calculate time difference between two timezones
        public static TimeSpan GetTimeDifference(string fromOffsetStr, string toOffsetStr)
        {
            TimeSpan fromOffset = ParseTimeZoneOffset(fromOffsetStr);
            TimeSpan toOffset = ParseTimeZoneOffset(toOffsetStr);

            return toOffset - fromOffset;
        }

        // Helper function to validate timezone offset string
        public static bool IsValidTimeZoneOffset(string offsetStr)
        {
            if (string.IsNullOrEmpty(offsetStr))
                return false;

            var cleanOffset = offsetStr.Replace("UTC", "").Trim();

            if (TimeSpan.TryParse(cleanOffset, out TimeSpan offset))
            {
                // Valid timezone offsets are between -14:00 and +14:00
                return offset >= TimeSpan.FromHours(-14) && offset <= TimeSpan.FromHours(14);
            }

            return false;
        }

        // Helper function to get current time in a specific timezone
        public static DateTime GetCurrentTimeInTimeZone(string timeZoneOffsetStr)
        {
            TimeSpan offset = ParseTimeZoneOffset(timeZoneOffsetStr);
            DateTime utcNow = DateTime.UtcNow;
            return utcNow + offset;
        }

        // Helper function to calculate session duration
        public static TimeSpan CalculateSessionDuration(DateTime startTime, DateTime endTime)
        {
            return endTime - startTime;
        }

        // Helper function to check if a session time is in the future
        public static bool IsSessionInFuture(DateTime sessionTime, string timeZoneOffsetStr)
        {
            DateTime currentTimeInZone = GetCurrentTimeInTimeZone(timeZoneOffsetStr);
            return sessionTime > currentTimeInZone;
        }


        // Method 1: Get TimeSpan from DateTime using TimeOfDay property
        public static TimeSpan GetTimeSpanFromDateTime(DateTime dateTime)
        {
            return dateTime.TimeOfDay;
        }

        // Method 2: Get TimeSpan from time string (like "00:15:00")
        public static TimeSpan GetTimeSpanFromString(string timeString)
        {
            if (TimeSpan.TryParse(timeString, out TimeSpan timeSpan))
            {
                return timeSpan;
            }
            return TimeSpan.Zero;
        }

        // Method 3: Extract time part and create new DateTime with just time
        public static DateTime GetTimePart(DateTime dateTime)
        {
            return dateTime.Date + dateTime.TimeOfDay;
        }

        // Method 4: Get time as string in HH:mm format
        public static string GetTimeString(DateTime dateTime)
        {
            return dateTime.ToString("HH:mm");
        }

        // Method 5: Get time as string in HH:mm:ss format
        public static string GetTimeStringWithSeconds(DateTime dateTime)
        {
            return dateTime.ToString("HH:mm:ss");
        }

        // Combines the date part of 'original' with the new time string
        public static DateTime ReplaceTime(this DateTime original, string newTimeStr)
        {
            if (!TimeSpan.TryParse(newTimeStr, out var newTime))
                throw new ArgumentException("Invalid time format", nameof(newTimeStr));

            return original.Date.Add(newTime); // keep date, replace time
        }

        public static DateTime CombineDateAndTime(this DateTime datePart, DateTime timePart)
        {
            return datePart.Date.Add(timePart.TimeOfDay);
        }

    }
}
