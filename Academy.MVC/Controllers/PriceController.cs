using Academy.Model.Dto.Price;
using Academy.Services;
using Academy.Shared.Extension;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class PriceController : BaseController
    {
        private readonly IServiceWrapper service;

        public PriceController(IServiceWrapper service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> LoadAllPrices()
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

            var result = await service.PriceService.GetAll();

            return Json(new
            {
                draw = draw,
                recordsFiltered = result.Data.Count,
                recordsTotal = result.Data.Count,
                data = result.Data
            });
        }

        public IActionResult Create()
        {
            var model = new PriceDto();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PriceDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }


            var result = await service.PriceService.Insert(dto);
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
            var model = await service.PriceService.GetById(Id);
            if (!model.HasData())
                return NotFound();
            return View(model.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PriceDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            var result = await service.PriceService.Update(dto);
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




        public async Task<IActionResult> DeletePrice(int id)
        {
            var siteSetting = await service.SiteSettingService.Get();

            if (CanDeletePrice(id))
            {
                var obj = await service.PriceService.GetById(id);
                return PartialView("_DeletePrice", obj.Data);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("CanNotStartSession") });
            }



        }

        private bool CanDeletePrice(int id)
        {
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int Id)
        {
            var result = await service.PriceService.Delete(Id);
            if (result.Success)
            {

                return Json(new { success = true, message = localizer.GetLocalizedString("priceDeletedSuccessfuly") });
            }
            else
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("FailedToDeletePrice") });
            }

        }








    }
}