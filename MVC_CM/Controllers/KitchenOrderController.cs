using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Models;
using API_CM.Models;
using Newtonsoft.Json.Linq;

namespace MVC_CM.Controllers
{
    public class KitchenOrderController : BaseController
    {
        private readonly HttpClient _client;

        public KitchenOrderController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        #region Index + Filter

        //public async Task<IActionResult> Index()
        //{
        //    var response = await _client.GetAsync("KitchenOrder/GetAll");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var jsonData = await response.Content.ReadAsStringAsync();
        //        var jObject = JObject.Parse(jsonData);
        //        var orders = jObject["data"].ToObject<List<KitchenOrderModel>>() ?? new List<KitchenOrderModel>();


        //        // Fetch users and orders for matching
        //        var usersRes = await _client.GetAsync("KitchenOrder/dropdown/users");
        //        var usersJson = await usersRes.Content.ReadAsStringAsync();
        //        var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

        //        var orderRes = await _client.GetAsync("KitchenOrder/dropdown/orders");
        //        var orderJson = await orderRes.Content.ReadAsStringAsync();
        //        var allOrders = JsonConvert.DeserializeObject<List<OrderModel>>(orderJson) ?? new();

        //        // Match user and order for display
        //        foreach (var item in orders)
        //        {
        //            item.User = users.FirstOrDefault(x => x.UserId == item.UserId);
        //            item.Order = allOrders.FirstOrDefault(x => x.OrderId == item.OrderId);
        //        }

        //        // For filters
        //        ViewBag.Users = users.Select(u => new SelectListItem { Value = u.UserId.ToString(), Text = u.FullName }).ToList();
        //        ViewBag.Orders = allOrders.Select(o => new SelectListItem { Value = o.OrderId.ToString(), Text = o.OrderId.ToString() }).ToList();

        //        return View(orders);
        //    }

        //    return View(new List<KitchenOrderModel>());
        //}

        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ✅ Call API with pagination params
            var response = await _client.GetAsync($"KitchenOrder/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load kitchen orders.";
                return View(new PaginatedResponseModel<KitchenOrderModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<KitchenOrderModel>>(json) ?? new();

            // ✅ Fetch related dropdown data
            var usersRes = await _client.GetAsync("KitchenOrder/dropdown/users");
            var usersJson = await usersRes.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

            var orderRes = await _client.GetAsync("KitchenOrder/dropdown/orders");
            var orderJson = await orderRes.Content.ReadAsStringAsync();
            var allOrders = JsonConvert.DeserializeObject<List<OrderModel>>(orderJson) ?? new();

            // ✅ Match user & order for display
            foreach (var item in paginatedData.Data)
            {
                item.User = users.FirstOrDefault(x => x.UserId == item.UserId);
                item.Order = allOrders.FirstOrDefault(x => x.OrderId == item.OrderId);
            }

            // ✅ Set dropdowns for filters
            ViewBag.Users = users.Select(u => new SelectListItem { Value = u.UserId.ToString(), Text = u.FullName }).ToList();
            ViewBag.Orders = allOrders.Select(o => new SelectListItem { Value = o.OrderId.ToString(), Text = o.OrderId.ToString() }).ToList();

            return View(paginatedData); // ✅ Now returns paginated model instead of plain list
        }





        #endregion

        #region Add/Edit

        public async Task<IActionResult> AddEdit(int? id)
        {
            var model = new KitchenOrderModel();
            await LoadUsers();
            await LoadOrderDropdown();

            if (id != null && id > 0)
            {
                var response = await _client.GetAsync($"KitchenOrder/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Kitchen order not found.";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<KitchenOrderModel>(json);

                await LoadUsers(model.UserId);
                await LoadOrderDropdown(model.OrderId);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(KitchenOrderModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadUsers(model.UserId);
                await LoadOrderDropdown(model.OrderId);
                return View(model);
            }

            try
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response;

                if (model.KitchenOrderId == 0)
                    response = await _client.PostAsync("KitchenOrder/Add", content);
                else
                    response = await _client.PutAsync($"KitchenOrder/{model.KitchenOrderId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = $"Save failed: {response.ReasonPhrase}";
                    await LoadUsers(model.UserId);
                    await LoadOrderDropdown(model.OrderId);
                    return View(model);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Save error: {ex.Message}";
                await LoadUsers(model.UserId);
                await LoadOrderDropdown(model.OrderId);
                return View(model);
            }
        }

        #endregion

        #region Delete

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"KitchenOrder/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        #endregion

        #region Helpers: Users + Orders

        private async Task LoadUsers(int? selectedId = null)
        {
            var response = await _client.GetStringAsync("KitchenOrder/dropdown/users");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(response);
            ViewBag.Users = new SelectList(users, "UserId", "FullName", selectedId);
        }

        private async Task LoadOrderDropdown(int? selectedId = null)
        {
            var response = await _client.GetStringAsync("KitchenOrder/dropdown/orders");
            var orders = JsonConvert.DeserializeObject<List<OrderModel>>(response);
            ViewBag.Orders = new SelectList(orders, "OrderId", "OrderId", selectedId);
        }

        #endregion
    }
}
