using Academy.Model.Dto.Currency;
using Academy.Model.Dto.Teacher;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class CurrencyController : BaseController
    {
        private readonly IServiceWrapper service;

        public CurrencyController(IServiceWrapper service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        // DataTables server-side processing
        public async Task<IActionResult> LoadAllCurrencies()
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

            var result = await service.CurrencyService.GetAll(new CurrencySearchDto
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

        // GET: Currency/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Currency/Create
        [HttpPost]
        public async Task<IActionResult> Create(CurrencyDto dto)
        {
            var result = await service.CurrencyService.Insert(dto);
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

        // GET: Currency/Update/5
        public async Task<IActionResult> Update(int id)
        {
            var result = await service.CurrencyService.GetById(id);
            return View(result.Data);
        }

        // POST: Currency/Update
        [HttpPost]
        public async Task<IActionResult> Update(CurrencyDto dto)
        {
            var result = await service.CurrencyService.Update(dto);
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

        // Optional: Delete action for AJAX
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.CurrencyService.Delete(id);
            return Json(new { success = result.Success, message = result.Message });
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
