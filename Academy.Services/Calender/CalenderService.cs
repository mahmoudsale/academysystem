using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Session;
using Academy.Repository.Interface;
using Academy.Services.Helper;
using Academy.Shared;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Academy.Shared.GenericResponse;

namespace Academy.Services.Calender
{
    public class CalenderService : ICalenderService
    {
        private readonly IRepositoryWrapper repository;
        private readonly CommonLocalizationService myLocalizer;

        public CalenderService(IRepositoryWrapper repository, CommonLocalizationService myLocalizer)
        {
            this.repository = repository;
            this.myLocalizer = myLocalizer;
        }
        public async Task<ServiceResponse<int>> Delete(int Id)
        {
            try
            {
                var deleteResult = await repository.CalenderRepository.Delete(Id);
                return new ServiceResponse<int>(deleteResult);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }
        public async Task<ServiceResponse<int>> ActivateCalender(int Id)
        {
            try
            {
                var activateResult = await repository.CalenderRepository.ActivateCalender(Id);
                var dto = await repository.CalenderRepository.GetById(Id);
                var result = await DoInsert(dto);
                if (!result.Success)
                {
                    var deleteResult = await repository.CalenderRepository.Delete(Id);
                    return new ServiceResponse<int>(result.Errors);
                }
                return new ServiceResponse<int>(activateResult);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<int>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<List<CalenderResponseDto>>> GetAll(CalenderSearchDto? dto)
        {
            try
            {
                var result = await repository.CalenderRepository.GetAll(dto);
                return new ServiceResponse<List<CalenderResponseDto>>(result);

            }
            catch (Exception ex)
            {
                return new ServiceResponse<List<CalenderResponseDto>>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CalenderDto>> GetById(int Id)
        {
            try
            {
                var result = await repository.CalenderRepository.GetById(Id);
                return new ServiceResponse<CalenderDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CalenderDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CalenderResponseDto>> FindById(int Id)
        {
            try
            {
                var result = await repository.CalenderRepository.FindById(Id);
                return new ServiceResponse<CalenderResponseDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CalenderResponseDto>(ex.GetExceptionsDetails());
            }
        }

        public async Task<ServiceResponse<CalenderDto>> Insert(CalenderDto dto)
        {
            var result = await DoInsert(dto);
            return result;
        }



        private async Task<ServiceResponse<CalenderDto>> DoInsert(CalenderDto dto)
        {
            try
            {
                // Check for overlapping with teacher's existing calendars
                var teacherOverlap = await CheckForTeacherOverlap(dto);
                if (!teacherOverlap.Success)
                {
                    return new ServiceResponse<CalenderDto>(teacherOverlap.Message);
                }

                // Check for overlapping with student's existing calendars
                var studentOverlap = await CheckForStudentOverlap(dto);
                if (!studentOverlap.Success)
                {
                    return new ServiceResponse<CalenderDto>(studentOverlap.Message);
                }

                var result = await repository.CalenderRepository.Insert(dto);
                if (result.Id > 0)
                {
                    var sessions = await GenerateSessionsFromCalenderWithOffsets(dto);
                    if (sessions.Any())
                    {
                        foreach (var session in sessions)
                        {
                            var saveSessionResult = await repository.SessionRepository.Insert(session);
                        }
                    }
                }
                return new ServiceResponse<CalenderDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CalenderDto>(ex.GetExceptionsDetails());
            }
        }


        private async Task<ServiceResponse<bool>> CheckForTeacherOverlap(CalenderDto dto)
        {
            var existingCalendars = await repository.CalenderRepository.GetAll(new CalenderSearchDto
            {
                PageSize = -1,
                TeacherId = dto.TeacherId,
            });

            if (existingCalendars.TotalCount == 0 || existingCalendars.Data.Count == 0 || !existingCalendars.Data.Any())
            {
                return new ServiceResponse<bool>(true);
            }

            foreach (var existingCal in existingCalendars.Data)
            {
                var (hasOverlap, overlapDetails) = HasTimeOverlap(dto, existingCal);
                if (hasOverlap)
                {
                    string message = string.Format(myLocalizer.GetLocalizedString("TeacherConflictMessage"), existingCal.Id.ToString(), overlapDetails);

                    return new ServiceResponse<bool>(message);
                }
            }

            return new ServiceResponse<bool>(true);
        }

        private async Task<ServiceResponse<bool>> CheckForStudentOverlap(CalenderDto dto)
        {
            var existingCalendars = await repository.CalenderRepository.GetAll(new CalenderSearchDto
            {
                PageSize = -1,
                StudentId = dto.StudentId,
            });

            if (existingCalendars.TotalCount == 0 || existingCalendars.Data.Count == 0 || !existingCalendars.Data.Any())
            {
                return new ServiceResponse<bool>(true);
            }

            foreach (var existingCal in existingCalendars.Data)
            {
                var (hasOverlap, overlapDetails) = HasTimeOverlap(dto, existingCal);
                if (hasOverlap)
                {
                    string message = string.Format(myLocalizer.GetLocalizedString("StudentConflictMessage"), existingCal.Id.ToString(), overlapDetails);

                    return new ServiceResponse<bool>(message);
                }
            }

            return new ServiceResponse<bool>(true);
        }
        private (bool hasOverlap, string overlapDetails) HasTimeOverlap(CalenderDto newCal, CalenderResponseDto existingCal)
        {
            var overlapDetails = new List<string>();

            // Skip comparing with the same record (for updates)
            if (newCal.Id == existingCal.Id)
                return (false, string.Empty);

            // Check each day for time overlaps
            var days = new[]
            {
                new {
                    DayName = "Saturday",
                    NewDay = newCal.SaturDay,
                    NewFrom = newCal.SaturDayFromTime,
                    NewTo = newCal.SaturDayToTime,
                    ExistingDay = existingCal.SaturDay,
                    ExistingFrom = existingCal.SaturDayFromTime,
                    ExistingTo = existingCal.SaturDayToTime
                },
                new {
                    DayName = "Sunday",
                    NewDay = newCal.SunDay,
                    NewFrom = newCal.SunDayFromTime,
                    NewTo = newCal.SunDayToTime,
                    ExistingDay = existingCal.SunDay,
                    ExistingFrom = existingCal.SunDayFromTime,
                    ExistingTo = existingCal.SunDayToTime
                },
                new {
                    DayName = "Monday",
                    NewDay = newCal.MonDay,
                    NewFrom = newCal.MonDayFromTime,
                    NewTo = newCal.MonDayToTime,
                    ExistingDay = existingCal.MonDay,
                    ExistingFrom = existingCal.MonDayFromTime,
                    ExistingTo = existingCal.MonDayToTime
                },
                new {
                    DayName = "Tuesday",
                    NewDay = newCal.Tuesday,
                    NewFrom = newCal.TuesDayFromTime,
                    NewTo = newCal.TuesDayToTime,
                    ExistingDay = existingCal.Tuesday,
                    ExistingFrom = existingCal.TuesDayFromTime,
                    ExistingTo = existingCal.TuesDayToTime
                },
                new {
                    DayName = "Wednesday",
                    NewDay = newCal.Wednesday,
                    NewFrom = newCal.WednesdayFromTime,
                    NewTo = newCal.WednesdayToTime,
                    ExistingDay = existingCal.Wednesday,
                    ExistingFrom = existingCal.WednesdayFromTime,
                    ExistingTo = existingCal.WednesdayToTime
                },
                new {
                    DayName = "Thursday",
                    NewDay = newCal.Thursday,
                    NewFrom = newCal.ThursdayFromTime,
                    NewTo = newCal.ThursdayToTime,
                    ExistingDay = existingCal.Thursday,
                    ExistingFrom = existingCal.ThursdayFromTime,
                    ExistingTo = existingCal.ThursdayToTime
                },
                new {
                    DayName = "Friday",
                    NewDay = newCal.Friday,
                    NewFrom = newCal.FridayFromTime,
                    NewTo = newCal.FridayToTime,
                    ExistingDay = existingCal.Friday,
                    ExistingFrom = existingCal.FridayFromTime,
                    ExistingTo = existingCal.FridayToTime
                }
            };

            foreach (var day in days)
            {
                if (day.NewDay && day.ExistingDay &&
                    !string.IsNullOrEmpty(day.NewFrom) && !string.IsNullOrEmpty(day.NewTo) &&
                    !string.IsNullOrEmpty(day.ExistingFrom) && !string.IsNullOrEmpty(day.ExistingTo))
                {
                    // Parse string times to TimeSpan for comparison
                    if (TimeSpan.TryParse(day.NewFrom, out TimeSpan newFrom) &&
                        TimeSpan.TryParse(day.NewTo, out TimeSpan newTo) &&
                        TimeSpan.TryParse(day.ExistingFrom, out TimeSpan existingFrom) &&
                        TimeSpan.TryParse(day.ExistingTo, out TimeSpan existingTo))
                    {
                        if (newFrom < existingTo && newTo > existingFrom)
                        {
                            overlapDetails.Add(string.Format(
                                myLocalizer.GetLocalizedString("OverlapDetailMessage"),
                                day.DayName,
                                day.NewFrom,
                                day.NewTo,
                                day.ExistingFrom,
                                day.ExistingTo
                            ));

                            //overlapDetails.Add($"{day.DayName}: {day.NewFrom} - {day.NewTo} {myLocalizer.GetLocalizedString("conflicts with")} {day.ExistingFrom} - {day.ExistingTo}");
                        }
                    }
                }
            }

            return (overlapDetails.Any(), string.Join("; ", overlapDetails));
        }

        public async Task<List<SessionDto>> GenerateSessionsFromCalenderWithOffsets(CalenderDto calender)
        {
            var teacher = await repository.TeacherRepository.FindById(calender.TeacherId);
            var student = await repository.StudentRepository.FindById(calender.StudentId);
            var siteSetting = await repository.SiteSettingRepository.Get();
            int weeksInFuture = siteSetting.GenerateSessionsForNextWeeksCount > 0 ? siteSetting.GenerateSessionsForNextWeeksCount : 4;
            var sessions = new List<SessionDto>();

            // Convert offset string to TimeSpan
            TimeSpan teacherOffset = TimeSpan.Parse(teacher.Timezone);
            TimeSpan studentOffset = TimeSpan.Parse(student.Timezone);

            var dayConfigs = new List<(bool IsActive, DayOfWeek Day, string FromTimeStr, string ToTimeStr)>
            {
                (calender.SunDay, DayOfWeek.Sunday, calender.SunDayFromTime, calender.SunDayToTime),
                (calender.MonDay, DayOfWeek.Monday, calender.MonDayFromTime, calender.MonDayToTime),
                (calender.Tuesday, DayOfWeek.Tuesday, calender.TuesDayFromTime, calender.TuesDayToTime),
                (calender.Wednesday, DayOfWeek.Wednesday, calender.WednesdayFromTime, calender.WednesdayToTime),
                (calender.Thursday, DayOfWeek.Thursday, calender.ThursdayFromTime, calender.ThursdayToTime),
                (calender.Friday, DayOfWeek.Friday, calender.FridayFromTime, calender.FridayToTime),
                (calender.SaturDay, DayOfWeek.Saturday, calender.SaturDayFromTime, calender.SaturDayToTime),
            };


            foreach (var dayConfig in dayConfigs.Where(d => d.IsActive))
            {
                DateTime today = DateTime.Now;  // Current time
                DateTime baseDate = calender.Date.Date;

                // Parse times
                TimeSpan fromTime = TimeSpan.Zero;
                TimeSpan toTime = TimeSpan.Zero;

                TimeSpan.TryParse(dayConfig.FromTimeStr, out fromTime);
                TimeSpan.TryParse(dayConfig.ToTimeStr, out toTime);

                // Find first occurrence of the day
                int daysToAdd = ((int)dayConfig.Day - (int)baseDate.DayOfWeek + 7) % 7;
                DateTime firstDate = baseDate.AddDays(daysToAdd);

                DateTime firstDateTime = firstDate.Date + fromTime;

                // If the first session is already in the past → next week
                if (firstDateTime < today)
                {
                    firstDateTime = firstDateTime.AddDays(7);
                }

                // Now generate next weeks
                for (int week = 0; week < weeksInFuture; week++)
                {
                    DateTime sessionDate = firstDateTime.AddDays(week * 7);
                    DateTime toDate = sessionDate.Date + toTime;

                    // If ToTime is next day (crossing midnight)
                    if (toTime <= fromTime)
                    {
                        toDate = toDate.AddDays(1);
                    }

                    // student local datetime
                    DateTime dateStudent = sessionDate;
                    DateTime toDateStudent = toDate;

                    // Convert student local time to UTC using offset
                    DateTime dateStudentUtc = dateStudent - studentOffset;
                    DateTime toDateStudentUtc = toDateStudent - studentOffset;

                    // Convert UTC to teacher local time using offset
                    DateTime FormDateTeacher = dateStudentUtc + teacherOffset;
                    DateTime toDateTeacher = toDateStudentUtc + teacherOffset;

                    sessions.Add(new SessionDto
                    {
                        CalenderId = calender.Id,
                        StudentId = calender.StudentId,
                        TeacherId = calender.TeacherId,
                        CourseId = calender.CourseId,
                        Date = FormDateTeacher,
                        ToDate = toDateTeacher,
                        DateStudent = dateStudent,
                        ToDateStudent = toDateStudent,
                        Status = 0,
                        IsActive = true,
                        CreatedBy = calender.CreatedBy,
                        CreatedDate = DateTime.UtcNow,
                        TeacherHourAmount = teacher.TeacherHourAmount,
                        StudentHourAmount = student.StudentHourAmount,
                        SessionLink = calender.SessionLink,
                        SessionDay = dayConfig.Day
                    });
                }
            }



            return sessions;
        }

        public async Task<List<SessionDto>> GenerateSessionsFromCalenderWithOffsets(CalenderDto calender, List<(bool IsActive, DayOfWeek Day, string? FromTimeStr, string? ToTimeStr)> dayConfigs)
        {
            var teacher = await repository.TeacherRepository.FindById(calender.TeacherId);
            var student = await repository.StudentRepository.FindById(calender.StudentId);
            int weeksInFuture = 8;
            var sessions = new List<SessionDto>();

            // Convert offset string to TimeSpan
            TimeSpan teacherOffset = TimeSpan.Parse(teacher.Timezone);
            TimeSpan studentOffset = TimeSpan.Parse(student.Timezone);


            foreach (var dayConfig in dayConfigs.Where(d => d.IsActive))
            {
                DateTime currentDate = calender.Date;
                int daysToAdd = ((int)dayConfig.Day - (int)currentDate.DayOfWeek + 7) % 7;
                currentDate = currentDate.AddDays(daysToAdd);

                for (int week = 0; week < weeksInFuture; week++)
                {
                    var sessionDate = currentDate.AddDays(week * 7);

                    // Parse times
                    TimeSpan fromTime = TimeSpan.Zero;
                    TimeSpan toTime = TimeSpan.Zero;

                    if (!string.IsNullOrWhiteSpace(dayConfig.FromTimeStr))
                        TimeSpan.TryParse(dayConfig.FromTimeStr, out fromTime);

                    if (!string.IsNullOrWhiteSpace(dayConfig.ToTimeStr))
                        TimeSpan.TryParse(dayConfig.ToTimeStr, out toTime);

                    // student local datetime
                    DateTime dateStudnet = sessionDate.Date + fromTime;
                    DateTime toDateStudent = sessionDate.Date + toTime;

                    // Convert student local time to UTC using offset
                    DateTime dateStudnetUtc = dateStudnet - studentOffset;
                    DateTime toDateStudentUtc = toDateStudent - studentOffset;

                    // Convert UTC to student local time using offset
                    DateTime date = dateStudnetUtc + teacherOffset;
                    DateTime toDate = toDateStudentUtc + teacherOffset;

                    var sessionDto = new SessionDto
                    {
                        CalenderId = calender.Id,
                        StudentId = calender.StudentId,
                        TeacherId = calender.TeacherId,
                        CourseId = calender.CourseId,
                        Date = date,
                        ToDate = toDate,
                        DateStudent = dateStudnet,
                        ToDateStudent = toDateStudent,
                        Status = 0,
                        IsActive = true,
                        CreatedBy = calender.CreatedBy,
                        CreatedDate = DateTime.UtcNow,
                        TeacherHourAmount = teacher.TeacherHourAmount,
                        StudentHourAmount = student.StudentHourAmount,
                        SessionLink = calender.SessionLink,
                        SessionDay = dayConfig.Day

                    };

                    sessions.Add(sessionDto);
                }
            }
            return sessions;
        }




        public async Task<ServiceResponse<CalenderDto>> Update(CalenderDto dto)
        {
            var session = await repository.SessionRepository.GetAll(new SessionSearchDto
            {
                CalenderId = dto.Id
            });
            if (session.Data == null || session.Data.Count == 0)
            {
                dto.Date = dto.Date < DateTime.Now.Date ? DateTime.Now.Date : dto.Date;
                var result = await DoInsert(dto);
                return result;
            }
            else
            {
                return await DoUpdate(dto);
            }

        }

        private async Task<ServiceResponse<CalenderDto>> DoUpdate(CalenderDto dto)
        {
            try
            {

                var existingCalender = await repository.CalenderRepository.GetById(dto.Id);
                var (addedDays, deletedDays, changedDays) = GetCalendarChanges(existingCalender, dto);

                // Check for overlapping with teacher's existing calendars
                var teacherOverlap = await CheckForTeacherOverlap(dto);
                if (!teacherOverlap.Success)
                {
                    return new ServiceResponse<CalenderDto>(teacherOverlap.Message);
                }

                // Check for overlapping with student's existing calendars
                var studentOverlap = await CheckForStudentOverlap(dto);
                if (!studentOverlap.Success)
                {
                    return new ServiceResponse<CalenderDto>(studentOverlap.Message);
                }

                var result = await repository.CalenderRepository.Update(dto);
                if (result.Id > 0)
                {
                    if (addedDays.Any())
                    {
                        var sessions = await GenerateSessionsFromCalenderWithOffsets(dto, addedDays);
                        if (sessions.Any())
                        {
                            foreach (var session in sessions)
                            {
                                var saveSessionResult = await repository.SessionRepository.Insert(session);
                            }
                        }
                    }

                    if (deletedDays.Any())
                    {
                        foreach (var deletedDay in deletedDays)
                        {
                            var sessions = await LoadAllSessionToDelete(dto.Id, deletedDay.Day);
                            if (sessions.Any())
                            {
                                foreach (var session in sessions)
                                {
                                    if (session.InvoiceStatusForStudent == StudentInvoiceStatus.NotSent)
                                    {
                                        var saveSessionResult = await repository.SessionRepository.Delete(session.Id);
                                    }
                                    else
                                    {

                                    }

                                }
                            }
                        }
                    }


                    if (changedDays.Any())
                    {
                        foreach (var changedDay in changedDays)
                        {
                            var sessions = await LoadAllSessionToChaneg(dto.Id, changedDay.Day);
                            if (sessions.Any())
                            {
                                foreach (var session in sessions)
                                {
                                    var dates = SessionDateCalculator.CalculateSessionDates(
                                          session.DateStudent.Value.ReplaceTime(changedDay.From),
                                          session.ToDateStudent.Value.ReplaceTime(changedDay.To),
                                          session.TeacherTimeZone,
                                          session.StudentTimeZone
                                    );

                                    session.Date = dates.TeacherDate;
                                    session.ToDate = dates.TeacherToDate;
                                    session.DateStudent = dates.StudentDate;
                                    session.ToDateStudent = dates.StudentToDate;

                                    var sessionDto = session.ToSessionDto();

                                    var saveSessionResult = await repository.SessionRepository.Update(sessionDto);
                                }
                            }
                        }

                    }
                }
                return new ServiceResponse<CalenderDto>(result);
            }
            catch (Exception ex)
            {
                return new ServiceResponse<CalenderDto>(ex.GetExceptionsDetails());
            }
        }

        private async Task<List<SessionResponseDto>> LoadAllSessionToChaneg(int id, DayOfWeek day)
        {
            var sessions = await repository.SessionRepository.GetAll(new SessionSearchDto
            {
                CalenderId = id,
                Status = SessionStatus.NotStarted,
                SessionDay = day
            });
            return sessions.Data; ;
        }

        private async Task<List<SessionResponseDto>> LoadAllSessionToDelete(int id, DayOfWeek day)
        {

            var sessions = await repository.SessionRepository.GetAll(new SessionSearchDto
            {
                CalenderId = id,
                Status = SessionStatus.NotStarted,
                SessionDay = day
            });
            return sessions.Data; ;
        }

        private (List<(bool IsActive, DayOfWeek Day, string? From, string? To)> Added,
        List<(bool IsActive, DayOfWeek Day, string? From, string? To)> Deleted,
        List<(bool IsActive, DayOfWeek Day, string? From, string? To)> Changed)
        GetCalendarChanges(CalenderDto oldCal, CalenderDto newCal)
        {
            var added = new List<(bool, DayOfWeek, string?, string?)>();
            var deleted = new List<(bool, DayOfWeek, string?, string?)>();
            var changed = new List<(bool, DayOfWeek, string?, string?)>();

            // Represent both calendars as comparable lists of tuples
            var oldConfigs = new List<(bool IsActive, DayOfWeek Day, string? From, string? To)>
            {
                (oldCal.SaturDay, DayOfWeek.Saturday, oldCal.SaturDayFromTime, oldCal.SaturDayToTime),
                (oldCal.SunDay, DayOfWeek.Sunday, oldCal.SunDayFromTime, oldCal.SunDayToTime),
                (oldCal.MonDay, DayOfWeek.Monday, oldCal.MonDayFromTime, oldCal.MonDayToTime),
                (oldCal.Tuesday, DayOfWeek.Tuesday, oldCal.TuesDayFromTime, oldCal.TuesDayToTime),
                (oldCal.Wednesday, DayOfWeek.Wednesday, oldCal.WednesdayFromTime, oldCal.WednesdayToTime),
                (oldCal.Thursday, DayOfWeek.Thursday, oldCal.ThursdayFromTime, oldCal.ThursdayToTime),
                (oldCal.Friday, DayOfWeek.Friday, oldCal.FridayFromTime, oldCal.FridayToTime)
            };

            var newConfigs = new List<(bool IsActive, DayOfWeek Day, string? From, string? To)>
            {
                (newCal.SaturDay, DayOfWeek.Saturday, newCal.SaturDayFromTime, newCal.SaturDayToTime),
                (newCal.SunDay, DayOfWeek.Sunday, newCal.SunDayFromTime, newCal.SunDayToTime),
                (newCal.MonDay, DayOfWeek.Monday, newCal.MonDayFromTime, newCal.MonDayToTime),
                (newCal.Tuesday, DayOfWeek.Tuesday, newCal.TuesDayFromTime, newCal.TuesDayToTime),
                (newCal.Wednesday, DayOfWeek.Wednesday, newCal.WednesdayFromTime, newCal.WednesdayToTime),
                (newCal.Thursday, DayOfWeek.Thursday, newCal.ThursdayFromTime, newCal.ThursdayToTime),
                (newCal.Friday, DayOfWeek.Friday, newCal.FridayFromTime, newCal.FridayToTime)
            };

            // Compare both configurations
            foreach (var newDay in newConfigs)
            {
                var oldDay = oldConfigs.First(x => x.Day == newDay.Day);

                if (!oldDay.IsActive && newDay.IsActive)
                {
                    // Newly added active day
                    added.Add(newDay);
                }
                else if (oldDay.IsActive && !newDay.IsActive)
                {
                    // Day removed
                    deleted.Add(oldDay);
                }
                else if (oldDay.IsActive && newDay.IsActive &&
                         (!string.Equals(oldDay.From, newDay.From, StringComparison.OrdinalIgnoreCase) ||
                          !string.Equals(oldDay.To, newDay.To, StringComparison.OrdinalIgnoreCase)))
                {
                    // Same day active, but time changed
                    changed.Add(newDay);
                }
            }

            return (added, deleted, changed);
        }



    }
}
