using Academy.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academy.MVC.Controllers
{
    public class FinancialController : BaseController
    {
        private readonly IServiceWrapper service;

        public FinancialController(IServiceWrapper service)
        {
            this.service = service;
        }
        public IActionResult Index()
        {
            return View();
        }

    }
}
