using Academy.Model.Dto.Family;
using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Model.Dto.Student;
using Academy.MVC.NotificationManager;
using Academy.Services;
using Academy.Shared.Constant;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class FamilyController : BaseController
    {
        private readonly IServiceWrapper service;

        public INotificationManager NotificationManager { get; }

        public FamilyController(IServiceWrapper service, INotificationManager notificationManager)
        {
            this.service = service;
            NotificationManager = notificationManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> LoadAllFamilies()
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

            var result = await service.FamilyService.GetAll(new FamilySearchDto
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
            var model = new FamilyDto
            {
                LanguageList = await service.LookupService.GetLanguageList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(FamilyDto dto)
        {
            dto.LanguageList = await service.LookupService.GetLanguageList();
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.FamilyService.Insert(dto);
            if (result.Success)
            {
                string LoginLink = Url.Action("Login", "Account", null, Request.Scheme);

                // Send to family
                await NotificationManager.SendAsync(new NotificationDto
                {
                    Title = EmailMessageTitle.NewUserCreated,
                    RecipientUserId = $"{dto.Email},{dto.SecondEmail},{dto.ThirdEmail}",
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
                return RedirectToAction("Profile", "Family", new { id = dto.Id });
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
            var result = await service.FamilyService.GetById(Id);
            result.Data.LanguageList = await service.LookupService.GetLanguageList();
            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(FamilyDto dto)
        {
            dto.LanguageList = await service.LookupService.GetLanguageList();
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.FamilyService.Update(dto);
            if (!result.Success)
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
            return RedirectToAction("Profile", "Family", new { id = dto.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Profile(int Id)
        {
            var model = new FamilyProfileViewModel();
            var familyDetails = await service.FamilyService.FindById(Id);
            model.FamilyDetails = familyDetails.Success && familyDetails.Data != null ? familyDetails.Data : new FamilyResponseDto();

            // Get students under this family
            var studentsResult = await service.StudentService.GetAll(new StudentSearchDto { FamilyId = Id, PageSize = -1 });
            model.Students = studentsResult.Success ? studentsResult.Data : new List<StudentResponseDto>();


            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();
            ViewBag.AttendenceStatus = await service.LookupService.GetSessionAttendenceList();
            ViewBag.Teachers = await service.LookupService.GetTeacherList();
            ViewBag.Students = await service.LookupService.GetStudentList();
            ViewBag.InvoiceStatus = await service.LookupService.GetInvoiceStatusList();
            return View(model);
        }

        #region family activation and deactivation

        public async Task<IActionResult> ActivateDeActivateFamily(int id)
        {
            var family = await service.FamilyService.GetById(id);
            if (!family.Success || family.Data == null)
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("FamilyNotFound") });
            }

            var canDoAction = await CanDoAction(id, !family.Data.IsActive);
            if (canDoAction)
            {
                return PartialView("_ActivateDeActivateFamily", id);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("ThereIsAnActiveFamily") });
            }
        }

        private async Task<bool> CanDoAction(int id, bool newStatus)
        {
            if (!newStatus)
            {
                // Add logic if needed, similar to student
            }
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> DOActivateDeActivateFamily(int id)
        {
            var family = await service.FamilyService.GetById(id);
            family.Data.IsActive = !family.Data.IsActive;
            await service.FamilyService.Update(family.Data);
            return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });
        }

        #endregion

        #region export functions
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            var reportDetails = await service.FamilyService.GetAll(new FamilySearchDto
            {
                PageSize = -1
            });
            return await ExportViewToPdfAsync(reportDetails.Data.ToList(), "FamilyReportTemplate.cshtml", $"FamilyReport{DateTime.Now.ToString("yyy-MM-dd")}");
        }

        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var reportDetails = await service.FamilyService.GetAll(new FamilySearchDto
            {
                PageSize = -1
            });
            return ExportToExcel(reportDetails.Data, "FamilyReportTemplate",
               (ws, row, f) =>
               {
                   ws.Cell(row, 1).Value = f.FullName;
                   ws.Cell(row, 2).Value = f.Email;
                   ws.Cell(row, 3).Value = f.Phone;
                   ws.Cell(row, 4).Value = f.Language;
                   ws.Cell(row, 5).Value = f.IsActive == true ? "Active" : "Inactive";
                   ws.Cell(row, 6).Value = f.ReciveWhatsAppMessages == true ? "Yes" : "No";
               });
        }

        #endregion
    }
}