using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Models;
using API_CM.Models;

namespace MVC_CM.Controllers
{
    public class WaitlistController : BaseController
    {
        private readonly HttpClient _client;

        public WaitlistController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
           : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        //public async Task<IActionResult> Index()
        //{
        //    var response = await _client.GetAsync("Waitlist/GetAll");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var json = await response.Content.ReadAsStringAsync();
        //        var waitlists = JsonConvert.DeserializeObject<List<WaitlistModel>>(json) ?? new();

        //        var usersRes = await _client.GetAsync("Waitlist/dropdown/users");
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

            // 🔗 Call API with pagination
            var response = await _client.GetAsync($"Waitlist/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
                return View(new PaginatedResponseModel<WaitlistModel>());

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<WaitlistModel>>(json) ?? new();

            // 🔗 Fetch users for relation
            var usersRes = await _client.GetAsync("Waitlist/dropdown/users");
            var usersJson = await usersRes.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

            foreach (var w in paginatedData.Data)
            {
                w.User = users.FirstOrDefault(x => x.UserId == w.UserId);
            }

            // ✅ Dropdown for filters or add/edit
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData);
        }

        public async Task<IActionResult> Index1(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // 🔗 Call API with pagination
            var response = await _client.GetAsync($"Waitlist/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
                return View(new PaginatedResponseModel<WaitlistModel>());

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<WaitlistModel>>(json) ?? new();

            // 🔗 Fetch users for relation
            var usersRes = await _client.GetAsync("Waitlist/dropdown/users");
            var usersJson = await usersRes.Content.ReadAsStringAsync();
            var users = JsonConvert.DeserializeObject<List<UserModel>>(usersJson) ?? new();

            foreach (var w in paginatedData.Data)
            {
                w.User = users.FirstOrDefault(x => x.UserId == w.UserId);
            }

            // ✅ Dropdown for filters or add/edit
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData);
        }


        public async Task<IActionResult> AddEdit(int? id)
        {
            var model = new WaitlistModel();
            await LoadUsers();

            if (id.HasValue && id > 0)
            {
                var res = await _client.GetAsync($"Waitlist/{id}");
                if (!res.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Record not found.";
                    return RedirectToAction("Index");
                }

                var json = await res.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<WaitlistModel>(json);
                await LoadUsers(model.UserId);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(WaitlistModel model)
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

                if (model.WaitlistId == 0)
                    response = await _client.PostAsync("Waitlist/Add", content);
                else
                    response = await _client.PutAsync($"Waitlist/{model.WaitlistId}", content);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Save failed.";
                    await LoadUsers(model.UserId);
                    return View(model);
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
                await LoadUsers(model.UserId);
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Waitlist/{id}");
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
                var response = await _client.DeleteAsync($"Waitlist/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        private async Task LoadUsers(int? selectedId = null)
        {
            var response = await _client.GetStringAsync("Waitlist/dropdown/users");
            var users = JsonConvert.DeserializeObject<List<UserModel>>(response);
            ViewBag.Users = new SelectList(users, "UserId", "FullName", selectedId);
        }
    }
}
