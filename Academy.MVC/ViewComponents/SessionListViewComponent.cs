using Academy.Model.Dto.Session;
using Academy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.ViewComponents
{
    public class SessionListViewComponent : ViewComponent
    {
        private readonly IServiceWrapper service;

        public SessionListViewComponent(IServiceWrapper service)
        {
            this.service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync(SessionSearchDto filter)
        {
            ViewBag.Teachers = await service.LookupService.GetTeacherList();
            ViewBag.Students = await service.LookupService.GetStudentList();
            ViewBag.AttendenceStatus = await service.LookupService.GetSessionAttendenceList();
            ViewBag.Months = await service.LookupService.GetMonthsList();
            ViewBag.Years = await service.LookupService.GetYearList();
            return View();
        }
    }
}
