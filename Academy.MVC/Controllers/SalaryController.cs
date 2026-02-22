using Academy.Model.Dto.Notification;
using Academy.Model.Dto.NotificationsModel;
using Academy.Model.Dto.Salary;
using Academy.Model.Dto.Teacher;
using Academy.Services;
using Academy.Shared.Constant;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class SalaryController : BaseController
    {
        private readonly IServiceWrapper service;

        public SalaryController(IServiceWrapper service)
        {
            this.service = service;
        }
        public async Task<IActionResult> TeacherSalary()
        {
            if (CurrentUser.IsAdmin)
            {
                ViewBag.Teachers = await service.LookupService.GetTeacherList();
                ViewBag.SalaryStatus = await service.LookupService.GetSalaryStatusList();
            }

            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();
            return View();
        }
        public async Task<IActionResult> LoadTeachersSalaries()
        {
            // Read DataTable request parameters
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();



            // Custom filters
            var teacherId = Request.Form["teacherId"].FirstOrDefault();
            var salaryStatusId = Request.Form["salaryStatusId"].FirstOrDefault();
            var yearId = Request.Form["yearId"].FirstOrDefault();
            var monthId = Request.Form["monthId"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 0;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Calculate 1-based page number
            int pageNumber = (skip / pageSize) + 1;


            var result = await service.SalaryService.GetAll(new SalarySearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                SubledgerId = CurrentUser.IsTeacher ? CurrentUser.UserContextId : !string.IsNullOrEmpty(teacherId) ? int.Parse(teacherId.ToString()) : null,
                YearId = !string.IsNullOrEmpty(yearId) ? int.Parse(yearId.ToString()) : null,
                MonthId = !string.IsNullOrEmpty(monthId) ? int.Parse(monthId.ToString()) : null,
                StatusId = !string.IsNullOrEmpty(salaryStatusId) ? int.Parse(salaryStatusId.ToString()) : null
            });

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Count,
                recordsTotal = result.Count,
                data = result.Data
            });
        }


        public async Task<IActionResult> ViewSalaryDetails(int TeacherId, int MonthId, int YearId)
        {
            var salaryResponse = await service.SalaryService.GetAll(new SalarySearchDto
            {
                YearId = YearId,
                MonthId = MonthId,
                SubledgerId = TeacherId

            });

            var sessionsResponse = await service.SessionService.GetAll(new Model.Dto.Session.SessionSearchDto
            {
                PageSize = -1,
                TeacherId = TeacherId,
                MonthId = MonthId,
                YearId = YearId,
                Status = SessionStatus.Finished
            });
            var model = new SalaryDetails();
            if (!salaryResponse.Success || salaryResponse.Data == null || !salaryResponse.Data.Any() || !sessionsResponse.Success || sessionsResponse.Data == null || !sessionsResponse.Data.Any())
            {
                return null;
            }
            else
            {
                model.SalaryInfo = salaryResponse.Data.FirstOrDefault();
                model.Sessions = sessionsResponse.Data;
                return PartialView("_SalaryDetails", model);
            }

        }

        [HttpGet]
        public async Task<IActionResult> GenerateSalaryInvoice(int TeacherId, int MonthId, int YearId)
        {
            var salaryResponse = await service.SalaryService.GetAll(new SalarySearchDto
            {
                YearId = YearId,
                MonthId = MonthId,
                SubledgerId = TeacherId
            });

            if (!salaryResponse.Success || salaryResponse.Data == null || !salaryResponse.Data.Any())
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("SalaryDataNotFound") });
            }
            else
            {
                return PartialView("_GenerateSalaryInvoice", salaryResponse.Data.FirstOrDefault());
            }

        }
        [HttpPost]
        public async Task<IActionResult> GenerateSalaryInvoice(TeacherResponseSalaryDto dto)
        {
            var salaryDto = new TeacherSalaryDto
            {
                TeacherId = dto.TeacherId,
                FixedSalary = dto.FixedSalary,
                TotalHours = dto.TotalHours,
                TotalSalary = dto.TotalSalary,
                TotalSessions = dto.TotalSessions,
                MonthId = dto.Month,
                YearId = dto.Year,
                Notes = dto.Notes
            };
            var saveResponse = await service.SalaryService.Insert(salaryDto);
            if (saveResponse.Success)
            {

                var teacehr = await service.TeacherService.FindById(dto.TeacherId);
                var invoice = await service.SalaryService.FindById(saveResponse.Data.Id);

                // Send to student
                await NotificationManager.SendAsync(new NotificationDto
                {
                    Title = EmailMessageTitle.TeacherSalary,
                    RecipientUserId = $"{teacehr.Data.Email},{teacehr.Data.AnotherEmail}",
                    RecipientUserPhone = $"{teacehr.Data.Phone},{teacehr.Data.AnotherPhone}",
                    TemplateName = EmailMessageTemplate.TeacherSalary
                }, new TeacherSalaryTemplate
                {
                    Details = invoice.Data
                }, new TeacherSalaryTemplateWhatsApp
                {
                    Month = invoice.Data.Month.ToString(),
                    Year = invoice.Data.Year.ToString(),
                    TotalSessions = invoice.Data.TotalSessions.ToString(),
                    TotalHours = invoice.Data.TotalHours.ToString(),
                    FixedSalary = invoice.Data.FixedSalary.ToString(),
                    TotalSalary = invoice.Data.TotalSalary.ToString(),
                }
                , teacehr.Data.Language);

                return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });

            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("FailedToGenerateSalaryInvoice") });
            }

        }

        public async Task<IActionResult> DeleteSalary(int Id)
        {
            var salary = await service.SalaryService.FindById(Id);
            if (!salary.Success)
            {
                return null;
            }
            if (!AllowToDeleteSalary(salary.Data))
            {
                return null;
            }
            return PartialView("_DeleteSalary", salary.Data);
        }

        private bool AllowToDeleteSalary(TeacherResponseSalaryDto salary)
        {
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSalary(TeacherResponseSalaryDto dto)
        {
            var salary = await service.SalaryService.FindById(dto.Id);
            if (!salary.Success && salary.Data != null)
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("NoSalaryFound") });
            }
            var deleteSalaryResult = await service.SalaryService.Delete(dto.Id);
            if (deleteSalaryResult.Success)
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("OperationCompletedSuccessfully") });
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("FailedToDeleteSalary") });
            }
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
