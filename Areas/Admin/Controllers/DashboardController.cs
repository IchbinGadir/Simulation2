using Microsoft.AspNetCore.Mvc;

namespace simulation2.Areas.Admin.Controllers
{
    [Area("admin")]
    public class DashboardController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
