using Academy.Model.Dto.Calender;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Model.Dto.Salary;
using Academy.Model.Dto.Session;
using Academy.Model.Dto.Teacher;
using Academy.Services;
using Academy.Shared.Constant;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class TeacherController : BaseController
    {
        private readonly IServiceWrapper service;

        public TeacherController(IServiceWrapper service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> LoadAllTeachers()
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


            var result = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue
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
            var model = new TeacherDto
            {
                CityList = await service.LookupService.GetCityList(),
                CurrencyList = await service.LookupService.GetCurrencyList(),
                LanguageList = await service.LookupService.GetLanguageList()
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Create(TeacherDto dto)
        {
            dto.CityList = await service.LookupService.GetCityList();
            dto.CurrencyList = await service.LookupService.GetCurrencyList();
            dto.LanguageList = await service.LookupService.GetLanguageList();

            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.TeacherService.Insert(dto);
            if (result.Success)
            {
                string LoginLink = Url.Action("Login", "Account", null, Request.Scheme);
                // Send to student
                await NotificationManager.SendAsync(new NotificationDto
                {
                    Title = EmailMessageTitle.NewUserCreated,
                    RecipientUserId = $"{dto.Email},{dto.Email}",
                    RecipientUserPhone = $"{dto.Phone},{dto.AnotherPhone}",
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
                }, dto.Language == 1 ? Shared.Constant.Languages.Arabic : Shared.Constant.Languages.English);

                return RedirectToAction(nameof(Index));
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }



        }
        public async Task<IActionResult> Update(int Id)
        {
            var result = await service.TeacherService.GetById(Id);
            result.Data.CityList = await service.LookupService.GetCityList();
            result.Data.CurrencyList = await service.LookupService.GetCurrencyList();
            result.Data.LanguageList = await service.LookupService.GetLanguageList();
            return View(result.Data);
        }
        [HttpPost]
        public async Task<IActionResult> Update(TeacherDto dto)
        {
            dto.CityList = await service.LookupService.GetCityList();
            dto.CurrencyList = await service.LookupService.GetCurrencyList();
            dto.LanguageList = await service.LookupService.GetLanguageList();
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.TeacherService.Update(dto);
            if (result.Success)
                return RedirectToAction(nameof(Index));
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
        }



        [HttpGet]
        public async Task<IActionResult> Profile(int Id)
        {
            var model = new TeacherProfileViewModel();
            var teacherDetails = await service.TeacherService.FindById(Id);
            model.TeacherDetails = teacherDetails.Success && teacherDetails.Data != null ? teacherDetails.Data : new TeacherResponseDto();

            var calenderList = await service.CalenderService.GetAll(new Model.Dto.Calender.CalenderSearchDto
            {
                PageSize = -1,
                TeacherId = Id
            });
            model.CalendersList = calenderList.Data.OrderByDescending(x => x.CreatedDate).ToList() ?? new List<Model.Dto.Calender.CalenderResponseDto>();

            var Invoices = await service.SalaryService.GetAll(new SalarySearchDto
            {
                PageSize = -1,
                SubledgerId = Id,

            });
            model.Invoices = Invoices.Data;

            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();
            ViewBag.AttendenceStatus = await service.LookupService.GetSessionAttendenceList();
            ViewBag.Teachers = await service.LookupService.GetTeacherList();
            ViewBag.Students = await service.LookupService.GetStudentList();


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
                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : !string.IsNullOrEmpty(studentId) ? int.Parse(studentId.ToString()) : null,
                TeacherId = int.Parse(teacherId),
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


        public async Task<IActionResult> TeacherCalender()
        {
            var list = await service.LookupService.GetTeacherList();
            ViewBag.CurrentSelectedDate = DateTime.Now.ToString("dd MMM yyyy");
            return View(list);
        }



        #region teacher activation and deactivation

        public async Task<IActionResult> ActivateDeActivateTeacher(int id)
        {
            var teacher = await service.TeacherService.GetById(id);
            if (!teacher.Success || teacher.Data == null)
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("TeacherNotFound") });
            }

            var canDoAction = await CanDoAction(id, !teacher.Data.IsActive);
            if (canDoAction)
            {
                return PartialView("_ActivateDeActivateTeacher", id);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("ThereISAnActiveCalenderForThisTeacher") });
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
        public async Task<IActionResult> DOActivateDeActivateTeacher(int id)
        {
            var teacehr = await service.TeacherService.GetById(id);
            teacehr.Data.IsActive = !teacehr.Data.IsActive;
            await service.TeacherService.Update(teacehr.Data);
            return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });

        }


        #endregion

        #region set unavailable slots

        public IActionResult GetSelectedSlotsPartial(int subledgerId, string start, string end)
        {
            return PartialView("_UnAvailableSlots", new UnavailableSlotDto
            {
                TeacherId = subledgerId,
                Start = DateTime.Parse(start),
                End = DateTime.Parse(end)
            });
        }



        [HttpPost]
        public async Task<IActionResult> UnavailableSlotForm(UnavailableSlotDto dto)
        {
            var ensSessionResult = await service.TeacherService.InsertUnAvailableSlot(dto);
            if (ensSessionResult.Success)
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfuly") });
            }
            else
            {
                return Json(new { success = false, message = ensSessionResult.Message });
            }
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





    }
}
