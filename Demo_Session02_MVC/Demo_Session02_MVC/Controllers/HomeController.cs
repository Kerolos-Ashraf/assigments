using Demo_Session02_MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo_Session02_MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            //return View(); // return view of the same name of action {index}
            //return View("Index"); // return view with specific name
            //return View("Index",new Movie()); // return view with specific name and model
            return View(); 
        }

        public IActionResult Privacy()
        {
            return View();
        }

        

        public IActionResult AboutUs()
        {
            return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }
    }
}
