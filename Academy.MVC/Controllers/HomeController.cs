using Academy.Model.Dto.Session;
using Academy.Model.Dto.User;
using Academy.MVC.Models;
using Academy.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Academy.MVC.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IServiceWrapper service;

        public HomeController(IServiceWrapper service)
        {
            this.service = service;
        }

        public async Task<IActionResult> Index()
        {
            return View();
        }

        public async Task<IActionResult> ContactUs()
        {

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult DashboardSummary()
        {
            int yearId = DateTime.UtcNow.Year;
            int monthId = DateTime.UtcNow.Month;
            int userType = CurrentUser.IsAdmin ? 0 : CurrentUser.UserType;
            int userContextId = CurrentUser.IsAdmin ? 0 : CurrentUser.UserContextId;
            if (CurrentUser.IsAdmin)
            {
                return ViewComponent("DashboardSummary", new { yearId, monthId, userType, userContextId });
            }
            if (CurrentUser.IsTeacher)
            {
                return ViewComponent("DashboardSummaryForTeaceher", new { yearId, monthId, userType, userContextId });
            }
            else
            {
                return ViewComponent("DashboardSummaryForStudent", new { yearId, monthId, userType, userContextId });
            }
        }

        // ✅ Step 1: Load the ViewComponent HTML (no DataTables parameters)
        public IActionResult LoadSessionList()
        {
            var filter = new SessionSearchDto
            {
                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : null,
                TeacherId = CurrentUser.IsTeacher ? CurrentUser.UserContextId : null
            };

            return ViewComponent("SessionList", filter);
        }

        // ✅ Step 2: Handle DataTables AJAX request (JSON)
        [HttpPost]
        public async Task<IActionResult> LoadSessionListData()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            var teacherId = Request.Form["teacherId"].FirstOrDefault();
            var studentId = Request.Form["studentId"].FirstOrDefault();
            var attendenceStatusId = Request.Form["attendenceStatusId"].FirstOrDefault();
            var monthId = Request.Form["monthId"].FirstOrDefault();
            var yearId = Request.Form["yearId"].FirstOrDefault();

            int pageSize = string.IsNullOrEmpty(length) ? 10 : Convert.ToInt32(length);
            int skip = string.IsNullOrEmpty(start) ? 0 : Convert.ToInt32(start);
            int pageNumber = (skip / pageSize) + 1;

            var filter = new SessionSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                StudentId = !string.IsNullOrEmpty(studentId) ? int.Parse(studentId) : null,
                TeacherId = !string.IsNullOrEmpty(teacherId) ? int.Parse(teacherId) : null,
                AttendenceStatusId = !string.IsNullOrEmpty(attendenceStatusId) ? int.Parse(attendenceStatusId) : null,
                MonthId = !string.IsNullOrEmpty(monthId) ? int.Parse(monthId) : DateTime.Now.Month,
                YearId = !string.IsNullOrEmpty(yearId) ? int.Parse(yearId) : DateTime.Now.Year,
            };

            var result = await service.SessionService.GetAll(new SessionSearchDto
            {
                PageSize = pageSize,
                PageNumber = pageNumber,
                SearchData = searchValue,
                StudentId = CurrentUser.IsStudent ? CurrentUser.UserContextId : !string.IsNullOrEmpty(studentId) ? int.Parse(studentId.ToString()) : null,
                TeacherId = CurrentUser.IsTeacher ? CurrentUser.UserContextId : !string.IsNullOrEmpty(teacherId) ? int.Parse(teacherId.ToString()) : null,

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


        [HttpPost]
        [AllowAnonymous]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Chat(int? userId = null)
        {
            var usersResult = await service.UserService.GetAll(new UserSearchDto());
            if (usersResult.Success)
            {
                ViewBag.Users = usersResult.Data.Where(u => u.Id != CurrentUser.Id).ToList();
            }
            else
            {
                ViewBag.Users = new List<Academy.Model.Dto.User.UserResponseDto>();
            }
            ViewBag.SelectedUserId = userId;
            return View();
        }

        public IActionResult WhatsAppChat()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var usersResult = await service.UserService.GetAll(new UserSearchDto());
            if (usersResult.Success)
            {
                var users = usersResult.Data.Where(u => u.Id != CurrentUser.Id).ToList();
                return Json(users);
            }
            else
            {
                return Json(new List<Academy.Model.Dto.User.UserResponseDto>());
            }
        }

        // Endpoint to load messages dropdown content via AJAX
        [HttpGet]
        public IActionResult LoadMessagesDropdown()
        {
            return ViewComponent("MessagesDropdown", new { loadConversations = true });
        }

        // Endpoint to load WhatsApp conversations dropdown content via AJAX
        [HttpGet]
        public IActionResult LoadWhatsAppMessagesDropdown()
        {
            return ViewComponent("WhatsAppMessagesDropdown", new { loadConversations = true });
        }

    }
}
