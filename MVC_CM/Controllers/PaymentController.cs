//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using Newtonsoft.Json;
//using System.Text;
//using MVC_CM.Models;
//using API_CM.Models;

//namespace MVC_CM.Controllers
//{
//    public class PaymentController : BaseController
//    {
//        private readonly HttpClient _client;

//        public PaymentController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
//            : base(httpClientFactory, httpContextAccessor)
//        {
//            _client = httpClientFactory.CreateClient();
//            _client.BaseAddress = new Uri("https://localhost:7299/api/");
//        }

//        #region Index + Filter

//        // ✅ GET: All Payments
//        //public async Task<IActionResult> Index()
//        //{
//        //    var response = await _client.GetAsync("Payments/GetAll");
//        //    if (response.IsSuccessStatusCode)
//        //    {
//        //        var jsonData = await response.Content.ReadAsStringAsync();
//        //        var items = JsonConvert.DeserializeObject<List<PaymentModel>>(jsonData) ?? new();

//        //        // Load Users and Orders
//        //        var users = await LoadUsersList();
//        //        var orders = await LoadOrdersList();

//        //        foreach (var item in items)
//        //        {
//        //            item.User = users.FirstOrDefault(x => x.UserId == item.UserId);
//        //            item.Order = orders.FirstOrDefault(x => x.OrderId == item.OrderId);
//        //        }

//        //        ViewBag.Users = users;
//        //        ViewBag.Orders = orders;
//        //        return View(items);
//        //    }

//        //    return View(new List<PaymentModel>());
//        //}


//        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
//        {
//            AddJwtToken();

//            // ✅ Call API with pagination
//            var response = await _client.GetAsync($"Payments/GetAll?page={page}&pageSize={pageSize}");
//            if (!response.IsSuccessStatusCode)
//                return View(new PaginatedResponseModel<PaymentModel>());

//            var jsonData = await response.Content.ReadAsStringAsync();
//            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<PaymentModel>>(jsonData) ?? new();

//            // ✅ Load related Users and Orders
//            var users = await LoadUsersList();
//            var orders = await LoadOrdersList();

//            foreach (var item in paginatedData.Data)
//            {
//                item.User = users.FirstOrDefault(u => u.UserId == item.UserId);
//                item.Order = orders.FirstOrDefault(o => o.OrderId == item.OrderId);
//            }

//            // ✅ Pass dropdown/filter data
//            ViewBag.Users = users;
//            ViewBag.Orders = orders;

//            return View(paginatedData); // return paginated data, not just a list
//        }


//        public async Task<IActionResult> Index1(int page = 1, int pageSize = 5)
//        {
//            AddJwtToken();

//            // 🔗 Call API with pagination
//            var response = await _client.GetAsync($"Waitlist/GetAll?page={page}&pageSize={pageSize}");
//            if (!response.IsSuccessStatusCode)
//                return View(new PaginatedResponseModel<WaitlistModel>());

//            var json = await response.Content.ReadAsStringAsync();
//            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<WaitlistModel>>(json) ?? new();

//            // 🔗 Fetch users for relation
//            var usersRes = await _client.GetAsync("Waitlist/dropdown/users");
//            var usersJson = await usersRes.Content.ReadAsStringAsync();
//            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

//            foreach (var w in paginatedData.Data)
//            {
//                w.User = users.FirstOrDefault(x => x.UserId == w.UserId);
//            }

//            // ✅ Dropdown for filters or add/edit
//            ViewBag.Users = new SelectList(users, "UserId", "FullName");

//            return View(paginatedData);
//        }



//        #endregion

//        #region Add/Edit

//        // ✅ GET
//        public async Task<IActionResult> AddEdit(int? id)
//        {
//            var model = new PaymentModel();
//            await LoadDropdowns();

//            if (id != null && id > 0)
//            {
//                var response = await _client.GetAsync($"Payments/{id}");
//                if (!response.IsSuccessStatusCode)
//                {
//                    TempData["Error"] = "Payment not found.";
//                    return RedirectToAction("Index");
//                }

//                var json = await response.Content.ReadAsStringAsync();
//                model = JsonConvert.DeserializeObject<PaymentModel>(json);
//                await LoadDropdowns(model.UserId, model.OrderId);
//            }

//            return View(model);
//        }

//        // ✅ POST
//        [HttpPost]
//        public async Task<IActionResult> AddEdit(PaymentModel model)
//        {
//            if (!ModelState.IsValid)
//            {
//                await LoadDropdowns(model.UserId, model.OrderId);
//                return View(model);
//            }

//            try
//            {
//                var json = JsonConvert.SerializeObject(model);
//                var content = new StringContent(json, Encoding.UTF8, "application/json");

//                HttpResponseMessage response;

//                if (model.PaymentId == 0)
//                    response = await _client.PostAsync("Payments/Add", content);
//                else
//                    response = await _client.PutAsync($"Payments/{model.PaymentId}", content);

//                if (!response.IsSuccessStatusCode)
//                {
//                    TempData["Error"] = $"Save failed: {response.ReasonPhrase}";
//                    await LoadDropdowns(model.UserId, model.OrderId);
//                    return View(model);
//                }

//                return RedirectToAction("Index");
//            }
//            catch (Exception ex)
//            {
//                TempData["Error"] = $"Save error: {ex.Message}";
//                await LoadDropdowns(model.UserId, model.OrderId);
//                return View(model);
//            }
//        }

//        #endregion

//        #region Delete

//        public async Task<IActionResult> Delete(int id)
//        {
//            try
//            {
//                var response = await _client.DeleteAsync($"Payments/{id}");
//                response.EnsureSuccessStatusCode();
//            }
//            catch (Exception ex)
//            {
//                TempData["Error"] = $"Delete failed: {ex.Message}";
//            }

//            return RedirectToAction("Index");
//        }

//        #endregion

//        #region Helpers

//        private async Task LoadDropdowns(int? selectedUserId = null, int? selectedOrderId = null)
//        {
//            var users = await LoadUsersList();
//            var orders = await LoadOrdersList();

//            ViewBag.Users = new SelectList(users, "UserId", "FullName", selectedUserId);
//            ViewBag.Orders = new SelectList(orders, "OrderId", "OrderId", selectedOrderId);
//        }

//        private async Task<List<UserModel>> LoadUsersList()
//        {
//            var response = await _client.GetStringAsync("Payments/dropdown/users");
//            return JsonConvert.DeserializeObject<List<UserModel>>(response) ?? new();
//        }

//        private async Task<List<OrderModel>> LoadOrdersList()
//        {
//            var response = await _client.GetStringAsync("Payments/dropdown/orders");
//            return JsonConvert.DeserializeObject<List<OrderModel>>(response) ?? new();
//        }

//        #endregion
//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using API_CM.Models;
using System.Text;

namespace MVC_CM.Controllers
{
    public class PaymentController : Controller
    {
        private readonly HttpClient _client;

        public PaymentController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("API"); // e.g., base address https://localhost:7299/api/
        }

        // GET: Payment List
        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            await LoadDropdowns(); // Users & Orders dropdowns

            var response = await _client.GetAsync($"Payment/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
                return View(new PaginatedResponseModel<PaymentModel>());

            var json = await response.Content.ReadAsStringAsync();
            var payments = JsonConvert.DeserializeObject<PaginatedResponseModel<PaymentModel>>(json);

            return View(payments);
        }

        // GET: Add/Edit Payment
        public async Task<IActionResult> AddEdit(int? id)
        {
            await LoadDropdowns();

            if (id == null || id == 0)
                return View(new PaymentModel());

            var response = await _client.GetAsync($"Payment/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Payment not found.";
                return RedirectToAction(nameof(Index));
            }

            var json = await response.Content.ReadAsStringAsync();
            var payment = JsonConvert.DeserializeObject<PaymentModel>(json);
            return View(payment);
        }

        // POST: Add/Edit Payment
        [HttpPost]
        public async Task<IActionResult> AddEdit(PaymentModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(model);
            }

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response;

            if (model.PaymentId == 0)
                response = await _client.PostAsync("Payment/Add", content);
            else
                response = await _client.PutAsync($"Payment/{model.PaymentId}", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = $"Save failed: {response.ReasonPhrase}";
                await LoadDropdowns();
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Delete Payment
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"Payment/{id}");
            if (!response.IsSuccessStatusCode)
                TempData["Error"] = $"Delete failed: {response.ReasonPhrase}";

            return RedirectToAction(nameof(Index));
        }

        // ✅ Load dropdowns
        private async Task LoadDropdowns()
        {
            ViewBag.Users = await LoadUsersList();
            ViewBag.Orders = await LoadOrdersList();
        }

        private async Task<List<SelectListItem>> LoadUsersList()
        {
            var json = await _client.GetStringAsync("Payment/dropdown/users");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(json) ?? new List<UserModel>();

            return users.Select(u => new SelectListItem
            {
                Value = u.UserId.ToString(),
                Text = u.FullName
            }).ToList();
        }

        private async Task<List<SelectListItem>> LoadOrdersList()
        {
            var json = await _client.GetStringAsync("Payment/dropdown/orders");
            var orders = JsonConvert.DeserializeObject<List<OrderModel>>(json) ?? new List<OrderModel>();

            return orders.Select(o => new SelectListItem
            {
                Value = o.OrderId.ToString(),
                Text = $"#{o.OrderId} - {o.Status}"
            }).ToList();
        }
    }
}
