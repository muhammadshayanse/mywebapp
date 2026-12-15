using Microsoft.AspNetCore.Mvc;

namespace mywebapp.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Registration()
        {
            return View();
        }

        public IActionResult LoginToRegister()
        {
            return RedirectToAction("Registration");
        }
        public IActionResult RegisterToLogin()
        {
            return RedirectToAction("Login");
        }
    }
}
