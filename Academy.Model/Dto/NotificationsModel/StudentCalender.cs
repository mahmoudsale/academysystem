namespace Academy.Model.Dto.NotificationsModel
{
    public class StudentCalender : BaseNotification
    {


        // ===== Calendar Info =====
        public string StudentName { get; set; }
        public string StudentStatus { get; set; }
        public string TeacherName { get; set; }
        public string CourseName { get; set; }
        public DateTime Date { get; set; }
        public string CalenderTotalHours { get; set; }
        public string CalenderTotalAmount { get; set; }
        public string CalenderStatus { get; set; }
        public string CreationNote { get; set; }

        // ===== Weekly Schedule =====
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

        // ===== Session Link =====
        public string SessionLink { get; set; }
    }

    public class StudentCalenderWhatsApp : BaseNotification
    {


        // ===== Calendar Info =====
        public string StudentName { get; set; }
        public string StudentStatus { get; set; }
        public string TeacherName { get; set; }
        public string CourseName { get; set; }
        public DateTime Date { get; set; }
        public string CalenderTotalHours { get; set; }
        public string CalenderTotalAmount { get; set; }
        public string CalenderStatus { get; set; }
        public string CreationNote { get; set; }

        // ===== Weekly Schedule ===== 
        public string WeeklySchedule { get; set; }

        // ===== Session Link =====
        public string SessionLink { get; set; }
    }

}
