using Academy.Model.Dto.NotificationsModel;
using Academy.Models.Models;
using Academy.Shared.Constant;

namespace Academy.Model.Dto.Session
{


    public class SessionResponseDto : EntityBase
    {
        public SessionResponseDto()
        {
            Attachments = new List<SessionAttachment>();
        }
        public int Id { get; set; }
        public int CalenderId { get; set; }
        public int StudentId { get; set; }
        public int TeacherId { get; set; }
        public int CourseId { get; set; }

        public string? StudentName { get; set; }
        public string? TeacherName { get; set; }
        public string? CourseName { get; set; }
        public string? CourseNameEng { get; set; }
        public DateTime Date { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime? DateStudent { get; set; }
        public DateTime? ToDateStudent { get; set; }
        public DateTime AdminDate { get; set; }
        public int Status { get; set; }
        public string? StatusAr { get; set; }
        public string? StatusEng { get; set; }
        public string? StatusCode { get; set; }
        public string? SessionLink { get; set; }
        public string? CreationNote { get; set; }
        public string? HomeWork { get; set; }
        public string? StartNote { get; set; }

        public double? TeacherHourAmount { get; set; }
        public double? StudentHourAmount { get; set; }
        public double? SessionAmountForStudent { get; set; }
        public double? SessionAmountForTeacher { get; set; }

        public bool IsPaidForTeacher { get; set; }
        public bool IsPaidFormStudent { get; set; }

        public int SessionDurationInMinutes { get; set; }
        public int SessionDurationForStudent { get; set; }
        public int InvoiceTypeForStudentInMonthlyInvoice { get; set; }
        public int SessionDurationForStudentInMonthlyInvoice { get; set; }
        public int SessionDurationForTeacher { get; set; }

        public int CurrentSessionEvaluation { get; set; }
        public string? CurrentSessionEvaluationAr { get; set; }
        public string? CurrentSessionEvaluationEng { get; set; }

        public int OldHomeWorkEvaluation { get; set; }
        public string? OldHomeWorkEvaluationAr { get; set; }
        public string? OldHomeWorkEvaluationEng { get; set; }

        public int SessionAttendenceStatus { get; set; }
        public string? AttendenceStatusAr { get; set; }
        public string? AttendenceStatusEng { get; set; }

        public int InvoiceStatusForStudent { get; set; }
        public int InvoiceStatusForTeacher { get; set; }

        public string? InvoiceTypeForStudentAr { get; set; }
        public string? InvoiceTypeForStudentEng { get; set; }

        public string? InvoiceTypeForTeacherAr { get; set; }
        public string? InvoiceTypeForTeacherEng { get; set; }

        public int SessionType { get; set; }
        public bool IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public int AttachmentCount { get; set; }

        public string TeacherTimeZone { get; set; }
        public string StudentTimeZone { get; set; }

        public List<SessionAttachment> Attachments { get; set; }
        public DayOfWeek SessionDay { get; set; }
        public SessionDto ToSessionDto()
        {
            return new SessionDto
            {
                Id = this.Id,
                CalenderId = this.CalenderId,
                StudentId = this.StudentId,
                TeacherId = this.TeacherId,
                CourseId = this.CourseId,
                Date = this.Date,
                ToDate = this.ToDate,
                DateStudent = this.DateStudent,
                ToDateStudent = this.ToDateStudent,
                Status = this.Status,
                SessionLink = this.SessionLink,
                CreationNote = this.CreationNote,
                HomeWork = this.HomeWork,
                StartNote = this.StartNote,
                TeacherHourAmount = this.TeacherHourAmount,
                StudentHourAmount = this.StudentHourAmount,
                IsPaidForTeacher = this.IsPaidForTeacher,
                IsPaidFromStudent = this.IsPaidFormStudent, // Note: different property name
                SessionDurationForStudent = this.SessionDurationForStudent,
                SessionDurationForTeacher = this.SessionDurationForTeacher,
                CurrentSessionEvaluation = this.CurrentSessionEvaluation,
                OldHomeWorkEvaluation = this.OldHomeWorkEvaluation,
                SessionAttendenceStatus = this.SessionAttendenceStatus,
                InvoiceStatusForStudent = this.InvoiceStatusForStudent,
                InvoiceStatusForTeacher = this.InvoiceStatusForTeacher,
                SessionType = this.SessionType,
                IsActive = this.IsActive,
                CreatedDate = this.CreatedDate,

                StartDate = null, // Not available in SessionResponseDto
                EndDate = null,   // Not available in SessionResponseDto
                IsStudentNotified = false, // Default value
                StudentNotifiedAtDate = null, // Default value
                IsTeacherNotified = false, // Default value
                TeacherNotifiedAtDate = null, // Default value
                ScheduleType = 0, // Default value
                InvoiceTypeForStudent = 0, // Default value
                InvoiceTypeForTeacher = 0, // Default value
                IsNotClosedSessionNotified = false // Default value
            };
        }

        public SessionReminder ToSessionReminder(string language, bool isStudent = true)
        {
            return new SessionReminder
            {
                CourseName = language == Languages.Arabic ? this.CourseName : this.CourseNameEng,
                SessionDate = isStudent ? this.DateStudent.Value.ToString("yyyy-MM-dd") : this.Date.ToString("yyyy-MM-dd"),
                SessionTime = isStudent ? this.DateStudent.Value.ToString("HH:mm") : this.Date.ToString("HH:mm"),
                SessionDuration = this.SessionDurationInMinutes.ToString(),
                TeacherName = this.TeacherName,
                StudentName = this.StudentName,
                SessionLink = this.SessionLink
            };
        }
        public SessionReminderWhatsApp ToSessionReminderWhatsApp(string language, bool isStudent = true)
        {
            return new SessionReminderWhatsApp
            {
                CourseName = language == Languages.Arabic ? this.CourseName : this.CourseNameEng,
                SessionDate = isStudent ? this.DateStudent.Value.ToString("yyyy-MM-dd") : this.Date.ToString("yyyy-MM-dd"),
                SessionTime = isStudent ? this.DateStudent.Value.ToString("HH:mm") : this.Date.ToString("HH:mm"),
                SessionDuration = this.SessionDurationInMinutes.ToString(),
                TeacherName = this.TeacherName,
                StudentName = this.StudentName,
                SessionLink = this.SessionLink
            };
        }


        public SessionReport ToSessionReport(string language)
        {
            return new SessionReport
            {
                CourseName = language == Languages.Arabic ? this.CourseName : this.CourseNameEng,
                SessionDate = this.DateStudent.Value.ToString("yyyy-MM-dd"),
                SessionTime = this.DateStudent.Value.ToString("HH:mm"),
                SessionDuration = this.SessionDurationForStudent.ToString(),
                TeacherName = this.TeacherName,
                StudentName = this.StudentName,
                HomeWork = this.HomeWork,
                AttendenceStatus = language == Languages.Arabic ? this.AttendenceStatusAr : this.AttendenceStatusEng,
                Attachments = this.Attachments,
                SessionLink = this.SessionLink
            };
        }

        public SessionReportWhatsApp ToSessionReportWhatsApp(string language)
        {
            return new SessionReportWhatsApp
            {
                CourseName = language == Languages.Arabic ? this.CourseName : this.CourseNameEng,
                SessionDate = this.DateStudent.Value.ToString("yyyy-MM-dd"),
                SessionTime = this.DateStudent.Value.ToString("HH:mm"),
                SessionDuration = this.SessionDurationForStudent.ToString(),
                TeacherName = this.TeacherName,
                StudentName = this.StudentName,
                HomeWork = this.HomeWork,
                AttendenceStatus = language == Languages.Arabic ? this.AttendenceStatusAr : this.AttendenceStatusEng,
                Attachments = this.Attachments.Any() ? string.Join("\n", this.Attachments.Select(a => "• " + a.FileUrl)) : "-"
            };
        }
    }


}
