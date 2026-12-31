////using Microsoft.AspNetCore.Mvc;
////using Microsoft.AspNetCore.Mvc.Rendering;
////using Newtonsoft.Json;
////using System.Net.Http;
////using System.Security.Claims;
////using System.Text;
////using API_CM.Models;
////using MVC_CM.Models;

////namespace MVC_CM.Controllers
////{
////    public class CustomerController : Controller
////    {
////        private readonly HttpClient _client;

////        public CustomerController(IHttpClientFactory httpClientFactory)
////        {
////            _client = httpClientFactory.CreateClient("API");
////        }

////        public async Task<IActionResult> Index()
////        {
////            var customerId = int.Parse(User.FindFirstValue("UserId"));

////            // Define API endpoints
////            string baseApiUrl = "https://localhost:7299/api"; // adjust to your base URL
////            string ordersUrl = $"{baseApiUrl}/Order/{customerId}";
////            string paymentsUrl = $"{baseApiUrl}/Payment/{customerId}";
////            string reservationsUrl = $"{baseApiUrl}/Reservation/{customerId}";
////            string waitlistUrl = $"{baseApiUrl}/Waitlist/{customerId}";

////            // Fetch data from APIs
////            int newOrders = int.Parse(await _client.GetStringAsync(ordersUrl));
////            int payments = int.Parse(await _client.GetStringAsync(paymentsUrl));
////            int reservations = int.Parse(await _client.GetStringAsync(reservationsUrl));
////            int waitlist = int.Parse(await _client.GetStringAsync(waitlistUrl));

////            var model = new CustomerDashboardViewModel
////            {
////                NewOrders = newOrders,
////                Payments = payments,
////                Reservations = reservations,
////                Waitlist = waitlist
////            };

////            return View(model);
////        }
////    }
////}
//using Microsoft.AspNetCore.Mvc;
//using MVC_CM.Models;

//public class CustomerController : Controller
//{
//    private readonly IDashboardService _dashboardService;

//    public CustomerController(IDashboardService dashboardService)
//    {
//        _dashboardService = dashboardService;
//    }

//    public async Task<IActionResult> Index()
//    {
//        var model = await _dashboardService.GetCustomerDashboardAsync();
//        return View(model);
//    }

//    // Called by client-side JS to fetch single menu item details
//    //[HttpGet]
//    //public async Task<IActionResult> MenuItemDetails(int id)
//    //{
//    //    var item = await _dashboardService.GetMenuItemByIdAsync(id);
//    //    if (item == null) return NotFound();
//    //    return Json(new
//    //    {
//    //        id = item.MenuItemId,
//    //        name = item.Name,
//    //        price = item.Price ?? 0m,
//    //        ImageUrl = $"/picture/{item.MenuItemId}.jpg",
//    //        description = item.Description
//    //    });
//    //}

//    //[HttpGet]
//    //public async Task<IActionResult> MenuItemDetails(int id)
//    //{
//    //    var item = await _dashboardService.GetMenuItemByIdAsync(id);
//    //    if (item == null) return NotFound();
//    //    return Json(new
//    //    {
//    //        id = item.MenuItemId,
//    //        name = item.Name,
//    //        price = item.Price ?? 0m,
//    //        imageUrl = $"/picture/{item.MenuItemId}.jpg", // lowercase for JS
//    //        description = item.Description
//    //    });
//    //}

//    [HttpGet]
//    public async Task<IActionResult> MenuItemDetails(int id)
//    {
//        var item = await _dashboardService.GetMenuItemByIdAsync(id);
//        if (item == null) return NotFound();

//        return Json(new
//        {
//            id = item.MenuItemId,
//            name = item.Name,
//            price = item.Price ?? 0m,
//            imagePath = $"/picture/{item.MenuItemId}.jpg",
//            description = item.Description
//        });
//    }

//    public JsonResult MenuItemDetails(int id)
//    {
//        var item = _db.MenuItems.FirstOrDefault(m => m.Id == id);
//        if (item == null) return Json(null);
//        return Json(new
//        {
//            id = item.Id,
//            name = item.Name,
//            price = item.Price
//        });
//    }

//}


using API_CM.Models;
using Microsoft.AspNetCore.Mvc;
using MVC_CM.Models;

public class CustomerController : Controller
{
    private readonly IDashboardService _dashboardService;

    public CustomerController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // Dashboard
    public async Task<IActionResult> Index()
    {
        var model = await _dashboardService.GetCustomerDashboardAsync();
        return View(model);
    }

    // Called by client-side JS to fetch a single menu item details
    //[HttpGet]
    //public async Task<IActionResult> MenuItemDetails(int id)
    //{
    //    var item = await _dashboardService.GetMenuItemByIdAsync(id);
    //    if (item == null) return NotFound();

    //    return Json(new
    //    {
    //        id = item.MenuItemId,
    //        name = item.Name,
    //        price = item.Price ?? 0m,
    //        imageUrl = $"/picture/{item.MenuItemId}.jpg", // for <img> rendering
    //        description = item.Description
    //    });
    //}

    [HttpGet]
    public async Task<IActionResult> MenuItemDetails(int id)
    {
        using var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("https://localhost:7299/api/");

        // call your API endpoint
        var response = await httpClient.GetAsync($"MenuItem/{id}");
        if (!response.IsSuccessStatusCode) return NotFound();

        var item = await response.Content.ReadFromJsonAsync<MenuItemModel>();

        return Json(new
        {
            id = item.MenuItemId,
            name = item.Name,
            price = item.Price,
            imagePath = $"/picture/{item.MenuItemId}.jpg",
            description = item.Description
        });
    }

}

