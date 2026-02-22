using Academy.Model.Dto.Post;
using Academy.Services;
using Academy.Shared.Constant;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class PostController : BaseController
    {
        private readonly IServiceWrapper service;

        public PostController(IServiceWrapper service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> LoadAllPosts()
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

            var result = await service.PostService.GetAll(new PostSearchDto());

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
            var model = new PostDto
            {
                Categories = await service.LookupService.GetPostCategories()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(PostDto dto)
        {
            dto.Categories = await service.LookupService.GetPostCategories();
            if (!ModelState.IsValid)
            {

                return View(dto);
            }
            var result = await service.PostService.Insert(dto);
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
            var result = await service.PostService.GetById(Id);
            result.Data.Categories = await service.LookupService.GetPostCategories();
            return View(result.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(PostDto dto)
        {
            dto.Categories = await service.LookupService.GetPostCategories();
            if (!ModelState.IsValid)
            {

                return View(dto);
            }
            var result = await service.PostService.Update(dto);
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






        public async Task<IActionResult> DeletePost(int id)
        {
            var siteSetting = await service.SiteSettingService.Get();

            if (CanDeletePost(id))
            {
                var obj = await service.PriceService.GetById(id);
                return PartialView("_DeletePost", obj.Data);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("CanNotDeletePost") });
            }



        }

        private bool CanDeletePost(int id)
        {
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int Id)
        {
            var result = await service.PostService.Delete(Id);
            if (result.Success)
            {

                return Json(new { success = true, message = localizer.GetLocalizedString("PosteDeletedSuccessfuly") });
            }
            else
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("FailedToDeletePost") });
            }

        }







        public async Task<IActionResult> PublishPost(int id)
        {
            var siteSetting = await service.SiteSettingService.Get();

            if (CanPublishPost(id))
            {
                var obj = await service.PriceService.GetById(id);
                return PartialView("_PublishPost", obj.Data);
            }
            else
            {
                return Json(new { success = false, message = localizer.GetLocalizedString("CanNotPublishPost") });
            }



        }

        private bool CanPublishPost(int id)
        {
            return true;
        }

        [HttpPost]
        public async Task<IActionResult> Publish(int Id)
        {
            var result = await service.PostService.GetById(Id);
            result.Data.Status = result.Data.Status == PostStatus.Draft
                                ? PostStatus.Published
                                : (result.Data.Status == PostStatus.Published ? PostStatus.Draft : result.Data.Status);
            var updateResult = await service.PostService.Update(result.Data);
            if (updateResult.Success)
            {

                return Json(new { success = true, message = localizer.GetLocalizedString("PostPublishedSuccessfuly") });
            }
            else
            {
                return Json(new { success = true, message = localizer.GetLocalizedString("FailedToPublishPost") });
            }

        }
    }
}
