//using API_CM.Models;
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;

//namespace MVC_CM.Controllers
//{
//    public class StaffController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}
//using Microsoft.AspNetCore.Mvc;
//using Newtonsoft.Json;
//using MVC_CM.Models;
//using API_CM.Models;
//using static System.Net.WebRequestMethods;

//namespace MVC_CM.Controllers
//{
//    public class StaffController : BaseController
//    {
//        private readonly HttpClient _client;

//        public StaffController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
//            : base(httpClientFactory, httpContextAccessor)
//        {
//            _client = httpClientFactory.CreateClient();
//        }

//        // Staff Dashboard
//        public async Task<IActionResult> Index()
//        {
//            var model = new AdminDashboardViewModel();

//            // ✅ Pending Orders
//            var orderResponse = await _client.GetAsync("https://localhost:7299/api/Orders?status=Pending");
//            if (orderResponse.IsSuccessStatusCode)
//            {
//                var orderJson = await orderResponse.Content.ReadAsStringAsync();
//                model.PendingOrders = JsonConvert.DeserializeObject<List<OrderModel>>(orderJson) ?? new List<OrderModel>();
//            }

//            // ✅ Reservations (Today only)
//            var today = DateTime.Now.Date.ToString("yyyy-MM-dd");
//            var reservationResponse = await _client.GetAsync($"https://localhost:7299/api/Reservations?date={today}");
//            if (reservationResponse.IsSuccessStatusCode)
//            {
//                var reservationJson = await reservationResponse.Content.ReadAsStringAsync();
//                model.TodayReservations = JsonConvert.DeserializeObject<List<ReservationModel>>(reservationJson) ?? new List<ReservationModel>();
//            }

//            // ✅ Waitlist
//            var waitlistResponse = await _client.GetAsync("https://localhost:7299/api/Waitlist");
//            if (waitlistResponse.IsSuccessStatusCode)
//            {
//                var waitlistJson = await waitlistResponse.Content.ReadAsStringAsync();
//                model.Waitlist = JsonConvert.DeserializeObject<List<WaitlistModel>>(waitlistJson) ?? new List<WaitlistModel>();
//            }

//            // Example: Assign shift timing dynamically
//            model.CurrentShift = "8:00 AM - 4:00 PM";
//            model.TimeLeft = "5h 23m"; // you can calculate based on current time

//            return View(model);
//        }
//    }
//}
