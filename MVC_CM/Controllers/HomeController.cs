using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; 

namespace MVC_CM.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor; 

        public HomeController(ILogger<HomeController> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor; 
        }

        public IActionResult Index()
        {

            //var role = _httpContextAccessor.HttpContext.Session.GetString("UserRole");

            //if (role == "Owner")
            //{
            //    return View("Index"); 
            //}
            //else if (role == "Customer")
            //{
            //    return View("Index"); 
            //}
            //else if (role == "Manager")
            //{
            //    return View("Index");
            //}
            //else if (role == "Chef")
            //{
            //    return View("Index");
            //}
            //else if (role == "Staff")
            //{
            //    return View("Index");
            //}
            //else
            //{
            //    return RedirectToAction("Login", "Login");
            //}
            return View("Index"); 
        }

        public IActionResult AddEdit()
        {
            return View();
        }
    }
}
