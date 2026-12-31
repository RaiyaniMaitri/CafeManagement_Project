using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Models;
using API_CM.Models;

namespace MVC_CM.Controllers
{
    public class MenuItemController : BaseController
    {
        private readonly HttpClient _client;

        public MenuItemController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        #region Index + Filter

        //public async Task<IActionResult> Index()
        //{
        //    var response = await _client.GetAsync("MenuItem/GetAll");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var json = await response.Content.ReadAsStringAsync();
        //        var waitlists = JsonConvert.DeserializeObject<List<MenuItemModel>>(json) ?? new();

        //        var usersRes = await _client.GetAsync("MenuItem/dropdown/users");
        //        var usersJson = await usersRes.Content.ReadAsStringAsync();
        //        var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

        //        foreach (var w in waitlists)
        //        {
        //            w.User = users.FirstOrDefault(x => x.UserId == w.UserId);
        //        }

        //        ViewBag.Users = users;
        //        return View(waitlists);
        //    }

        //    return View(new List<WaitlistModel>());
        //}

        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ✅ Call API with pagination params
            var response = await _client.GetAsync($"MenuItem/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to load menu items.";
                return View(new PaginatedResponseModel<MenuItemModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<MenuItemModel>>(json) ?? new();

            // ✅ Load users
            var usersRes = await _client.GetAsync("MenuItem/dropdown/users");
            var usersJson = await usersRes.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

            // ✅ Load categories
            var catsRes = await _client.GetAsync("MenuItem/dropdown/menucategories");
            var catsJson = await catsRes.Content.ReadAsStringAsync();
            var categories = JsonConvert.DeserializeObject<List<MenuCategoryModel>>(catsJson) ?? new();

            // ✅ Attach user + category to each item
            foreach (var item in paginatedData.Data)
            {
                item.User = users.FirstOrDefault(x => x.UserId == item.UserId);
                item.MenuCategory = categories.FirstOrDefault(c => c.MenuCategoryId == item.MenuCategoryId);
            }

            // ✅ Dropdowns for filters
            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Value = u.UserId.ToString(),
                Text = u.FullName
            }).ToList();

            ViewBag.MenuCategories = categories.Select(c => new SelectListItem
            {
                Value = c.MenuCategoryId.ToString(),
                Text = c.MenuCategoryType
            }).ToList();

            return View(paginatedData); // ✅ Pagination-aware response
        }



        #endregion

        #region Add/Edit

        public async Task<IActionResult> AddEdit(int? id)
        {
            var model = new MenuItemModel();
            await LoadDropdowns();

            if (id.HasValue)
            {
                var response = await _client.GetAsync($"MenuItem/{id.Value}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Menu item not found.";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<MenuItemModel>(json);
                await LoadDropdowns(model.MenuCategoryId, model.UserId);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(MenuItemModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(model.MenuCategoryId, model.UserId);
                return View(model);
            }

            if (model.MenuItemId == 0)
                model.CreatedAt = DateTime.UtcNow;

            try
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                if (model.MenuItemId == 0)
                    response = await _client.PostAsync("MenuItem/Add", content);
                else
                    response = await _client.PutAsync($"MenuItem/{model.MenuItemId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"Save failed: {error}";
                    await LoadDropdowns(model.MenuCategoryId, model.UserId);
                    return View(model);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to save item: {ex.Message}";
                await LoadDropdowns(model.MenuCategoryId, model.UserId);
                return View(model);
            }
        }

        #endregion

        #region Delete

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"MenuItem/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        #endregion

        #region Dropdown Helpers

        private async Task LoadDropdowns(int? selectedCategoryId = null, int? selectedUserId = null)
        {
            // Menu Categories
            var catResponse = await _client.GetStringAsync("MenuItem/dropdown/menucategories");
            var categories = JsonConvert.DeserializeObject<List<MenuCategoryModel>>(catResponse);
            ViewBag.MenuCategories = new SelectList(categories, "MenuCategoryId", "MenuCategoryType", selectedCategoryId);

            // Users
            var userResponse = await _client.GetStringAsync("MenuItem/dropdown/users");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(userResponse);
            ViewBag.Users = new SelectList(users, "UserId", "FullName", selectedUserId);
        }

        #endregion
    }
}
