using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Models;
using API_CM.Models;

namespace MVC_CM.Controllers
{
    public class ReservationController : BaseController
    {
        private readonly HttpClient _client;

        public ReservationController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        #region Index + Filter

        //public async Task<IActionResult> Index()
        //{
        //    var response = await _client.GetAsync("Reservations/GetAll");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var json = await response.Content.ReadAsStringAsync();
        //        var items = JsonConvert.DeserializeObject<List<ReservationModel>>(json) ?? new();

        //        var users = await LoadUsersList();
        //        foreach (var item in items)
        //            item.User = users.FirstOrDefault(x => x.UserId == item.UserId);

        //        ViewBag.Users = new SelectList(users, "UserId", "FullName");
        //        return View(items);
        //    }

        //    return View(new List<ReservationModel>());
        //}

        public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ? Call API with pagination
            var response = await _client.GetAsync($"Reservations/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
                return View(new PaginatedResponseModel<ReservationModel>());

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<ReservationModel>>(json) ?? new();

            // ? Load related users
            var users = await LoadUsersList();
            foreach (var item in paginatedData.Data)
            {
                item.User = users.FirstOrDefault(u => u.UserId == item.UserId);
            }

            // ? Dropdown for filters
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData);
        }

        public async Task<IActionResult> Index1(int page = 1, int pageSize = 5)
        {
            AddJwtToken();

            // ? Call API with pagination
            var response = await _client.GetAsync($"Reservations/GetAll?page={page}&pageSize={pageSize}");
            if (!response.IsSuccessStatusCode)
                return View(new PaginatedResponseModel<ReservationModel>());

            var json = await response.Content.ReadAsStringAsync();
            var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<ReservationModel>>(json) ?? new();

            // ? Load related users
            var users = await LoadUsersList();
            foreach (var item in paginatedData.Data)
            {
                item.User = users.FirstOrDefault(u => u.UserId == item.UserId);
            }

            // ? Dropdown for filters
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            return View(paginatedData);
        }



        #endregion

        #region Add/Edit

        public async Task<IActionResult> AddEdit(int? id)
        {
            var model = new ReservationModel();
            var users = await LoadUsersList();
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            if (id != null && id > 0)
            {
                var response = await _client.GetAsync($"Reservations/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Reservation not found.";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<ReservationModel>(json);
            }

            return View(model);
        }

        public async Task<IActionResult> AddEdit2(int? id)
        {
            var model = new ReservationModel();
            var users = await LoadUsersList();
            ViewBag.Users = new SelectList(users, "UserId", "FullName");

            if (id != null && id > 0)
            {
                var response = await _client.GetAsync($"Reservations/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Reservation not found.";
                    return RedirectToAction("Index");
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<ReservationModel>(json);
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(ReservationModel model)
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
                if (model.ReservationId == 0)
                    response = await _client.PostAsync("Reservations/Add", content);
                else
                    response = await _client.PutAsync($"Reservations/{model.ReservationId}", content);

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

        [HttpPost]
        public async Task<IActionResult> AddEdit2(ReservationModel model)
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
                if (model.ReservationId == 0)
                    response = await _client.PostAsync("Reservations/Add", content);
                else
                    response = await _client.PutAsync($"Reservations/{model.ReservationId}", content);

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
                var response = await _client.DeleteAsync($"Reservations/{id}");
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
                var response = await _client.DeleteAsync($"Reservations/{id}");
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
            var response = await _client.GetStringAsync("Reservations/dropdown/users");
            return JsonConvert.DeserializeObject<List<UserModel>>(response) ?? new();
        }

        #endregion
    }
}
