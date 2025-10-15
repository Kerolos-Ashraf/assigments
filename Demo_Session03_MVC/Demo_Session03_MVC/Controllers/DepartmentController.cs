using Demo_Session03_MVC_BLL.Services;
using Microsoft.AspNetCore.Mvc;
namespace Demo_Session03_MVC_PL.Controllers
{
    public class DepartmentController(IDepartmentService _departmentService) : Controller
    {
        //Get BaseUrl/Departmnets/Index
        [HttpGet]
        public IActionResult Index()
        {
            var Departments=_departmentService.GetAllDepartments();
            return View(Departments);
        }

    }
}
