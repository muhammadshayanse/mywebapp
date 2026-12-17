using Microsoft.AspNetCore.Mvc;

namespace mywebapp.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
