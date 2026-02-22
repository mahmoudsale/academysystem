using Academy.Model.Dto.MonthlyAchievement;
using Academy.Model.Dto.Teacher;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class MonthlyAchivementController : BaseController
    {
        private readonly IServiceWrapper service;

        public MonthlyAchivementController(IServiceWrapper service)
        {
            this.service = service;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.CurrentUser = CurrentUser;

            if (CurrentUser.IsAdmin)
            {
                ViewBag.Teachers = await service.LookupService.GetTeacherList();
                ViewBag.Students = await service.LookupService.GetStudentList();
                ViewBag.ReportStatus = await service.LookupService.GetMonthlyReportStatusList();
            }

            if (CurrentUser.IsTeacher)
            {
                ViewBag.Students = await service.LookupService.GetStudentList();
                ViewBag.ReportStatus = await service.LookupService.GetMonthlyReportStatusList();
            }


            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();


            return View();

        }
        public async Task<IActionResult> LoadAllMonthlyIAchivement()
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();


            // Custom filters
            var teacherId = Request.Form["teacherId"].FirstOrDefault();
            var studentId = Request.Form["studentId"].FirstOrDefault();
            var reportStatusId = Request.Form["reportStatusId"].FirstOrDefault();
            var yearId = Request.Form["yearId"].FirstOrDefault();
            var monthId = Request.Form["monthId"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;


            var result = await service.MonthlyAchivementService.GetAll(new MonthlyAchievementSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,

                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : !string.IsNullOrEmpty(studentId) ? int.Parse(studentId.ToString()) : null,
                TeacherId = CurrentUser.IsTeacher ? CurrentUser.UserContextId : !string.IsNullOrEmpty(teacherId) ? int.Parse(teacherId.ToString()) : null,
                YearId = !string.IsNullOrEmpty(yearId) ? int.Parse(yearId.ToString()) : null,
                MonthId = !string.IsNullOrEmpty(monthId) ? int.Parse(monthId.ToString()) : null,
                StatusId = !string.IsNullOrEmpty(reportStatusId) ? int.Parse(reportStatusId.ToString()) : null
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new MonthlyAchievementDto
            {
                StudentList = await service.LookupService.GetStudentList(),
                TeacherList = await service.LookupService.GetTeacherList(),
                MonthsList = await service.LookupService.GetMonthsList(),
                YearsList = await service.LookupService.GetYearList()

            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MonthlyAchievementDto dto)
        {
            dto.TeacherList = await service.LookupService.GetTeacherList();
            dto.StudentList = await service.LookupService.GetStudentList();
            dto.YearsList = await service.LookupService.GetYearList();
            dto.MonthsList = await service.LookupService.GetMonthsList();
            if (!ModelState.IsValid)
            {

                return View(dto);
            }
            var result = await service.MonthlyAchivementService.Insert(dto);
            if (!result.Success)
            {

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int Id)
        {
            var report = await service.MonthlyAchivementService.GetById(Id);
            if (!report.Success || report.Data == null)
                return NotFound();
            report.Data.TeacherList = await service.LookupService.GetTeacherList();
            report.Data.StudentList = await service.LookupService.GetStudentList();
            report.Data.YearsList = await service.LookupService.GetYearList();
            report.Data.MonthsList = await service.LookupService.GetMonthsList();

            return View(report.Data);

        }

        [HttpPost]
        public async Task<IActionResult> Update(MonthlyAchievementDto dto)
        {
            dto.TeacherList = await service.LookupService.GetTeacherList();
            dto.StudentList = await service.LookupService.GetStudentList();
            dto.YearsList = await service.LookupService.GetYearList();
            dto.MonthsList = await service.LookupService.GetMonthsList();
            if (!ModelState.IsValid)
            {

                return View(dto);
            }
            var result = await service.MonthlyAchivementService.Update(dto);
            if (!result.Success)
            {

                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, item);
                }
                return View(dto);
            }
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> FillReport(int Id)
        {
            var report = await service.MonthlyAchivementService.GetById(Id);
            if (!report.Success || report.Data == null)
                return NotFound();
            return View(report.Data);
        }

        [HttpPost]
        public async Task<IActionResult> FillReport(MonthlyAchievementDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.TeacherList = await service.LookupService.GetTeacherList();
                dto.StudentList = await service.LookupService.GetStudentList();
                dto.YearsList = await service.LookupService.GetYearList();
                dto.MonthsList = await service.LookupService.GetMonthsList();

                return View(dto);
            }
            var result = await service.MonthlyAchivementService.Update(dto);
            return RedirectToAction(nameof(Index));
        }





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
