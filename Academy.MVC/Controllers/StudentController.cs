using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.Student;
using Academy.MVC.NotificationManager;
using Academy.Services;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class StudentController : BaseController
    {
        private readonly IServiceWrapper service;

        public INotificationManager NotificationManager { get; }

        public StudentController(IServiceWrapper service, INotificationManager notificationManager)
        {
            this.service = service;
            NotificationManager = notificationManager;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> LoadAllStudents()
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


            var result = await service.StudentService.GetAll(new StudentSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                TeacherId = CurrentUser.IsAdmin ? null : CurrentUser.UserContextId
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }

        public async Task<IActionResult> Create()
        {
            var model = new StudentDto
            {
                CityList = await service.LookupService.GetCityList(),
                CurrencyList = await service.LookupService.GetCurrencyList(),
                LanguageList = await service.LookupService.GetLanguageList(),
                FamilyList = await service.LookupService.GetFamilyList()
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(StudentDto dto)
        {
            dto.CityList = await service.LookupService.GetCityList();
            dto.CurrencyList = await service.LookupService.GetCurrencyList();
            dto.LanguageList = await service.LookupService.GetLanguageList();
            dto.FamilyList = await service.LookupService.GetFamilyList();
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.StudentService.Insert(dto);
            if (result.Success)
            {
                string LoginLink = Url.Action("Login", "Account", null, Request.Scheme);

                // Send to student
                await NotificationManager.SendAsync(new NotificationDto
                {
                    Title = EmailMessageTitle.NewUserCreated,
                    RecipientUserId = $"{dto.Email},{dto.SecondEmail}",
                    RecipientUserPhone = $"{dto.Phone},{dto.SecondPhone}",
                    TemplateName = EmailMessageTemplate.NewUserCreated
                }, new NewUserCreated
                {
                    Fullname = dto.FullName,
                    UserEmail = dto.Email,
                    UserName = dto.Email,
                    Password = DefaultUserData.Password,
                    LoginLink = LoginLink
                }, new NewUserCreatedWhatsApp
                {
                    Fullname = dto.FullName,
                    UserEmail = dto.Email,
                    UserName = dto.Email,
                    Password = DefaultUserData.Password,
                    LoginLink = LoginLink
                }, dto.Language == 1 ? Languages.Arabic : Languages.English);
                return RedirectToAction("Profile", "Student", new { id = dto.Id });
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View();
            }

        }
        public async Task<IActionResult> Update(int Id)
        {
            var result = await service.StudentService.GetById(Id);
            result.Data.CityList = await service.LookupService.GetCityList();
            result.Data.CurrencyList = await service.LookupService.GetCurrencyList();
            result.Data.LanguageList = await service.LookupService.GetLanguageList();
            result.Data.FamilyList = await service.LookupService.GetFamilyList();
            return View(result.Data);
        }
        [HttpPost]
        public async Task<IActionResult> Update(StudentDto dto)
        {
            dto.CityList = await service.LookupService.GetCityList();
            dto.CurrencyList = await service.LookupService.GetCurrencyList();
            dto.LanguageList = await service.LookupService.GetLanguageList();
            dto.FamilyList = await service.LookupService.GetFamilyList();
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.StudentService.Update(dto);
            if (!result.Success)
            {

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
            return RedirectToAction("Profile", "Student", new { id = dto.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Profile(int Id)
        {
            var model = new StudentProfileViewModel();
            var studentDetails = await service.StudentService.FindById(Id);
            model.StudentDetails = studentDetails.Success && studentDetails.Data != null ? studentDetails.Data : new StudentResponseDto();

            var calenderList = await service.CalenderService.GetAll(new CalenderSearchDto
            {
                PageSize = -1,
                StudentId = Id
            });
            model.CalendersList = calenderList.Success && calenderList.Data != null ? calenderList.Data : new List<CalenderResponseDto>();




            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();
            ViewBag.AttendenceStatus = await service.LookupService.GetSessionAttendenceList();
            ViewBag.Teachers = await service.LookupService.GetTeacherList();
            ViewBag.Students = await service.LookupService.GetStudentList();
            ViewBag.InvoiceStatus = await service.LookupService.GetInvoiceStatusList();
            return View(model);
        }

        public async Task<IActionResult> LoadProfileSessions()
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
                StudentId = int.Parse(studentId),
                YearId = !string.IsNullOrEmpty(yearId) ? int.Parse(yearId.ToString()) : null,
                MonthId = !string.IsNullOrEmpty(monthId) ? int.Parse(monthId.ToString()) : null,
                AttendenceStatusId = !string.IsNullOrEmpty(attendenceStatusId) ? int.Parse(attendenceStatusId.ToString()) : null


            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }

        public async Task<IActionResult> StudentCalender()
        {
            var list = await service.LookupService.GetStudentList();
            ViewBag.CurrentSelectedDate = DateTime.Now.ToString("dd MMM yyyy");
            return View(list);
        }




        #region student activation and deactivation

        public async Task<IActionResult> ActivateDeActivateStudent(int id)
        {
            var student = await service.StudentService.GetById(id);
            if (!student.Success || student.Data == null)
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("StudentNotFound") });
            }

            var canDoAction = await CanDoAction(id, !student.Data.IsActive);
            if (canDoAction)
            {
                return PartialView("_ActivateDeActivateStudent", id);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("ThereISAnActiveCalenderForThisStudent") });
            }

        }

        private async Task<bool> CanDoAction(int id, bool newStatus)
        {
            if (!newStatus)
            {
                var calenders = await service.CalenderService.GetAll(new CalenderSearchDto
                {
                    StudentId = id,
                    IsDeleted = false
                });
                if (calenders.HasData())
                {
                    return false;
                }
            }
            return true;
        }


        [HttpPost]
        public async Task<IActionResult> DOActivateDeActivateStudent(int id)
        {
            var student = await service.StudentService.GetById(id);
            student.Data.IsActive = !student.Data.IsActive;
            await service.StudentService.Update(student.Data);
            return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });

        }


        #endregion
        #region export functions
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            var reportDetails = await service.StudentService.GetAll(new StudentSearchDto
            {
                PageSize = -1
            });
            return await ExportViewToPdfAsync(reportDetails.Data.ToList(), "StudentReportTemplate.cshtml", $"StudentReport{DateTime.Now.ToString("yyy-MM-dd")}");

        }

        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var reportDetails = await service.StudentService.GetAll(new StudentSearchDto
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
                   ws.Cell(row, 5).Value = s.StudentHourAmount;
                   ws.Cell(row, 6).Value = s.CityName;
                   ws.Cell(row, 7).Value = s.Timezone;
                   ws.Cell(row, 8).Value = s.CurrencyName;
                   ws.Cell(row, 9).Value = s.Language;
                   ws.Cell(row, 10).Value = s.IsActive == true ? "Active" : "Inactive";
                   ws.Cell(row, 11).Value = s.ReciveWhatsAppMessages == true ? "Yes" : "No";
               });
        }

        #endregion


        #region Balance
        public async Task<IActionResult> ModifyBalance(int id)
        {
            var balance = await service.StudentService.GetCurrentBalance(id);
            var balanceData = balance.Data != null ? balance.Data : new StudentBalance { StudentId = id };

            var canModifyBalance = await CanModifyBalance(id);
            if (canModifyBalance)
            {
                return PartialView("_Balance", balanceData);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("cannotmodifystudentbalance") });
            }

        }

        private async Task<bool> CanModifyBalance(int id)
        {

            return true;
        }


        [HttpPost]
        public async Task<IActionResult> DoModifyBalance(StudentBalance studentBalance)
        {
            var result = await service.StudentService.ModifyBalance(studentBalance);
            if (!result.Success)
                return Json(new { success = true, message = localizer.GetLocalizedString("failedtomodifystudentbalance") });
            else
                return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });

        }

        #endregion


    }
}
