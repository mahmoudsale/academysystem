using Academy.Model.Dto.Course;
using Academy.Model.Dto.Post;
using Academy.Model.Dto.Teacher;
using Academy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    [AllowAnonymous]
    public class WebsiteController : Controller
    {
        private readonly IServiceWrapper service;

        public WebsiteController(IServiceWrapper service)
        {
            this.service = service;
        }
        public IActionResult Home()
        {
            return View();
        }

        public async Task<IActionResult> Teachers()
        {
            var result = await service.TeacherService.GetAll(new TeacherSearchDto
            {
                PageSize = -1
            });
            var activeTeachers = result.Data.Where(t => t.IsActive).ToList();
            return View(activeTeachers);
        }

        public async Task<IActionResult> Courses()
        {
            var result = await service.CourseService.GetAll(new CourseSearchDto
            {
                PageSize = -1
            });
            return View(result.Data);
        }

        public async Task<IActionResult> Posts(int page = 1, string search = null, int? category = null)
        {
            var searchDto = new PostSearchDto
            {
                PageNumber = page,
                PageSize = 4, // Adjust page size as needed
                SearchData = search,
                CategoryId = category
            };

            var result = await service.PostService.GetAll(searchDto);
            var categories = await service.PostService.GetPostCategories();
            ViewBag.Categories = categories.Data;
            ViewBag.TotalPages = result.Count;
            ViewBag.CurrentPage = page;
            ViewBag.SearchTerm = search;
            ViewBag.Category = category;

            return View(result.Data);
        }
        public async Task<IActionResult> PostDetails(int id)
        {
            var result = await service.PostService.FindById(id);
            if (result.Data == null)
            {
                return NotFound();
            }
            return View(result.Data);
        }

        public async Task<IActionResult> Fees()
        {
            var result = await service.PriceService.GetAll();
            return View(result.Data);
        }

        public IActionResult ContactUs()
        {
            return View();
        }
    }
}