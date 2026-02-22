namespace Academy.Services
{
    /// <summary>
    /// Example class showing how to use WhatsApp integration
    /// </summary>
    public class WhatsAppIntegrationExample
    {
        //private readonly IMessageService _messageService;

        //public WhatsAppIntegrationExample(IMessageService messageService)
        //{
        //    _messageService = messageService;
        //}

        ///// <summary>
        ///// Example: Send session reminder via WhatsApp
        ///// </summary>
        //public async Task<bool> SendSessionReminderAsync(string studentPhone, string studentName, string courseName,
        //    string teacherName, string sessionDate, string sessionTime, string sessionDuration, SiteSettingDto siteSettings)
        //{
        //    var parameters = new Dictionary<string, string>
        //    {
        //        { "StudentName", studentName },
        //        { "AcademyName", siteSettings.AcademyName },
        //        { "CourseName", courseName },
        //        { "TeacherName", teacherName },
        //        { "SessionDate", sessionDate },
        //        { "SessionTime", sessionTime },
        //        { "SessionDuration", sessionDuration }
        //    };

        //    var message = WhatsAppTemplateService.GetSessionReminderTemplate(parameters, siteSettings);
        //    return await _messageService.SendWhatsAppMessageAsync(studentPhone, message, "SessionReminder", siteSettings);
        //}

        ///// <summary>
        ///// Example: Send session report via WhatsApp
        ///// </summary>
        //public async Task<bool> SendSessionReportAsync(string studentPhone, string studentName, string courseName,
        //    string teacherName, string sessionDate, string sessionTime, string attendanceStatus, string notes, SiteSettingDto siteSettings)
        //{
        //    var parameters = new Dictionary<string, string>
        //    {
        //        { "StudentName", studentName },
        //        { "AcademyName", siteSettings.AcademyName },
        //        { "CourseName", courseName },
        //        { "TeacherName", teacherName },
        //        { "SessionDate", sessionDate },
        //        { "SessionTime", sessionTime },
        //        { "AttendenceStatus", attendanceStatus },
        //        { "HomeWork", notes }
        //    };

        //    var message = WhatsAppTemplateService.GetSessionReportTemplate(parameters, siteSettings);
        //    return await _messageService.SendWhatsAppMessageAsync(studentPhone, message, "SessionReport", siteSettings);
        //}

        ///// <summary>
        ///// Example: Send calendar created notification via WhatsApp
        ///// </summary>
        //public async Task<bool> SendCalendarCreatedAsync(string studentPhone, string studentName, string courseName,
        //    string teacherName, string startDate, string endDate, string sessionTimes, string totalHours, SiteSettingDto siteSettings)
        //{
        //    var parameters = new Dictionary<string, string>
        //    {
        //        { "StudentName", studentName },
        //        { "AcademyName", siteSettings.AcademyName },
        //        { "CourseName", courseName },
        //        { "TeacherName", teacherName },
        //        { "StartDate", startDate },
        //        { "EndDate", endDate },
        //        { "SessionTimes", sessionTimes },
        //        { "TotalHours", totalHours }
        //    };

        //    var message = WhatsAppTemplateService.GetCalendarCreatedTemplate(parameters, siteSettings);
        //    return await _messageService.SendWhatsAppMessageAsync(studentPhone, message, "CalendarCreated", siteSettings);
        //}

        ///// <summary>
        ///// Example: Send custom WhatsApp message
        ///// </summary>
        //public async Task<bool> SendCustomMessageAsync(string phoneNumber, string message, string templateName, SiteSettingDto siteSettings)
        //{
        //    return await _messageService.SendWhatsAppMessageAsync(phoneNumber, message, templateName, siteSettings);
        //}
    }
}

/*
USAGE EXAMPLES:

// In your controller or service:

private readonly WhatsAppIntegrationExample _whatsAppService;

public YourController(WhatsAppIntegrationExample whatsAppService)
{
    _whatsAppService = whatsAppService;
}

// Send session reminder
await _whatsAppService.SendSessionReminderAsync(
    studentPhone: "+966501234567",
    studentName: "أحمد محمد",
    courseName: "القرآن الكريم",
    teacherName: "الشيخ علي",
    sessionDate: "2024-01-15",
    sessionTime: "10:00 AM",
    sessionDuration: "60",
    siteSettings: siteSettings
);

// Send session report
await _whatsAppService.SendSessionReportAsync(
    studentPhone: "+966501234567",
    studentName: "أحمد محمد",
    courseName: "القرآن الكريم",
    teacherName: "الشيخ علي",
    sessionDate: "2024-01-15",
    sessionTime: "10:00 AM",
    attendanceStatus: "حاضر",
    notes: "تم مراجعة سورة البقرة",
    siteSettings: siteSettings
);

// Send calendar created notification
await _whatsAppService.SendCalendarCreatedAsync(
    studentPhone: "+966501234567",
    studentName: "أحمد محمد",
    courseName: "القرآن الكريم",
    teacherName: "الشيخ علي",
    startDate: "2024-01-15",
    endDate: "2024-03-15",
    sessionTimes: "السبت والأحد 10:00 AM",
    totalHours: "40",
    siteSettings: siteSettings
);

*/