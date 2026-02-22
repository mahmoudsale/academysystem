using Academy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.ViewComponents
{
    public class DashboardSummaryViewComponent : ViewComponent
    {
        private readonly IServiceWrapper _service;

        public DashboardSummaryViewComponent(IServiceWrapper service)
        {
            _service = service;
        }

        public async Task<IViewComponentResult> InvokeAsync(int yearId, int monthId, int UserType, int UserContextId)
        {
            var summary = await _service.SessionService.DashboardSummary(yearId, monthId, UserType, UserContextId); ;

            return View(summary.Success ? summary.Data : new Model.Dto.Dashboard.DashboardSummary()); // This will use Views/Shared/Components/UnpaidInvoices/Default.cshtml
        }
    }
}
