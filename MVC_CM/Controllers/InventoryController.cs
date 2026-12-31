using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Models;
using API_CM.Models;

namespace MVC_CM.Controllers
{
    public class InventoryController : BaseController
    {
        private readonly HttpClient _client;

        public InventoryController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        #region Index + Filter

        // ✅ GET: All Inventories
        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            var response = await _client.GetAsync($"Inventory/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load inventory.";
                await LoadUsers();
                return View(new PaginatedResponseModel<InventoryModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<InventoryModel>>(json) ?? new();

            // load users
            var usersResponse = await _client.GetAsync("Inventory/dropdown/users");
            var usersJson = await usersResponse.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

            foreach (var inv in paginatedData.Data)
            {
                inv.User = users.FirstOrDefault(u => u.UserId == inv.UserId);
            }

            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData);
        }



        #endregion

        #region Add/Edit

        // ✅ GET
        public async Task<IActionResult> AddEdit(int? id)
        {
            var model = new InventoryModel();
            await LoadUsers();

            if (id != null && id > 0)
            {
                var response = await _client.GetAsync($"Inventory/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Item not found.";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<InventoryModel>(json);
                await LoadUsers(model.UserId);
            }

            return View(model);
        }

        // ✅ POST
        [HttpPost]
        public async Task<IActionResult> AddEdit(InventoryModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadUsers(model.UserId);
                return View(model);
            }

            try
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response;

                if (model.InventoryId == 0)
                    response = await _client.PostAsync("Inventory/Add", content);
                else
                    response = await _client.PutAsync($"Inventory/{model.InventoryId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = $"Save failed: {response.ReasonPhrase}";
                    await LoadUsers(model.UserId);
                    return View(model);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Save error: {ex.Message}";
                await LoadUsers(model.UserId);
                return View(model);
            }
        }

        #endregion

        #region Delete

        // ✅ Delete
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Inventory/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        #endregion

        #region Helper: LoadUsers

        private async Task LoadUsers(int? selectedId = null)
        {
            var response = await _client.GetStringAsync("Inventory/dropdown/users");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(response);
            ViewBag.Users = new SelectList(users, "UserId", "FullName", selectedId);
        }

        #endregion
    }
}
