using Academy.Model.Dto.SiteSetting;
using System.Text;

namespace Academy.Services
{
    public class WhatsAppTemplateService
    {
        public static string GetSessionReminderTemplate(Dictionary<string, string> parameters, SiteSettingDto siteSetting)
        {
            var baseDirectory = Directory.GetCurrentDirectory();
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "WhatsAppTemplates", "SessionReminderTemplate.txt");

            if (!File.Exists(templatePath))
            {
                // Fallback template if file doesn't exist
                return GenerateSessionReminderMessage(parameters, siteSetting);
            }

            var template = File.ReadAllText(templatePath, Encoding.UTF8);
            return ReplacePlaceholders(template, parameters);
        }

        public static string GetSessionReportTemplate(Dictionary<string, string> parameters, SiteSettingDto siteSetting)
        {
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Academy.MVC", "WhatsAppTemplates", "SessionReportTemplate.txt");

            if (!File.Exists(templatePath))
            {
                // Fallback template if file doesn't exist
                return GenerateSessionReportMessage(parameters, siteSetting);
            }

            var template = File.ReadAllText(templatePath, Encoding.UTF8);
            return ReplacePlaceholders(template, parameters);
        }

        public static string GetCalendarCreatedTemplate(Dictionary<string, string> parameters, SiteSettingDto siteSetting)
        {
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Academy.MVC", "WhatsAppTemplates", "CalendarCreatedTemplate.txt");

            if (!File.Exists(templatePath))
            {
                // Fallback template if file doesn't exist
                return GenerateCalendarCreatedMessage(parameters, siteSetting);
            }

            var template = File.ReadAllText(templatePath, Encoding.UTF8);
            return ReplacePlaceholders(template, parameters);
        }

        private static string ReplacePlaceholders(string template, Dictionary<string, string> parameters)
        {
            foreach (var param in parameters)
            {
                template = template.Replace($"{{{param.Key}}}", param.Value);
            }
            return template;
        }

        private static string GenerateSessionReminderMessage(Dictionary<string, string> parameters, SiteSettingDto siteSetting)
        {
            return $"مرحباً {parameters.GetValueOrDefault("StudentName", "")}،\n\n" +
                   $"هذا تذكير ودي بجلستك القادمة في {parameters.GetValueOrDefault("AcademyName", siteSetting.AcademyName)}.\n\n" +
                   $"تفاصيل الجلسة:\n" +
                   $"📚 الدورة: {parameters.GetValueOrDefault("CourseName", "")}\n" +
                   $"👨‍🏫 المعلم: {parameters.GetValueOrDefault("TeacherName", "")}\n" +
                   $"📅 التاريخ: {parameters.GetValueOrDefault("SessionDate", "")}\n" +
                   $"⏰ الوقت: {parameters.GetValueOrDefault("SessionTime", "")}\n" +
                   $"⏱️ المدة: {parameters.GetValueOrDefault("SessionDuration", "")} دقيقة\n\n" +
                   $"يرجى التأكد من أنك جاهز ومتصل قبل 5 دقائق من بدء الجلسة.\n\n" +
                   $"مع خالص التحية،\n" +
                   $"فريق {parameters.GetValueOrDefault("AcademyName", siteSetting.AcademyName)}";
        }

        private static string GenerateSessionReportMessage(Dictionary<string, string> parameters, SiteSettingDto siteSetting)
        {
            return $"مرحباً {parameters.GetValueOrDefault("StudentName", "")}،\n\n" +
                   $"تم إنهاء جلستك في {parameters.GetValueOrDefault("AcademyName", siteSetting.AcademyName)} بنجاح.\n\n" +
                   $"تفاصيل الجلسة:\n" +
                   $"📚 الدورة: {parameters.GetValueOrDefault("CourseName", "")}\n" +
                   $"👨‍🏫 المعلم: {parameters.GetValueOrDefault("TeacherName", "")}\n" +
                   $"📅 التاريخ: {parameters.GetValueOrDefault("SessionDate", "")}\n" +
                   $"⏰ الوقت: {parameters.GetValueOrDefault("SessionTime", "")}\n" +
                   $"✅ حالة الحضور: {parameters.GetValueOrDefault("AttendenceStatus", "")}\n" +
                   $"📝 ملاحظات: {parameters.GetValueOrDefault("HomeWork", "")}\n\n" +
                   $"شكراً لمشاركتك في الجلسة.\n\n" +
                   $"مع خالص التحية،\n" +
                   $"فريق {parameters.GetValueOrDefault("AcademyName", siteSetting.AcademyName)}";
        }

        private static string GenerateCalendarCreatedMessage(Dictionary<string, string> parameters, SiteSettingDto siteSetting)
        {
            return $"مرحباً {parameters.GetValueOrDefault("StudentName", "")}،\n\n" +
                   $"تم إنشاء جدول جديد لك في {parameters.GetValueOrDefault("AcademyName", siteSetting.AcademyName)}.\n\n" +
                   $"تفاصيل الجدول:\n" +
                   $"📚 الدورة: {parameters.GetValueOrDefault("CourseName", "")}\n" +
                   $"👨‍🏫 المعلم: {parameters.GetValueOrDefault("TeacherName", "")}\n" +
                   $"📅 تاريخ البدء: {parameters.GetValueOrDefault("StartDate", "")}\n" +
                   $"📅 تاريخ الانتهاء: {parameters.GetValueOrDefault("EndDate", "")}\n" +
                   $"⏰ أوقات الجلسات: {parameters.GetValueOrDefault("SessionTimes", "")}\n" +
                   $"📊 إجمالي الساعات: {parameters.GetValueOrDefault("TotalHours", "")}\n\n" +
                   $"يمكنك الآن مراجعة جدولك من خلال لوحة التحكم.\n\n" +
                   $"مع خالص التحية،\n" +
                   $"فريق {parameters.GetValueOrDefault("AcademyName", siteSetting.AcademyName)}";
        }
    }
}