using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using API_CM.Models;

namespace MVC_CM.Controllers
{
    public class OrderController : BaseController
    {
        private readonly HttpClient _client;

        public OrderController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        #region Index + Filter

        //public async Task<IActionResult> Index()
        //{
        //    var response = await _client.GetAsync("Order/GetAll");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var json = await response.Content.ReadAsStringAsync();
        //        var items = JsonConvert.DeserializeObject<List<OrderModel>>(json) ?? new();

        //        var users = await LoadUsersList();
        //        foreach (var item in items)
        //            item.User = users.FirstOrDefault(x => x.UserId == item.UserId);

        //        ViewBag.Users = new SelectList(users, "UserId", "FullName");
        //        return View(items);
        //    }

        //    return View(new List<OrderModel>());
        //}

        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ✅ Call API with pagination params
            var response = await _client.GetAsync($"Order/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load orders.";
                return View(new PaginatedResponseModel<OrderModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<OrderModel>>(json) ?? new();

            int pendingCount = paginatedData.Data.Count(o => o.Status == "Pending");
            ViewBag.PendingCount = pendingCount;

            // ✅ Load users
            var users = await LoadUsersList();

            // ✅ Match user with each order
            foreach (var item in paginatedData.Data)
            {
                item.User = users.FirstOrDefault(x => x.UserId == item.UserId);
            }

            // ✅ Pass users to View for dropdowns/filters
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData); // ✅ return paginated response
        }

        public async Task<IActionResult> Index1(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ✅ Call API with pagination params
            var response = await _client.GetAsync($"Order/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load orders.";
                return View(new PaginatedResponseModel<OrderModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<OrderModel>>(json) ?? new();

            int pendingCount = paginatedData.Data.Count(o => o.Status == "Pending");
            ViewBag.PendingCount = pendingCount;

            // ✅ Load users
            var users = await LoadUsersList();

            // ✅ Match user with each order
            foreach (var item in paginatedData.Data)
            {
                item.User = users.FirstOrDefault(x => x.UserId == item.UserId);
            }

            // ✅ Pass users to View for dropdowns/filters
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData); // ✅ return paginated response
        }


        #endregion

        #region Add/Edit

        public async Task<IActionResult> AddEdit(int? id)
        {
            var model = new OrderModel();
            var users = await LoadUsersList();
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            if (id != null && id > 0)
            {
                var response = await _client.GetAsync($"Order/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<OrderModel>(json);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(OrderModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(await LoadUsersList(), "UserId", "FullName", model.UserId);
                return View(model);
            }

            try
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                if (model.OrderId == 0)
                    response = await _client.PostAsync("Order/Add", content);
                else
                    response = await _client.PutAsync($"Order/{model.OrderId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = $"Save failed: {response.ReasonPhrase}";
                    ViewBag.Users = new SelectList(await LoadUsersList(), "UserId", "FullName", model.UserId);
                    return View(model);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Save error: {ex.Message}";
                ViewBag.Users = new SelectList(await LoadUsersList(), "UserId", "FullName", model.UserId);
                return View(model);
            }
        }

        #endregion

        #region Delete

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Order/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete2(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Order/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        #endregion

        #region Helpers

        private async Task<List<UserModel>> LoadUsersList()
        {
            var response = await _client.GetStringAsync("Order/dropdown/users");
            return JsonConvert.DeserializeObject<List<UserModel>>(response) ?? new();
        }

        #endregion
    }
}
