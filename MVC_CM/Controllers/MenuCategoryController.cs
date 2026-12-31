

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Models;
using API_CM.Models;

namespace MVC_CM.Controllers
{
    public class MenuCategoryController : BaseController
    {
        private readonly HttpClient _client;

        public MenuCategoryController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        #region Index + Filter

        //public async Task<IActionResult> Index()
        //{
        //    var response = await _client.GetAsync("MenuCategory/GetAll");
        //    if (!response.IsSuccessStatusCode)
        //        return View(new List<MenuCategoryModel>());

        //    var json = await response.Content.ReadAsStringAsync();
        //    var categories = JsonConvert.DeserializeObject<List<MenuCategoryModel>>(json) ?? new List<MenuCategoryModel>();

        //    var usersRes = await _client.GetAsync("MenuCategory/dropdown/users");
        //    var usersJson = await usersRes.Content.ReadAsStringAsync();
        //    var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new List<UserModel>();

        //    foreach (var cat in categories)
        //        cat.User = users.FirstOrDefault(u => u.UserId == cat.UserId);

        //    ViewBag.Users = users;
        //    return View(categories); // ✅ Always a list
        //}

        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ✅ Call API with pagination params
            var response = await _client.GetAsync($"MenuCategory/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load menu categories.";
                return View(new PaginatedResponseModel<MenuCategoryModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<MenuCategoryModel>>(json) ?? new();

            // ✅ Load users for matching
            var usersRes = await _client.GetAsync("MenuCategory/dropdown/users");
            var usersJson = await usersRes.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

            foreach (var cat in paginatedData.Data)
                cat.User = users.FirstOrDefault(u => u.UserId == cat.UserId);

            // ✅ Dropdown list for filters
            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Value = u.UserId.ToString(),
                Text = u.FullName
            }).ToList();

            return View(paginatedData); // ✅ return pagination-aware object
        }


        #endregion

        #region Add/Edit

        public async Task<IActionResult> AddEdit(int? id)
        {
            AddJwtToken();
            var model = new MenuCategoryModel();
            await LoadUsers();

            if (id.HasValue && id > 0)
            {
                var response = await _client.GetAsync($"MenuCategory/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    model = JsonConvert.DeserializeObject<MenuCategoryModel>(json);
                }
                await LoadUsers(model.UserId);
            }

            // ✅ Return AddEdit.cshtml
            return View("AddEdit", model);
        }


        [HttpPost]
        public async Task<IActionResult> AddEdit(MenuCategoryModel model)
        {
            AddJwtToken();
            if (!ModelState.IsValid)
            {
                await LoadUsers(model.UserId);
                // ✅ Return AddEdit.cshtml
                return View("AddEdit", model);
            }

            if (model.MenuCategoryId == 0)
                model.CreatedAt = DateTime.UtcNow;

            var json = JsonConvert.SerializeObject(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response;

            if (model.MenuCategoryId == 0)
                response = await _client.PostAsync("MenuCategory/Add", content);
            else
                response = await _client.PutAsync($"MenuCategory/{model.MenuCategoryId}", content);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Save failed.";
                await LoadUsers(model.UserId);
                return View("AddEdit", model); // ✅ Return correct view
            }

            return RedirectToAction("Index");
        }



        #endregion

        #region Delete

        public async Task<IActionResult> Delete(int id)
        {
            AddJwtToken();
            try
            {
                var response = await _client.DeleteAsync($"MenuCategory/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMany(List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                TempData["Error"] = "No items selected.";
                return RedirectToAction("Index");
            }

            var response = await _client.PostAsJsonAsync("MenuCategory/DeleteMany", ids);
            if (response.IsSuccessStatusCode)
                TempData["Success"] = "Selected categories deleted.";
            else
                TempData["Error"] = "Failed to delete categories.";

            return RedirectToAction("Index");
        }

        #endregion

        #region Details

        public async Task<IActionResult> Details(int id)
        {
            AddJwtToken();
            var response = await _client.GetAsync($"MenuCategory/{id}");
            if (!response.IsSuccessStatusCode)
                return Content("Error loading details.");

            var json = await response.Content.ReadAsStringAsync();
            var category = JsonConvert.DeserializeObject<MenuCategoryModel>(json);

            if (category != null)
            {
                var usersRes = await _client.GetAsync("MenuCategory/dropdown/users");
                var usersJson = await usersRes.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();
                category.User = users.FirstOrDefault(u => u.UserId == category.UserId);
            }

            return PartialView("_Detail", category);
        }

        #endregion

        #region Helper

        private async Task LoadUsers(int? selectedId = null)
        {
            AddJwtToken();
            var response = await _client.GetStringAsync("MenuCategory/dropdown/users");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(response) ?? new();
            ViewBag.Users = new SelectList(users, "UserId", "FullName", selectedId);
        }


        #endregion
    }
}

