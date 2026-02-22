using Academy.Model.Dto.NotificationsModel;
using Academy.Models.Models;

namespace Academy.Model.Dto.Calender
{
    public class CalenderResponseDto : EntityBase
    {
        public int Id { get; set; }
        public int StudentId { get; set; }

        public string StudentName { get; set; }
        public string StudentStatus { get; set; }
        public int TeacherId { get; set; }

        public string TeacherName { get; set; }
        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public DateTime Date { get; set; }



        public bool SaturDay { get; set; }

        public string SaturDayFromTime { get; set; }


        public string SaturDayToTime { get; set; }



        public bool SunDay { get; set; }

        public string SunDayFromTime { get; set; }


        public string SunDayToTime { get; set; }


        public bool MonDay { get; set; }

        public string MonDayFromTime { get; set; }

        public string MonDayToTime { get; set; }


        public bool Tuesday { get; set; }

        public string TuesDayFromTime { get; set; }

        public string TuesDayToTime { get; set; }

        public bool Wednesday { get; set; }

        public string WednesdayFromTime { get; set; }

        public string WednesdayToTime { get; set; }

        public bool Thursday { get; set; }

        public string ThursdayFromTime { get; set; }

        public string ThursdayToTime { get; set; }


        public bool Friday { get; set; }

        public string FridayFromTime { get; set; }

        public string FridayToTime { get; set; }

        public string CreationNote { get; set; }
        public string SessionLink { get; set; }
        public decimal CalenderTotalHours { get; set; }
        public decimal CalenderTotalAmount { get; set; }
        public string CalenderStatus { get; set; }

        public StudentCalender ToStudentCalender(string Language = "English", bool Isteacher = true)
        {
            return new StudentCalender
            {
                // Calendar Info
                StudentName = this.StudentName,
                StudentStatus = this.StudentStatus,
                TeacherName = this.TeacherName,
                CourseName = this.CourseName,
                Date = this.Date,
                CalenderTotalHours = this.CalenderTotalHours.ToString(),
                CalenderTotalAmount = this.CalenderTotalAmount.ToString(),
                CalenderStatus = this.CalenderStatus,
                CreationNote = this.CreationNote,

                // Weekly Schedule
                SaturDay = this.SaturDay,
                SaturDayFromTime = this.SaturDayFromTime,
                SaturDayToTime = this.SaturDayToTime,

                SunDay = this.SunDay,
                SunDayFromTime = this.SunDayFromTime,
                SunDayToTime = this.SunDayToTime,

                MonDay = this.MonDay,
                MonDayFromTime = this.MonDayFromTime,
                MonDayToTime = this.MonDayToTime,

                Tuesday = this.Tuesday,
                TuesDayFromTime = this.TuesDayFromTime,
                TuesDayToTime = this.TuesDayToTime,

                Wednesday = this.Wednesday,
                WednesdayFromTime = this.WednesdayFromTime,
                WednesdayToTime = this.WednesdayToTime,

                Thursday = this.Thursday,
                ThursdayFromTime = this.ThursdayFromTime,
                ThursdayToTime = this.ThursdayToTime,

                Friday = this.Friday,
                FridayFromTime = this.FridayFromTime,
                FridayToTime = this.FridayToTime,

                // Session Link
                SessionLink = this.SessionLink
            };
        }
        public StudentCalenderWhatsApp ToStudentCalenderWhatsApp(string Language = "English", bool Isteacher = true)
        {
            var obj = new StudentCalenderWhatsApp
            {
                // Calendar Info
                StudentName = this.StudentName,
                StudentStatus = this.StudentStatus,
                TeacherName = this.TeacherName,
                CourseName = this.CourseName,
                Date = this.Date,
                CalenderTotalHours = this.CalenderTotalHours.ToString(),
                CalenderTotalAmount = this.CalenderTotalAmount.ToString(),
                CalenderStatus = this.CalenderStatus,
                CreationNote = this.CreationNote,

                // Session Link
                SessionLink = this.SessionLink
            };

            var weeklySchedule = new List<string>();

            if (this.SaturDay) weeklySchedule.Add($"Saturday: {this.SaturDayFromTime} - {this.SaturDayToTime}");
            if (this.SunDay) weeklySchedule.Add($"Sunday: {this.SunDayFromTime} - {this.SunDayToTime}");
            if (this.MonDay) weeklySchedule.Add($"Monday: {this.MonDayFromTime} - {this.MonDayToTime}");
            if (this.Tuesday) weeklySchedule.Add($"Tuesday: {this.TuesDayFromTime} - {this.TuesDayToTime}");
            if (this.Wednesday) weeklySchedule.Add($"Wednesday: {this.WednesdayFromTime} - {this.WednesdayToTime}");
            if (this.Thursday) weeklySchedule.Add($"Thursday: {this.ThursdayFromTime} - {this.ThursdayToTime}");
            if (this.Friday) weeklySchedule.Add($"Friday: {this.FridayFromTime} - {this.FridayToTime}");

            string weeklyScheduleText = string.Join("\n", weeklySchedule);
            obj.WeeklySchedule = weeklyScheduleText;
            return obj;
        }

    }
}
