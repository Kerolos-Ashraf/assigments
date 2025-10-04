using Microsoft.AspNetCore.Mvc;

namespace Demo_Session02_MVC.Controllers
{
    public class AcountController : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
    }
}
