using Academy.Model.Dto.SiteSetting;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Academy.MVC.Controllers
{
    public class SiteSettingController : BaseController
    {
        private readonly IServiceWrapper service;

        public SiteSettingController(IServiceWrapper service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            var settings = await service.SiteSettingService.Get();
            settings.Data.CityList = await LoadAllCities();
            return View(settings.Data);
        }

        private async Task<List<SelectListItem>> LoadAllCities()
        {
            var allCities = await service.CityService.GetAll(new Model.Dto.City.CitySearchDto
            {
                PageSize = -1
            });

            var lst = allCities.Data
                .Select(tz => new SelectListItem
                {
                    Value = tz.Id.ToString(),      // adjust property name if different
                    Text = tz.CityName          // or tz.Name depending on your DTO
                })
                .ToList();

            return lst;
        }
        [HttpPost]
        public async Task<IActionResult> Index(SiteSettingDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                           .SelectMany(v => v.Errors)
                           .Select(e => e.ErrorMessage)
                           .ToList();
                return View(dto);
            }
            await service.SiteSettingService.Update(dto);
            return RedirectToAction(nameof(Index));
        }
    }
}
