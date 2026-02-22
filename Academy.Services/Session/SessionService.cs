using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Dashboard;
using Academy.Model.Dto.Session;
using Academy.Models.Models;
using Academy.Repository.Interface;
using Academy.Services.Helper;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Session
{
    public class SessionService : ISessionService
    {
        private readonly IRepositoryWrapper repository;

        public SessionService(IRepositoryWrapper repository)
        {
            this.repository = repository;
        }
        public Task<ServiceResponse<int>> Delete(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResponse<DashboardSummary>> DashboardSummary(int yearId, int monthId, int UserType, int UserContextId)
        {
            try
            {
                var result = await repository.SessionRepository.DashboardSummary(yearId, monthId, UserType, UserContextId);
                return new ServiceResponse<DashboardSummary>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<DashboardSummary>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<SessionResponseDto>>> GetAll(SessionSearchDto? dto)
        {
            try
            {
                var result = await repository.SessionRepository.GetAll(dto);
                return new ServiceResponse<List<SessionResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<SessionResponseDto>>(ex.GetExceptionsDetails());
            }
        }


        public async Task<ServiceResponse<SessionDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.SessionRepository.GetById(Id);
                return new ServiceResponse<SessionDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SessionResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.SessionRepository.FindById(Id);
                return new ServiceResponse<SessionResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SessionDto>> Insert(SessionDto dto)
        {
            try
            {
                var result = await repository.SessionRepository.Insert(dto);
                return new ServiceResponse<SessionDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionDto>(ex.GetExceptionsDetails());
            }
        }


        public async Task<ServiceResponse<SessionDto>> Update(SessionDto dto)
        {
            try
            {
                var result = await repository.SessionRepository.Update(dto);
                return new ServiceResponse<SessionDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SessionDto>> EndSession(SessionEndDto dto)
        {
            try
            {
                var session = await repository.SessionRepository.GetById(dto.Id);

                session.Status = SessionStatus.Finished;
                session.SessionAttendenceStatus = dto.SessionAttendenceStatus;
                session.CurrentSessionEvaluation = dto.CurrentSessionEvaluation;
                session.OldHomeWorkEvaluation = dto.OldHomeWorkEvaluation;


                session.HomeWork = dto.HomeWork;
                session.SessionDurationForStudent = dto.SessionDurationForStudent;
                session.SessionDurationForTeacher = dto.SessionDurationForTeacher;

                if (session.InvoiceStatusForStudent == StudentInvoiceStatus.Sent || session.InvoiceStatusForStudent == StudentInvoiceStatus.Paid)
                {
                    if (session.InvoiceTypeForStudentInMonthlyInvoice == SessionInvoiceType.PAID)
                    {
                        int SessionDurationInMinutes = (int)(session.ToDateStudent.Value - session.DateStudent.Value).TotalMinutes;
                        int diffMinutes = session.SessionDurationForStudent - SessionDurationInMinutes;
                        if (diffMinutes < 0)
                        {
                            session.CreditMinues = diffMinutes * -1;
                            session.DebitMinutes = 0;
                        }
                        else if (diffMinutes > 0)
                        {
                            session.CreditMinues = 0;
                            session.DebitMinutes = diffMinutes;
                        }
                        else
                        {
                            session.CreditMinues = 0;
                            session.DebitMinutes = 0;
                        }
                    }

                }

                var newSession = await CreateNewSession(session);
                if (newSession.Success)
                {
                    var result = await repository.SessionRepository.Update(session);
                    if (result.Id > 0)
                    {
                        var addSessionResult = await repository.SessionRepository.Insert(newSession.Data);
                        return new ServiceResponse<SessionDto>(result);
                    }
                    else
                    {
                        return new ServiceResponse<SessionDto>(result);
                    }

                }
                else
                {
                    return newSession;
                }
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SessionDto>> UpdateSessionReport(SessionUpdateReport dto)
        {
            try
            {

                var session = await repository.SessionRepository.GetById(dto.Id);
                session.Status = SessionStatus.Finished;
                session.SessionAttendenceStatus = dto.SessionAttendenceStatus;
                session.CurrentSessionEvaluation = dto.CurrentSessionEvaluation;
                session.OldHomeWorkEvaluation = dto.OldHomeWorkEvaluation;
                session.HomeWork = dto.HomeWork;
                session.SessionDurationForStudent = dto.SessionDurationForStudent;
                session.SessionDurationForTeacher = dto.SessionDurationForTeacher;

                session.InvoiceTypeForStudent = dto.InvoiceTypeForStudent;
                session.InvoiceTypeForTeacher = dto.InvoiceTypeForTeacher;
                if (session.InvoiceStatusForStudent == StudentInvoiceStatus.Sent || session.InvoiceStatusForStudent == StudentInvoiceStatus.Paid)
                {
                    int SessionDurationInMinutes = session.SessionDurationForStudentInMonthlyInvoice;// (int)(session.ToDateStudent.Value - session.DateStudent.Value).TotalMinutes;
                    int diffMinutes = session.SessionDurationForStudent - SessionDurationInMinutes;

                    if (session.InvoiceTypeForStudentInMonthlyInvoice == SessionInvoiceType.PAID && dto.InvoiceTypeForStudent == SessionInvoiceType.FREE)
                    {
                        session.CreditMinues = SessionDurationInMinutes;
                        session.DebitMinutes = 0;
                    }

                    else if (session.InvoiceTypeForStudentInMonthlyInvoice == SessionInvoiceType.FREE && dto.InvoiceTypeForStudent == SessionInvoiceType.PAID)
                    {
                        session.CreditMinues = 0;
                        session.DebitMinutes = SessionDurationInMinutes;
                    }

                    else if (session.InvoiceTypeForStudentInMonthlyInvoice == SessionInvoiceType.PAID && dto.InvoiceTypeForStudent == SessionInvoiceType.PAID)
                    {
                        if (diffMinutes < 0)
                        {
                            session.CreditMinues = diffMinutes * -1;
                            session.DebitMinutes = 0;
                        }
                        else if (diffMinutes > 0)
                        {
                            session.CreditMinues = 0;
                            session.DebitMinutes = diffMinutes;
                        }
                        else
                        {
                            session.CreditMinues = 0;
                            session.DebitMinutes = 0;
                        }
                    }
                    else
                    {
                        session.CreditMinues = 0;
                        session.DebitMinutes = 0;
                    }
                }
                else
                {
                    session.InvoiceTypeForStudentInMonthlyInvoice = dto.InvoiceTypeForStudent;
                    session.SessionDurationForStudentInMonthlyInvoice = dto.SessionDurationForStudent;
                }
                var result = await repository.SessionRepository.Update(session);
                if (result.Id > 0)
                {

                    return new ServiceResponse<SessionDto>(result);
                }
                else
                {
                    return new ServiceResponse<SessionDto>("failed to update session");
                }
            }
            catch (Exception ex)
            {

                return new ServiceResponse<SessionDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SessionDto>> CloseSession(SessionCloseDto dto)
        {
            try
            {
                var session = await repository.SessionRepository.GetById(dto.Id);
                session.HomeWork = dto.HomeWork;
                session.Status = SessionStatus.Finished;
                session.SessionAttendenceStatus = dto.SessionAttendenceStatus;
                session = CalculateSessionInvoiceTypeBasedOnAttendeceStatus(session);

                if (session.SessionType == SessionType.OneTime)
                {
                    var result = await repository.SessionRepository.Update(session);
                    return new ServiceResponse<SessionDto>(result);
                }
                else
                {
                    var newSession = await CreateNewSession(session);
                    if (newSession.Success)
                    {
                        var result = await repository.SessionRepository.Update(session);
                        if (result.Id > 0)
                        {
                            var addSessionResult = await repository.SessionRepository.Insert(newSession.Data);
                            return new ServiceResponse<SessionDto>(result);
                        }
                        else
                        {
                            return new ServiceResponse<SessionDto>(result);
                        }
                    }
                    else
                    {
                        return newSession;
                    }
                }
            }
            catch (Exception ex)
            {

                return new ServiceResponse<SessionDto>(ex.GetExceptionsDetails());
            }
        }

        private SessionDto CalculateSessionInvoiceTypeBasedOnAttendeceStatus(SessionDto session)
        {
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.Attended)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.PAID;
                session.InvoiceStatusForTeacher = SessionInvoiceType.PAID;
            }
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.TeacherAbsent)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.FREE;
                session.InvoiceStatusForTeacher = SessionInvoiceType.FREE;
            }
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.StudentAbsent)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.PAID;
                session.InvoiceStatusForTeacher = SessionInvoiceType.FREE;
            }
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.TeacherApologized)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.FREE;
                session.InvoiceStatusForTeacher = SessionInvoiceType.FREE;
            }
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.StudentApologized)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.FREE;
                session.InvoiceStatusForTeacher = SessionInvoiceType.FREE;
            }
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.CancelledBySystem)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.FREE;
                session.InvoiceStatusForTeacher = SessionInvoiceType.FREE;
            }
            if (session.SessionAttendenceStatus == SessionAttendenceStatus.CancelledByAdmin)
            {
                session.InvoiceStatusForStudent = SessionInvoiceType.FREE;
                session.InvoiceStatusForTeacher = SessionInvoiceType.FREE;
            }
            return session;
        }

        private async Task<ServiceResponse<SessionDto>> CreateNewSession(SessionDto session)
        {

            var teacher = await repository.TeacherRepository.FindById(session.TeacherId);

            var student = await repository.StudentRepository.FindById(session.StudentId);
            if (!student.IsStudentActive)
            {
                return new ServiceResponse<SessionDto>("student is not active");
            }

            var studentCalender = await repository.CalenderRepository.GetById(session.CalenderId);
            if (studentCalender.IsDeleted && session.SessionType == 0)
            {
                return new ServiceResponse<SessionDto>("student calender is not active");
            }

            var sessionDay = session.SessionDay; // DayOfWeek
            if (!IsSessionOnActiveDay(studentCalender, sessionDay))
            {
                return new ServiceResponse<SessionDto>("calender day is not active");
            }

            var allSessionsForSessionDay = await repository.SessionRepository.GetAll(new SessionSearchDto
            {
                CalenderId = session.CalenderId,
                SessionDay = session.SessionDay
            });
            var firstEmptyDay = GetFirstEmptyDayAfterWeeks(studentCalender, session.SessionDay, session.Date.Date, 8);


            var dates = SessionDateCalculator.CalculateSessionDates(
                   firstEmptyDay.Value.CombineDateAndTime(session.DateStudent.Value),
                   firstEmptyDay.Value.CombineDateAndTime(session.ToDateStudent.Value),
                   teacher.Timezone,
                   student.Timezone
            );

            var sessionDto = new SessionDto
            {
                CalenderId = session.CalenderId,
                StudentId = session.StudentId,
                TeacherId = session.TeacherId,
                CourseId = session.CourseId,
                Date = dates.TeacherDate,
                ToDate = dates.TeacherToDate,
                DateStudent = dates.StudentDate,
                ToDateStudent = dates.StudentToDate,
                Status = SessionStatus.NotStarted,
                IsActive = true,
                //CreatedBy = 1,
                CreatedDate = DateTime.UtcNow,
                TeacherHourAmount = teacher.TeacherHourAmount,
                StudentHourAmount = student.StudentHourAmount,
                SessionLink = studentCalender.SessionLink,
                SessionDay = session.SessionDay

            };

            bool isTeacherOverlapping = await repository.SessionRepository.TeacherHasOverlap(sessionDto.Date, sessionDto.ToDate, sessionDto.TeacherId);

            if (isTeacherOverlapping)
            {
                return new ServiceResponse<SessionDto>("Session overlaps with existing session for the student or teacher.");
            }

            bool isStudentOverlapping = await repository.SessionRepository.StudentHasOverlap(sessionDto.DateStudent.Value, sessionDto.ToDate, sessionDto.StudentId);

            if (isStudentOverlapping)
            {
                return new ServiceResponse<SessionDto>("Session overlaps with existing session for the student or teacher.");
            }
            return new ServiceResponse<SessionDto>(sessionDto);
        }


        public DateTime? GetFirstEmptyDayAfterWeeks(CalenderDto calendar, DayOfWeek targetDay, DateTime startDate, int startAfterWeeks)
        {
            if (calendar == null)
                return null;

            // ✅ Check if target day is active in calendar
            bool isActiveDay = targetDay switch
            {
                DayOfWeek.Sunday => calendar.SunDay,
                DayOfWeek.Monday => calendar.MonDay,
                DayOfWeek.Tuesday => calendar.Tuesday,
                DayOfWeek.Wednesday => calendar.Wednesday,
                DayOfWeek.Thursday => calendar.Thursday,
                DayOfWeek.Friday => calendar.Friday,
                DayOfWeek.Saturday => calendar.SaturDay,
                _ => false
            };

            if (!isActiveDay)
                return null;

            // ✅ Add 8 weeks (or any number) directly
            DateTime targetDate = startDate.AddDays(startAfterWeeks * 7);

            // ✅ Ensure it's the same day of week (just a safety check)
            if (targetDate.DayOfWeek != targetDay)
            {
                // Adjust to the next occurrence of the same day
                int diff = ((int)targetDay - (int)targetDate.DayOfWeek + 7) % 7;
                targetDate = targetDate.AddDays(diff);
            }

            return targetDate;
        }


        public bool IsSessionOnActiveDay(CalenderDto studentCalendar, DayOfWeek sessionDay)
        {
            return sessionDay switch
            {
                DayOfWeek.Sunday => studentCalendar.SunDay,
                DayOfWeek.Monday => studentCalendar.MonDay,
                DayOfWeek.Tuesday => studentCalendar.Tuesday,
                DayOfWeek.Wednesday => studentCalendar.Wednesday,
                DayOfWeek.Thursday => studentCalendar.Thursday,
                DayOfWeek.Friday => studentCalendar.Friday,
                DayOfWeek.Saturday => studentCalendar.SaturDay,
                _ => false
            };
        }


        #region attachment
        public async Task<ServiceResponse<SessionAttachment>> InsertAttachment(SessionAttachment dto)
        {
            try
            {
                var result = await repository.SessionAttachmentRepository.Insert(dto);
                return new ServiceResponse<SessionAttachment>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionAttachment>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<SessionAttachment>>> GetAttachmentBySessionId(int sessionId)
        {
            try
            {
                var result = await repository.SessionAttachmentRepository.GetBySessionId(sessionId);
                return new ServiceResponse<List<SessionAttachment>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<SessionAttachment>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<SessionAttachment>> GetAttachmentByAttachmentId(int Id)
        {
            try
            {
                var result = await repository.SessionAttachmentRepository.GetById(Id);
                return new ServiceResponse<SessionAttachment>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<SessionAttachment>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<int>> DeleteAttachment(int attachmentId)
        {
            try
            {
                var result = await repository.SessionAttachmentRepository.Delete(attachmentId);
                return new ServiceResponse<int>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        #endregion
    }
}
