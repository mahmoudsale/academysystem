using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Academy.MVC.Controllers
{
    public class AdminLogController : Controller
    {
        private readonly IConfiguration _config;

        public AdminLogController(IConfiguration config)
        {
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DBConnection"));
            var logs = await conn.QueryAsync<dynamic>("SELECT TOP 200 * FROM Logs ORDER BY Id DESC");
            return View(logs);
        }
    }
}
