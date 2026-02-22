using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.Teacher;
using Academy.MVC.NotificationManager;
using Academy.Services;
using Academy.Services.Helper;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class CalenderController : BaseController
    {
        private readonly IServiceWrapper service;

        public CalenderController(IServiceWrapper service)
        {
            this.service = service;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.Teachers = await service.LookupService.GetTeacherList();
            ViewBag.Students = await service.LookupService.GetStudentList();
            return View();
        }
        public async Task<IActionResult> LoadAllCalenders()
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            // Custom filters
            var teacherId = Request.Form["teacherId"].FirstOrDefault();
            var studentId = Request.Form["studentId"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;


            var result = await service.CalenderService.GetAll(new CalenderSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : !string.IsNullOrEmpty(studentId) ? int.Parse(studentId.ToString()) : null,
                TeacherId = CurrentUser.IsTeacher ? CurrentUser.UserContextId : !string.IsNullOrEmpty(teacherId) ? int.Parse(teacherId.ToString()) : null,
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }

        public async Task<IActionResult> Create(int StudentId, string StudentName)
        {
            var model = new CalenderDto
            {
                StudentList = await service.LookupService.GetStudentList(),
                TeacherList = await service.LookupService.GetTeacherList(),
                CourseList = await service.LookupService.GetCourseList()
            };
            model.StudentId = StudentId;
            ViewBag.StudentName = StudentName;
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CalenderDto dto, string StudentName)
        {
            dto.StudentList = await service.LookupService.GetStudentList();
            dto.TeacherList = await service.LookupService.GetTeacherList();
            dto.CourseList = await service.LookupService.GetCourseList();

            ViewBag.StudentName = StudentName;
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.CalenderService.Insert(dto);

            if (result.Success)
            {
                TempData["Success"] = localizer.GetLocalizedString("SavedSuccessfully");
                // Queue background task
                _ = SendCalenderNotificationInBackground(dto.Id, dto.StudentId, dto.TeacherId);
                return RedirectToAction("Profile", "Student", new { id = dto.StudentId });
            }
            else
            {

                TempData["Error"] = localizer.GetLocalizedString("SavedFaild");
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }

        }


        protected Task SendCalenderNotificationInBackground(int calenderId, int studentId, int teacherId)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedService = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();

                    // Load data
                    var studentResponse = await scopedService.StudentService.FindById(studentId);
                    var teacherResponse = await scopedService.TeacherService.FindById(teacherId);
                    var calenderResponse = await scopedService.CalenderService.FindById(calenderId);

                    if (!studentResponse.Success || studentResponse.Data == null) return;
                    if (!teacherResponse.Success || teacherResponse.Data == null) return;
                    if (!calenderResponse.Success || calenderResponse.Data == null) return;

                    var student = studentResponse.Data;
                    var teacher = teacherResponse.Data;
                    var calender = calenderResponse.Data;

                    // Send to student
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.CalenderCreated,
                        RecipientUserId = $"{student.Email},{student.SecondEmail},{student.ThirdEmail}",
                        RecipientUserPhone = $"{student.Phone},{student.SecondPhone}",
                        TemplateName = EmailMessageTemplate.StudentCalender
                    },
                    calender.ToStudentCalender(student.Language, true),
                    calender.ToStudentCalenderWhatsApp(student.Language, true),
                    student.Language);

                    // Send to teacher
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.CalenderCreated,
                        RecipientUserId = teacher.Email,
                        RecipientUserPhone = teacher.Phone,
                        TemplateName = EmailMessageTemplate.TeacherCalender
                    },
                    calender.ToStudentCalender(teacher.Language, false),
                    calender.ToStudentCalenderWhatsApp(teacher.Language, false),
                    teacher.Language); // or teacher.Language if different

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending calender notification: {ex.Message}");
                }
            });
        }

        public async Task<IActionResult> Update(int Id, string StudentName)
        {
            var result = await service.CalenderService.GetById(Id);
            if (!result.Success)
            {
                return NotFound();
            }
            ViewBag.StudentName = StudentName;

            result.Data.StudentList = await service.LookupService.GetStudentList();
            result.Data.TeacherList = await service.LookupService.GetTeacherList();
            result.Data.CourseList = await service.LookupService.GetCourseList();
            return View(result.Data);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CalenderDto dto, string StudentName)
        {
            dto.StudentList = await service.LookupService.GetStudentList();
            dto.TeacherList = await service.LookupService.GetTeacherList();
            dto.CourseList = await service.LookupService.GetCourseList();
            var result = await service.CalenderService.FindById(dto.Id);
            if (!result.Success)
            {
                return NotFound();
            }

            ViewBag.StudentName = StudentName;
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var updateResult = await service.CalenderService.Update(dto);
            if (updateResult.Success)
            {
                TempData["Success"] = localizer.GetLocalizedString("SavedSuccessfully");
                // Queue background notification
                _ = SendCalenderUpdateNotificationInBackground(dto.Id, dto.StudentId, dto.TeacherId);
                return RedirectToAction("Profile", "Student", new { id = dto.StudentId });
            }
            else
            {
                TempData["Error"] = localizer.GetLocalizedString("SavedFaild");
                foreach (var item in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
        }


        protected Task SendCalenderUpdateNotificationInBackground(int calenderId, int studentId, int teacherId)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedService = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();

                    // Load data
                    var studentResponse = await scopedService.StudentService.FindById(studentId);
                    var teacherResponse = await scopedService.TeacherService.FindById(teacherId);
                    var calenderResponse = await scopedService.CalenderService.FindById(calenderId);

                    if (!studentResponse.Success || studentResponse.Data == null) return;
                    if (!teacherResponse.Success || teacherResponse.Data == null) return;
                    if (!calenderResponse.Success || calenderResponse.Data == null) return;

                    var student = studentResponse.Data;
                    var teacher = teacherResponse.Data;
                    var calender = calenderResponse.Data;

                    // Send to student
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.CalenderUpdated,
                        RecipientUserId = $"{student.Email},{student.SecondEmail}",
                        RecipientUserPhone = $"{student.Phone},{student.SecondPhone}",
                        TemplateName = EmailMessageTemplate.UpdateStudentCalender
                    },
                    calender.ToStudentCalender(),
                    calender.ToStudentCalenderWhatsApp(),
                    student.Language);

                    // Send to teacher
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.CalenderUpdated,
                        RecipientUserId = teacher.Email,
                        RecipientUserPhone = teacher.Phone,
                        TemplateName = EmailMessageTemplate.UpdateTeacherCalender
                    },
                    calender.ToStudentCalender(),
                    calender.ToStudentCalenderWhatsApp(),
                    teacher.Language); // or teacher.Language if different

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending calender update notification: {ex.Message}");
                }
            });
        }


        [HttpGet]
        public async Task<IActionResult> CalenderDetails(int Id)
        {
            var model = new CalenderProfileViewModel();
            var calenderdetails = await service.CalenderService.FindById(Id);
            model.CalenderDetails = calenderdetails.Success && calenderdetails.Data != null ? calenderdetails.Data : new CalenderResponseDto();


            return View(model);
        }



        #region delete calender
        public async Task<IActionResult> Delete(int id)
        {
            var calender = await service.CalenderService.GetById(id);
            if (!calender.HasData())
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("CalenderNotExist") });
            }

            var canDoAction = await CanDoAction(id);
            if (canDoAction)
            {
                return PartialView("_DeleteCalender", id);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("ThereAreSentSessionsToStudentRelatedToThisCalender") });
            }

        }

        private async Task<bool> CanDoAction(int id)
        {
            var sessions = await service.SessionService.GetAll(new SessionSearchDto
            {
                CalenderId = id,
                Status = SessionStatus.NotStarted
            });
            if (sessions.HasData())
            {
                var sentStatusSessions = sessions.Data.Where(x => x.InvoiceStatusForStudent == StudentInvoiceStatus.Sent);
                if (sentStatusSessions.Any())
                {
                    return false;
                }
            }
            return true;
        }


        [HttpPost]
        public async Task<IActionResult> DoDeleteCalender(int id)
        {
            var calender = await service.CalenderService.GetById(id);
            calender.Data.IsDeleted = !calender.Data.IsDeleted;
            await service.CalenderService.Delete(calender.Data.Id);
            return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });

        }

        #endregion



        #region activate calender
        public async Task<IActionResult> Activate(int id)
        {
            var calender = await service.CalenderService.GetById(id);
            if (!calender.HasData())
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("CalenderNotExist") });
            }

            var canDoAction = await CanDoActivate(id);
            if (canDoAction)
            {
                return PartialView("_ActivateCalender", id);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("ThereAreSentSessionsToStudentRelatedToThisCalender") });
            }

        }

        private async Task<bool> CanDoActivate(int id)
        {

            return true;
        }


        [HttpPost]
        public async Task<IActionResult> DoActivateCalender(int id)
        {
            await service.CalenderService.ActivateCalender(id);
            return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });

        }

        #endregion


        #region export functions
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            var reportDetails = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = -1
            });
            return await ExportViewToPdfAsync(reportDetails.Data.ToList(), "TeacherReportTemplate.cshtml", $"teacherReport{DateTime.Now.ToString("yyy-MM-dd")}");

        }

        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var reportDetails = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = -1
            });
            return ExportToExcel(reportDetails.Data, "StudentReportTemplate",
               (ws, row, s) =>
               {
                   ws.Cell(row, 1).Value = s.Code;
                   ws.Cell(row, 2).Value = s.FullName;
                   ws.Cell(row, 3).Value = s.Email;
                   ws.Cell(row, 4).Value = s.Phone;
                   ws.Cell(row, 5).Value = s.TeacherHourAmount;
                   ws.Cell(row, 6).Value = s.CityName;
                   ws.Cell(row, 7).Value = s.Timezone;
                   ws.Cell(row, 8).Value = s.CurrencyName;
                   ws.Cell(row, 9).Value = s.Language;
                   ws.Cell(row, 10).Value = s.IsActive == true ? "Active" : "Inactive";
                   ws.Cell(row, 11).Value = s.ReciveWhatsAppMessages == true ? "Yes" : "No";
               });
        }

        #endregion

        #region manage Calender Pops
        public async Task<IActionResult> ManageCalender(int id, string Type)
        {
            var siteSetting = await service.SiteSettingService.Get();
            var calender = await service.CalenderService.FindById(id);
            var student = await service.StudentService.FindById(calender.Data.StudentId);
            var teacehr = await service.TeacherService.FindById(calender.Data.TeacherId);
            if (Type == "ShowTimeTable")
            {
                if (CanShowTimeTable(id))
                {

                    var calenderForTeacher = ConvertToTeacherCalender(calender.Data, student.Data.Timezone, teacehr.Data.Timezone);
                    var timeTable = GetTeacherDayTimes(calenderForTeacher);
                    return PartialView("_ShowTimeTable", timeTable);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotShowTimeTable") });
                }
            }
            if (Type == "ShowTimeTableForStudent")
            {
                if (CanShowTimeTable(id))
                {

                    var timeTable = GetTeacherDayTimes(calender.Data);
                    return PartialView("_ShowTimeTable", timeTable);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotShowTimeTable") });
                }
            }

            else
            {
                return View();
            }

        }



        private CalenderResponseDto ConvertToTeacherCalender(CalenderResponseDto? calender, string studentOffset, string teacherOffset)
        {
            if (calender == null)
                return null;

            // Helper function to convert times for a single day
            string ConvertDayTime(bool isActive, string timeStr, DayOfWeek studentDay)
            {
                if (!isActive || string.IsNullOrWhiteSpace(timeStr))
                    return timeStr;

                DateTime converted = SessionDateCalculator.ConvertTimeBetweenOffsetsWithDayName(studentDay.ToString(), timeStr, studentOffset, teacherOffset);
                return converted.ToString("HH:mm");
            }

            // Convert each day
            if (calender.SaturDay)
            {
                calender.SaturDayFromTime = ConvertDayTime(calender.SaturDay, calender.SaturDayFromTime, DayOfWeek.Saturday);
                calender.SaturDayToTime = ConvertDayTime(calender.SaturDay, calender.SaturDayToTime, DayOfWeek.Saturday);
            }

            if (calender.SunDay)
            {
                calender.SunDayFromTime = ConvertDayTime(calender.SunDay, calender.SunDayFromTime, DayOfWeek.Sunday);
                calender.SunDayToTime = ConvertDayTime(calender.SunDay, calender.SunDayToTime, DayOfWeek.Sunday);
            }

            if (calender.MonDay)
            {
                calender.MonDayFromTime = ConvertDayTime(calender.MonDay, calender.MonDayFromTime, DayOfWeek.Monday);
                calender.MonDayToTime = ConvertDayTime(calender.MonDay, calender.MonDayToTime, DayOfWeek.Monday);
            }

            if (calender.Tuesday)
            {
                calender.TuesDayFromTime = ConvertDayTime(calender.Tuesday, calender.TuesDayFromTime, DayOfWeek.Tuesday);
                calender.TuesDayToTime = ConvertDayTime(calender.Tuesday, calender.TuesDayToTime, DayOfWeek.Tuesday);
            }

            if (calender.Wednesday)
            {
                calender.WednesdayFromTime = ConvertDayTime(calender.Wednesday, calender.WednesdayFromTime, DayOfWeek.Wednesday);
                calender.WednesdayToTime = ConvertDayTime(calender.Wednesday, calender.WednesdayToTime, DayOfWeek.Wednesday);
            }

            if (calender.Thursday)
            {
                calender.ThursdayFromTime = ConvertDayTime(calender.Thursday, calender.ThursdayFromTime, DayOfWeek.Thursday);
                calender.ThursdayToTime = ConvertDayTime(calender.Thursday, calender.ThursdayToTime, DayOfWeek.Thursday);
            }

            if (calender.Friday)
            {
                calender.FridayFromTime = ConvertDayTime(calender.Friday, calender.FridayFromTime, DayOfWeek.Friday);
                calender.FridayToTime = ConvertDayTime(calender.Friday, calender.FridayToTime, DayOfWeek.Friday);
            }

            return calender;
        }




        private List<CalenderDayTimeDto> GetTeacherDayTimes(CalenderResponseDto calender)
        {
            var result = new List<CalenderDayTimeDto>();

            void AddDayIfSelected(bool isSelected, string fromTime, string toTime, DayOfWeek day)
            {
                if (!isSelected || string.IsNullOrWhiteSpace(fromTime) || string.IsNullOrWhiteSpace(toTime))
                    return;


                result.Add(new CalenderDayTimeDto
                {
                    Day = day,
                    FromTime = fromTime,
                    ToTime = toTime
                });
            }

            AddDayIfSelected(calender.SaturDay, calender.SaturDayFromTime, calender.SaturDayToTime, DayOfWeek.Saturday);
            AddDayIfSelected(calender.SunDay, calender.SunDayFromTime, calender.SunDayToTime, DayOfWeek.Sunday);
            AddDayIfSelected(calender.MonDay, calender.MonDayFromTime, calender.MonDayToTime, DayOfWeek.Monday);
            AddDayIfSelected(calender.Tuesday, calender.TuesDayFromTime, calender.TuesDayToTime, DayOfWeek.Tuesday);
            AddDayIfSelected(calender.Wednesday, calender.WednesdayFromTime, calender.WednesdayToTime, DayOfWeek.Wednesday);
            AddDayIfSelected(calender.Thursday, calender.ThursdayFromTime, calender.ThursdayToTime, DayOfWeek.Thursday);
            AddDayIfSelected(calender.Friday, calender.FridayFromTime, calender.FridayToTime, DayOfWeek.Friday);

            return result;
        }



        private bool CanShowTimeTable(int id)
        {
            return true;
        }
        #endregion

    }
}
