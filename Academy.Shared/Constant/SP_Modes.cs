namespace Academy.Shared.Constant
{
    public static class SP_Modes
    {
        public static string Login = "LOGIN";
        public static string FindByUserName = "FindByUserName";
        public static string Insert = "INSERT";
        public static string InsertUnAvailableSlot = "InsertUnAvailableSlot";
        public static string Update = "UPDATE";
        public static string GetById = "GETBYID";
        public static string GetUnavailableSlots = "GetUnavailableSlots";
        public static string Delete = "DELETE";
        public static string ActivateCalender = "ActivateCalender";
        public static string PERMENANTDELETE = "PERMENANTDELETE";
        public static string GetAll = "GETALL";
        public static string GetInvoiceDetails = "GetInvoiceDetails";
        public static string GetAllTimeZone = "GetAllTIMEZONE";
        public static string FindById = "FINDBYID";
        public static string TeacherOverlap = "TEACHEROVERLAP";
        public static string StudentOverlap = "STUDENTOVERLAP";
        public static string GetAllCourses = "GetAllCourses";
        public static string GetAllLanguages = "GetAllLanguages";

        public static object? GetAllEvaluations = "GetAllEvaluations";

        public static object? GetSalaryStatusList = "GetSalaryStatusList";

        public static object? GetCityList = "GetCityList";

        public static object? GetCurrencyList = "GetCurrencyList";

        public static object? GetPostCategories = "GetPostCategories";

        public static object? GetFamilyList = "GetFamilyList";

        public static object? GetAllInvoiceStatus = "GetAllInvoiceStatus";
        public static object? GetAllYear = "GetAllYear";
        public static object? GetAllTeacher = "GetAllTeacher";
        public static object? GetAllStudent = "GetAllStudent";
        public static object? GetAllSessionStatus = "GetAllSessionStatus";
        public static object? GetAllSessionDuration = "GetAllSessionDuration";
        public static object? GetAllSessionAttendence = "GetAllSessionAttendence";
        public static object? GetAllMonths = "GetAllMonths";
        public static object? GetAllInvoiceType = "GetAllInvoiceType";
        public static object? GetMonthlyReportStatusList = "GetMonthlyReportStatusList";
        public static object? AllSalary = "AllSalary";
        public static object? GetDashboardSummary = "GetDashboardSummary";
        public static string SavePasswordResetToken = "SavePasswordResetToken";
        public static string GetValidPasswordResetToken = "GetValidPasswordResetToken";
        public static string UpdateasswordResetToken = "UpdateasswordResetToken";
        public static string ModifyStudentBalance = "ModifyStudentBalance";
        public static string GetConversations = "GETCONVERSATIONS";


    }



    public static class EmailMessageTitle
    {
        public static string NewUserCreated = "NewUserCreated";
        public static string SessionReminder = "SessionReminder";
        public static string SessionReport = "SessionReport";
        public static string CalenderCreated = "CalenderCreated";
        public static string CalenderUpdated = "CalenderUpdated";
        public static string StudentInvoiceDetails = "StudentInvoiceDetails";
        public static string TeacherSalary = "TeacherSalary";


    }


    public static class EmailMessageTemplate
    {
        public static string NewUserCreated = "NewUserCreated";
        public static string SessionReminderForStudent = "SessionReminderForStudent";
        public static string SessionReportForStudent = "SessionReportForStudent";
        public static string StudentCalender = "StudentCalender";
        public static string UpdateStudentCalender = "UpdateStudentCalender";
        public static string TeacherCalender = "TeacherCalender";
        public static string UpdateTeacherCalender = "UpdateTeacherCalender";
        public static string StudentInvoiceDetails = "StudentInvoiceDetails";
        public static string TeacherSalary = "TeacherSalary";


    }

    public static class ExportToPdfTemplates
    {
        public static string InvoiceDetailsPdf = "InvoiceDetailsPdf";
        public static string InvoiceDetailsPdfArabic = "InvoiceDetailsPdfArabic";


    }


    public static class SessionStatus
    {
        public static int NotStarted = 0;
        public static int Running = 1;
        public static int Finished = 2;

    }
    public static class SessionAttendenceStatus
    {
        public const int NotStarted = 0;
        public const int Attended = 1;
        public const int TeacherAbsent = 2;
        public const int StudentAbsent = 3;
        public const int Cancelled = 4;
        public const int TeacherApologized = 5;
        public const int StudentApologized = 6;
        public const int CancelledByAdmin = 7;
        public const int CancelledBySystem = 8;
        public const string AttendenceStatusForCloseSession = "2,3,4,5,6,7,8";
        public const string AttendenceStatusForUpdateHomeWork = "1,2,3,4,5,6,7,8";
        public const string AttendenceStatusForEndSession = "1";

    }


    public static class StudentInvoiceStatus
    {
        public static int NotSent = 0;
        public static int Sent = 1;
        public static int Paid = 2;

    }

    public static class Languages
    {
        public static string Arabic = "Arabic";
        public static string English = "English";


    }

    public static class SessionInvoiceType
    {
        public static int PAID = 0;
        public static int FREE = 1;
        public static int DEDUCTED = 2;



    }

    public static class SessionType
    {
        public static int InSchedule = 0;
        public static int OneTime = 1;



    }

    public static class DefaultUserData
    {
        public static string FullName = "Admin";
        public static string Email = "mahmoud.saleh7272@gmail.com";
        public static string Password = "12345";
        public static string PasswordText = "12345";
        public static string UserName = "Admin";



    }
    public static class PostStatus
    {
        public static int Draft = 1;
        public static int Published = 2;



    }
}
