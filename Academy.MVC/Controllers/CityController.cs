using Academy.Model.Dto.City;
using Academy.Model.Dto.Teacher;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academy.MVC.Controllers
{
    public class CityController : BaseController
    {
        private readonly IServiceWrapper service;

        public CityController(IServiceWrapper service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> LoadAllCities()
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

            var result = await service.CityService.GetAll(new CitySearchDto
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
            var model = new CityDto
            {
                TimeZonesList = await LoadTimeZones()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CityDto dto)
        {
            dto.TimeZonesList = await LoadTimeZones();
            if (!ModelState.IsValid)
            {

                return View(dto);
            }
            var result = await service.CityService.Insert(dto);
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
            var result = await service.CityService.GetById(Id);
            result.Data.TimeZonesList = await LoadTimeZones();
            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CityDto dto)
        {
            dto.TimeZonesList = await LoadTimeZones();
            if (!ModelState.IsValid)
            {

                return View(dto);
            }
            var result = await service.CityService.Update(dto);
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

        #region private functions
        private async Task<List<SelectListItem>> LoadTimeZones()
        {
            var timeZones = await service.CityService.GetAllCityTimeZone();

            var lst = timeZones.Data
                .Select(tz => new SelectListItem
                {
                    Value = tz.Id.ToString(),      // adjust property name if different
                    Text = tz.TimeZoneName          // or tz.Name depending on your DTO
                })
                .ToList();

            return lst;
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
