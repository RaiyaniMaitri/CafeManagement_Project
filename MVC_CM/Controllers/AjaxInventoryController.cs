using Microsoft.AspNetCore.Mvc;

namespace MVC_CM.Controllers
{
    public class AjaxInventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
