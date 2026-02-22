using Academy.Model.Dto.Notification;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.SiteSetting;
using Academy.Model.Dto.Teacher;
using Academy.MVC.NotificationManager;
using Academy.Services;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class SessionController : BaseController
    {
        private readonly IServiceWrapper service;

        public SessionController(IServiceWrapper service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> LoadAllSessions()
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;


            var result = await service.SessionService.GetAll(new SessionSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                RequiredStatus = CurrentUser.IsAdmin ? null : $"{SessionStatus.Finished},{SessionStatus.Running}"
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }
        public async Task<IActionResult> SessionReport()
        {
            ViewBag.CurrentUser = CurrentUser;
            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();
            ViewBag.AttendenceStatus = await service.LookupService.GetSessionAttendenceList();
            if (CurrentUser.IsAdmin)
            {
                ViewBag.Teachers = await service.LookupService.GetTeacherList();
                ViewBag.Students = await service.LookupService.GetStudentList();
            }
            if (CurrentUser.IsTeacher)
            {
                ViewBag.Students = await service.LookupService.GetStudentList(CurrentUser.UserContextId);
            }
            return View();
        }
        public async Task<IActionResult> LoadSessionsReports()
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();


            // Custom filters
            var teacherId = Request.Form["teacherId"].FirstOrDefault();
            var studentId = Request.Form["studentId"].FirstOrDefault();
            var attendenceStatusId = Request.Form["attendenceStatusId"].FirstOrDefault();
            var yearId = Request.Form["yearId"].FirstOrDefault();
            var monthId = Request.Form["monthId"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;

            // Get sorting info
            var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
            var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault(); // asc or desc
            string sortColumn = string.Empty;

            if (!string.IsNullOrEmpty(sortColumnIndex))
            {
                // Get the actual column name using the index
                sortColumn = Request.Form[$"columns[{sortColumnIndex}][data]"].FirstOrDefault();
            }


            var result = await service.SessionService.GetAll(new SessionSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : !string.IsNullOrEmpty(studentId) ? int.Parse(studentId.ToString()) : null,
                TeacherId = CurrentUser.IsTeacher ? CurrentUser.UserContextId : !string.IsNullOrEmpty(teacherId) ? int.Parse(teacherId.ToString()) : null,
                YearId = !string.IsNullOrEmpty(yearId) ? int.Parse(yearId.ToString()) : null,
                MonthId = !string.IsNullOrEmpty(monthId) ? int.Parse(monthId.ToString()) : null,
                AttendenceStatusId = !string.IsNullOrEmpty(attendenceStatusId) ? int.Parse(attendenceStatusId.ToString()) : null,
                RequiredStatus = CurrentUser.IsAdmin ? null : $"{SessionStatus.Finished},{SessionStatus.Running}"


            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }
        public async Task<IActionResult> LoadCalenderDetailsSessionsList(int CalenderId)
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();




            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;

            // Get sorting info
            var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
            var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault(); // asc or desc
            string sortColumn = string.Empty;

            if (!string.IsNullOrEmpty(sortColumnIndex))
            {
                // Get the actual column name using the index 
                sortColumn = Request.Form[$"columns[{sortColumnIndex}][data]"].FirstOrDefault();
            }


            var result = await service.SessionService.GetAll(new SessionSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                CalenderId = CalenderId


            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }
        #region session management

        public async Task<IActionResult> ManageSessions(int id, string Type)
        {
            var siteSetting = await service.SiteSettingService.Get();
            var sessionObj = await service.SessionService.GetById(id);
            if (Type == "StartSession")
            {
                if (CanStartSession(siteSetting.Data, sessionObj.Data))
                {

                    var StartSessionDto = new StartSessionDto
                    {
                        Id = sessionObj.Data.Id,
                        StartNote = sessionObj.Data.StartNote
                    };
                    return PartialView("_StartSession", StartSessionDto);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotStartSession") });
                }
            }
            if (Type == "EndSession")
            {
                if (CanEndSession(siteSetting.Data, sessionObj.Data))
                {
                    //var repsone = await service.SessionService.GetById(id);
                    var session = sessionObj.Data;
                    var SessionEndDto = new SessionEndDto
                    {
                        Id = session.Id,
                        HomeWork = session.HomeWork,
                        CurrentSessionEvaluation = session.CurrentSessionEvaluation,
                        OldHomeWorkEvaluation = session.OldHomeWorkEvaluation,
                        SessionDurationForStudent = session.SessionDurationForStudent,
                        SessionDurationForTeacher = session.SessionDurationForTeacher,
                        SessionAttendenceStatus = session.SessionAttendenceStatus,

                        DurationList = await service.LookupService.GetSessionDurationList(),
                        EvaluationsList = await service.LookupService.GetEvaluationList(),
                        AttendenceStatusList = await service.LookupService.GetSessionAttendenceList(SessionAttendenceStatus.Attended.ToString()),

                    };
                    return PartialView("_EndSession", SessionEndDto);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotEndSession") });
                }


            }
            if (Type == "UpdateSessionReport")
            {
                if (CanUpdateSessionReport(siteSetting.Data, sessionObj.Data))
                {
                    //var repsone = await service.SessionService.GetById(id);
                    var session = sessionObj.Data;
                    var SessionEndDto = new SessionUpdateReport
                    {
                        Id = session.Id,
                        HomeWork = session.HomeWork,
                        CurrentSessionEvaluation = session.CurrentSessionEvaluation,
                        OldHomeWorkEvaluation = session.OldHomeWorkEvaluation,
                        SessionDurationForStudent = session.SessionDurationForStudent,
                        SessionDurationForTeacher = session.SessionDurationForTeacher,
                        SessionAttendenceStatus = session.SessionAttendenceStatus,
                        InvoiceTypeForTeacher = session.InvoiceTypeForTeacher,
                        InvoiceTypeForStudent = session.InvoiceTypeForStudent,
                        DurationList = await service.LookupService.GetSessionDurationList(),
                        EvaluationsList = await service.LookupService.GetEvaluationList(),
                        AttendenceStatusList = await service.LookupService.GetSessionAttendenceList(SessionAttendenceStatus.AttendenceStatusForUpdateHomeWork),
                        SessionInvoiceTypeList = await service.LookupService.GetInvoiceTypeList()
                    };
                    var attachemts = await service.SessionService.GetAttachmentBySessionId(id);
                    if (attachemts.HasData())
                    {
                        SessionEndDto.OldAttachments = attachemts.Data;
                    }
                    return PartialView("_UpdateSessionReport", SessionEndDto);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotUpdateSessionReport") });
                }


            }
            if (Type == "RescheduleSession")
            {
                var session = sessionObj;
                if (CanReschedule(siteSetting.Data, sessionObj.Data))
                {
                    var SessionRescheduleDto = new SessionRescheduleDto
                    {
                        Id = session.Id,
                        NewDate = session.Data.Date,
                        CreationNote = session.Data.CreationNote,
                        NewTime = string.Empty
                    };
                    return PartialView("_RescheduleSession", SessionRescheduleDto);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotRescheduleSession") });
                }

            }
            if (Type == "DeleteSession")
            {
                if (CanDeleteSession(siteSetting.Data, sessionObj.Data))
                {
                    var session = sessionObj;
                    return PartialView("_DeleteSession", new SessionDeleteDto
                    {
                        Id = session.Data.Id
                    });
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotDeleteSession") });
                }

            }
            if (Type == "SendNotification")
            {
                if (CanSendNotification(siteSetting.Data, sessionObj.Data))
                {
                    var session = sessionObj;
                    return PartialView("_SendNotification", session.Data.Id);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CanNotSendNotification") });
                }

            }
            if (Type == "ViewDetails")
            {
                var session = await service.SessionService.FindById(id);
                var attachemts = await service.SessionService.GetAttachmentBySessionId(id);
                if (attachemts.HasData())
                {
                    session.Data.Attachments = attachemts.Data;
                }
                return PartialView("_ViewDetails", session.Data);
            }
            if (Type == "CloseSession")
            {
                if (CanCloseSession(siteSetting.Data, sessionObj.Data))
                {
                    var session = sessionObj;
                    var sessioncloseDto = new SessionCloseDto
                    {
                        Id = session.Data.Id,
                        HomeWork = session.Data.HomeWork,
                        AttendenceStatusList = await service.LookupService.GetSessionAttendenceList(SessionAttendenceStatus.AttendenceStatusForCloseSession),
                    };
                    return PartialView("_CloseSession", sessioncloseDto);
                }
                else
                {
                    return Json(new { success = false, message = localizer.GetLocalizedString("CannotCloseSession") });
                }
            }

            else
            {
                return View();
            }

        }

        private bool CanStartSession(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }

        private bool CanSendNotification(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }
        private bool CanUpdateSessionReport(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }

        private bool CanDeleteSession(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }

        private bool CanCloseSession(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }

        private bool CanReschedule(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }

        private bool CanEndSession(SiteSettingDto? siteSetting, SessionDto? session)
        {
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> StartSession(StartSessionDto dto)
        {
            var session = await service.SessionService.GetById(dto.Id);
            var sessionLink = session.Data.SessionLink;
            session.Data.StartNote = dto.StartNote;
            session.Data.Status = SessionStatus.Running;

            await service.SessionService.Update(session.Data);
            return Json(new { success = true, sessionLink = sessionLink });

        }

        [HttpPost]
        public async Task<IActionResult> EndSession(SessionEndDto dto)
        {
            // 1️⃣ Call your main service logic
            var endSessionResult = await service.SessionService.EndSession(dto);

            if (!endSessionResult.Success)
                return Json(new { success = false, message = endSessionResult.Message });

            //UploadSessionAttachmentsInBackground(dto.Id, dto.Attachments);
            //SendSessionReportInBackground(dto.Id);
            _ = ProcessSessionAttachmentsAndReportInBackground(dto.Id, dto.Attachments);



            return Json(new { success = true, message = localizer.GetLocalizedString("EndSessionSuccessfully") });
        }

        protected Task ProcessSessionAttachmentsAndReportInBackground(int sessionId, IEnumerable<IFormFile> attachments)
        {
            // ✅ Copy attachments to memory immediately while the request is still active
            var attachmentsCopy = new List<(string FileName, string ContentType, byte[] Data)>();
            if (attachments != null && attachments.Any())
            {
                foreach (var file in attachments.Where(f => f.Length > 0))
                {
                    using var ms = new MemoryStream();
                    file.CopyTo(ms);
                    attachmentsCopy.Add((file.FileName, file.ContentType, ms.ToArray()));
                }
            }


            return Task.Run(async () =>
            {
                try
                {
                    // 1️⃣ ارفع الملفات أولاً
                    await UploadSessionAttachmentsInBackground(sessionId, attachmentsCopy);

                    // 2️⃣ بعد اكتمال الرفع، أرسل التقرير
                    await SendSessionReportInBackground(sessionId);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error in background operation: {ex.Message}");
                }
            });
        }


        protected void UploadSessionAttachmentsInBackground1(int sessionId, IEnumerable<IFormFile> attachments)
        {
            if (attachments == null || !attachments.Any())
                return;

            // Copy attachments to memory so they survive past request
            var attachmentsCopy = attachments
                .Where(a => a.Length > 0)
                .Select(a =>
                {
                    using var ms = new MemoryStream();
                    a.CopyTo(ms); // copy file data
                    return new
                    {
                        FileName = a.FileName,
                        ContentType = a.ContentType,
                        Data = ms.ToArray() // store as byte[]
                    };
                })
                .ToList();


            _ = Task.Run(async () =>
            {
                try
                {
                    // Create a new DI scope
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var s3Service = scope.ServiceProvider.GetRequiredService<S3Service>();

                    foreach (var attachment in attachmentsCopy)
                    {
                        // Generate unique file name
                        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(attachment.FileName)}";

                        // Build S3 path
                        string s3Folder = $"SessionAttachment/{sessionId}";
                        string s3Key = $"{s3Folder}/{uniqueFileName}";

                        // Upload using memory stream
                        using var stream = new MemoryStream(attachment.Data);
                        var fileUrl = await s3Service.UploadFileAsync(stream, s3Key, attachment.ContentType);

                        // Save metadata
                        await service.SessionService.InsertAttachment(new Academy.Models.Models.SessionAttachment
                        {
                            SessionId = sessionId,
                            FileName = attachment.FileName,
                            FileLink = s3Key
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error uploading session attachments: {ex.Message}");
                }
            });
        }

        protected Task UploadSessionAttachmentsInBackground(int sessionId, List<(string FileName, string ContentType, byte[] Data)> attachmentsCopy)
        {
            if (attachmentsCopy == null || !attachmentsCopy.Any())
                return Task.CompletedTask;



            return Task.Run(async () =>
            {
                try
                {
                    // Create a new DI scope
                    using var scope = _scopeFactory.CreateScope();
                    var service = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var s3Service = scope.ServiceProvider.GetRequiredService<S3Service>();

                    foreach (var attachment in attachmentsCopy)
                    {
                        // Generate unique file name
                        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(attachment.FileName)}";

                        // Build S3 path
                        string s3Folder = $"SessionAttachment/{sessionId}";
                        string s3Key = $"{s3Folder}/{uniqueFileName}";

                        // Upload using memory stream
                        using var stream = new MemoryStream(attachment.Data);
                        var fileUrl = await s3Service.UploadFileAsync(stream, s3Key, attachment.ContentType);

                        // Save metadata
                        await service.SessionService.InsertAttachment(new Academy.Models.Models.SessionAttachment
                        {
                            SessionId = sessionId,
                            FileName = attachment.FileName,
                            FileLink = s3Key
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error uploading session attachments: {ex.Message}");
                }
            });
        }



        [HttpPost]
        public async Task<IActionResult> UpdateSessionReport(SessionUpdateReport dto)
        {
            var ensSessionResult = await service.SessionService.UpdateSessionReport(dto);
            if (ensSessionResult.Success)
            {
                // 📤 Save new attachments
                if (dto.Attachments != null && dto.Attachments.Any())
                {
                    var baseFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Documents", "SessionAttachment", dto.Id.ToString());
                    Directory.CreateDirectory(baseFolder);

                    foreach (var file in dto.Attachments)
                    {
                        var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                        var path = Path.Combine(baseFolder, fileName);

                        using (var stream = new FileStream(path, FileMode.Create))
                            await file.CopyToAsync(stream);

                        var link = $"/Documents/SessionAttachment/{dto.Id}/{fileName}";

                        await service.SessionService.InsertAttachment(new Academy.Models.Models.SessionAttachment
                        {
                            SessionId = dto.Id,
                            FileName = file.FileName,
                            FileLink = link
                        });
                    }
                }

                if (dto.SendNotification)
                {
                    SendSessionReportInBackground(dto.Id);
                }

                return Json(new { success = true, message = localizer.GetLocalizedString("EndSessionSuccessfully") });
            }
            else
            {
                return Json(new { success = false, message = ensSessionResult.Message });
            }


        }

        [HttpPost]
        public async Task<IActionResult> DeleteAttachment(int id)
        {
            try
            {
                // 1️⃣ Get attachment details from database
                var attachmentResponse = await service.SessionService.GetAttachmentByAttachmentId(id);
                if (!attachmentResponse.Success || attachmentResponse.Data == null)
                    return Json(new { success = false, message = localizer.GetLocalizedString("AttachmentNotFound") });

                var attachment = attachmentResponse.Data;

                // 2️⃣ Delete file from S3 if it exists
                if (!string.IsNullOrEmpty(attachment.FileLink))
                {
                    try
                    {
                        // Extract the S3 key from the file link
                        // Example FileLink: https://bucket-name.s3.amazonaws.com/SessionAttachment/13/filename.pdf
                        var s3Key = new Uri(attachment.FileLink).AbsolutePath.TrimStart('/');

                        await S3Service.DeleteFileAsync(attachment.FileLink);
                    }
                    catch (Exception ex)
                    {
                        // Log the error but continue to delete DB record
                        Console.WriteLine($"Error deleting file from S3: {ex.Message}");
                    }
                }

                // 3️⃣ Delete attachment record from database
                var deleteResult = await service.SessionService.DeleteAttachment(id);
                if (!deleteResult.Success)
                    return Json(new { success = false, message = deleteResult.Message });

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Handle any unexpected errors
                return Json(new { success = false, message = ex.Message });
            }
        }





        [HttpPost]
        public async Task<IActionResult> RescheduleSession(SessionRescheduleDto dto)
        {
            return Json(new
            {
                success = false,
                message = localizer.GetLocalizedString("FailedToEndSession"),
                okCallback = "refreshData",
                closeCallback = "refreshData"
            });
        }

        [HttpPost]
        public async Task<IActionResult> CloseSession(SessionCloseDto dto)
        {
            var closeSessionResult = await service.SessionService.CloseSession(dto);
            if (closeSessionResult.Success)
            {
                if (dto.SendNotification)
                {
                    SendSessionReportInBackground(dto.Id);
                }

                return Json(new { success = true, message = localizer.GetLocalizedString("ClosedSessionSuccessfully") });
            }
            else
            {
                return Json(new { success = false, message = closeSessionResult.Message });
            }

        }

        [HttpPost]
        public async Task<IActionResult> DeleteSession(SessionDeleteDto dto)
        {
            var session = await service.SessionService.GetById(dto.Id);
            await service.SessionService.Delete(dto.Id);
            return Json(new { success = true, message = localizer.GetLocalizedString("session Deleted successfuly") });

        }

        [HttpPost]
        public async Task<IActionResult> SendNotification(int Id)
        {
            var session = await service.SessionService.GetById(Id);
            session.Data.IsStudentNotified = true;
            session.Data.IsTeacherNotified = true;

            var updateResut = await service.SessionService.Update(session.Data);
            if (updateResut.Success)
            {
                SendSessionReminderInBackground(Id);

                return Json(new { success = true, message = localizer.GetLocalizedString("session Deleted successfuly") });
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("failedToSendNotification") });
            }


        }

        [HttpGet]
        public async Task<IActionResult> DownloadAttachment(int Id)
        {
            try
            {
                // 1️⃣ Retrieve attachment metadata from database
                var attachment = await service.SessionService.GetAttachmentByAttachmentId(Id);
                if (attachment == null)
                {
                    TempData["Error"] = localizer.GetLocalizedString("AttachmentNotFound");
                    return RedirectToAction("Index");
                }

                // 2️⃣ Use the relative path as S3 key
                var key = attachment.Data.FileLink; // e.g., "SessionAttachment/13/781a75fb-...pdf"

                // 3️⃣ Download file from S3
                var stream = await S3Service.DownloadFileAsync(key);
                stream.Position = 0;

                // 4️⃣ Return file as download
                return File(stream, "application/octet-stream", attachment.Data.FileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = localizer.GetLocalizedString("ErrorDownloadingAttachment") + ex.Message;
                return RedirectToAction("Index");
            }
        }




        protected void SendSessionReminderInBackground(int sessionId)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedService = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();

                    var sessionResponse = await scopedService.SessionService.FindById(sessionId);
                    if (!sessionResponse.Success || sessionResponse.Data == null) return;

                    var student = await scopedService.StudentService.FindById(sessionResponse.Data.StudentId);
                    var teacher = await scopedService.TeacherService.FindById(sessionResponse.Data.TeacherId);


                    if (student?.Data == null || teacher?.Data == null) return;

                    // Send to student
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.SessionReminder,
                        RecipientUserId = student.Data.Email,
                        RecipientUserPhone = student.Data.Phone,
                        TemplateName = EmailMessageTemplate.SessionReminderForStudent
                    }, sessionResponse.Data.ToSessionReminder(student.Data.Language)
                     , sessionResponse.Data.ToSessionReminderWhatsApp(student.Data.Language)
                     , student.Data.Language);

                    // Send to teacher
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.SessionReminder,
                        RecipientUserId = teacher.Data.Email,
                        RecipientUserPhone = teacher.Data.Phone,
                        TemplateName = EmailMessageTemplate.SessionReminderForStudent
                    }, sessionResponse.Data.ToSessionReminder(teacher.Data.Language, false)
                     , sessionResponse.Data.ToSessionReminderWhatsApp(student.Data.Language, false)
                     , teacher.Data.Language);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending session reminder: {ex.Message}");
                }
            });
        }


        protected Task SendSessionReportInBackground(int sessionId)
        {
            return Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var scopedService = scope.ServiceProvider.GetRequiredService<IServiceWrapper>();
                    var notificationManager = scope.ServiceProvider.GetRequiredService<INotificationManager>();

                    var sessionResponse = await scopedService.SessionService.FindById(sessionId);
                    if (!sessionResponse.Success || sessionResponse.Data == null) return;

                    var student = await scopedService.StudentService.FindById(sessionResponse.Data.StudentId);
                    var teacher = await scopedService.TeacherService.FindById(sessionResponse.Data.TeacherId);
                    var sessionAttchments = await service.SessionService.GetAttachmentBySessionId(sessionId);
                    if (sessionAttchments.Success && sessionAttchments.Data != null && sessionAttchments.Data.Any())
                    {
                        sessionResponse.Data.Attachments = sessionAttchments.Data;
                    }

                    if (student?.Data == null || teacher?.Data == null) return;

                    // Send to student
                    await notificationManager.SendAsync(new NotificationDto
                    {
                        Title = EmailMessageTitle.SessionReport,
                        RecipientUserId = student.Data.Email,
                        RecipientUserPhone = student.Data.Phone,
                        TemplateName = EmailMessageTemplate.SessionReportForStudent
                    }
                    , sessionResponse.Data.ToSessionReport(student.Data.Language)
                    , sessionResponse.Data.ToSessionReportWhatsApp(student.Data.Language)
                    , student.Data.Language);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending session reminder: {ex.Message}");
                }
            });
        }

        #endregion



        public async Task<IActionResult> LoadSessionsTimeLine(int subledgerId, DateTime? date, string fromView, string dir = "today")
        {
            var searchDto = new SessionSearchDto
            {
                PageSize = -1,
                SessionDate = date.HasValue ? date : DateTime.Now,
                RequiredStatus = $"{SessionStatus.NotStarted},{SessionStatus.Running}",
                NavigationDirection = dir
            };
            if (fromView == "teacherCalenderView" || string.IsNullOrEmpty(fromView))
            {
                searchDto.TeacherId = subledgerId;
            }
            if (fromView == "studentCalenderView")
            {
                searchDto.StudentId = subledgerId;
            }

            var sessions = await service.SessionService.GetAll(searchDto);
            if (sessions.HasData())
            {
                ViewBag.CurrentSelectedDate = (fromView == "teacherCalenderView" || string.IsNullOrEmpty(fromView)) ? sessions.Data[0].Date.Date.ToString("dd MMM yyyy") : sessions.Data[0].DateStudent.Value.Date.ToString("dd MMM yyyy");
                ViewBag.CurrentDateValue = (fromView == "teacherCalenderView" || string.IsNullOrEmpty(fromView)) ? sessions.Data[0].Date.Date.ToString("yyyy-MM-dd") : sessions.Data[0].DateStudent.Value.Date.ToString("yyyy-MM-dd");
            }
            else
            {
                DateTime selectedDate;

                if (dir == "next")
                {
                    selectedDate = (date ?? DateTime.Now).AddDays(1);
                }
                else if (dir == "previous")
                {
                    selectedDate = (date ?? DateTime.Now).AddDays(-1);
                }
                else // today or default
                {
                    selectedDate = date ?? DateTime.Now;
                }

                ViewBag.CurrentSelectedDate = selectedDate.ToString("dd MMM yyyy");
                ViewBag.CurrentDateValue = selectedDate.ToString("yyyy-MM-dd");
            }
            // your logic
            return PartialView("_Timeline", sessions.Data);
        }

        public async Task<IActionResult> LoadSessionsCalender(int? subledgerId, string fromView, DateTime? start, DateTime? end)
        {
            var searchDto = new SessionSearchDto
            {
                PageSize = -1
            };
            if (fromView == "teacherCalenderView" || string.IsNullOrEmpty(fromView))
            {
                searchDto.TeacherId = subledgerId;
                if (start != null && start != DateTime.MinValue)
                {
                    searchDto.Date = start;
                }
                if (end != null && end != DateTime.MinValue)
                {
                    searchDto.ToDate = end;
                }

            }
            if (fromView == "studentCalenderView")
            {
                searchDto.StudentId = subledgerId;
                if (start != null && start != DateTime.MinValue)
                {
                    searchDto.DateStudent = start;
                }
                if (end != null && end != DateTime.MinValue)
                {
                    searchDto.ToDateStudent = end;
                }
            }

            var sessions = await service.SessionService.GetAll(searchDto);

            bool isAdminOrTeacher = string.IsNullOrEmpty(fromView) ? CurrentUser.IsAdmin || CurrentUser.IsTeacher :
                fromView == "teacherCalenderView" ? true : fromView == "studentCalenderView" ? false : true;


            var events = sessions.Data.Select(s => new
            {
                title = $"{s.CourseName} ({s.SessionDurationInMinutes})",
                start = (isAdminOrTeacher
                            ? s.Date
                            : s.DateStudent)?.ToString("yyyy-MM-ddTHH:mm:ss"),
                end = (isAdminOrTeacher
                            ? s.ToDate
                            : s.ToDateStudent)?.ToString("yyyy-MM-ddTHH:mm:ss"),
                allDay = false,
                id = s.Id.ToString(),
                type = "session",
                color = (string)null
            }).ToList();

            if (fromView == "teacherCalenderView")
            {
                var unAvailableSlotsForTeacher = await service.TeacherService.GetUnavailableSlots(subledgerId ?? 0);
                if (unAvailableSlotsForTeacher.Success && unAvailableSlotsForTeacher.Data != null)
                {
                    var unavailableEvents = unAvailableSlotsForTeacher.Data.Select(slot => new
                    {
                        title = "Unavailable",
                        start = slot.Start.ToString("yyyy-MM-ddTHH:mm:ss"),
                        end = slot.End.ToString("yyyy-MM-ddTHH:mm:ss"),
                        allDay = false,
                        id = $"unavailable-{slot.Id}",
                        type = "unavailable",
                        color = "red"
                    });
                    events.AddRange(unavailableEvents);
                }
            }
            return Json(events);
        }




        #region export functions
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            var reportDetails = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = -1
            });
            return await ExportViewToPdfAsync(reportDetails.Data.ToList(), "SessionReportTemplate.cshtml", $"teacherReport{DateTime.Now.ToString("yyy-MM-dd")}");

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

    }
}
