using System.Text;
using System.Xml;
using Microsoft.AspNetCore.Mvc;
using API_CM.Models;
using Newtonsoft.Json;


namespace MVC_CM.Controllers
{
    public class UserTypeController : BaseController
    {
        private readonly HttpClient _client;

        public UserTypeController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
           : base(httpClientFactory, httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7299/api/");
        }

        public async Task<IActionResult> Index()
        {
            var response = await _client.GetAsync("UserType");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<UserTypeModel>>(json);
            return View(list);
        }

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"UserType/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Cannot delete. It may have related users.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error occurred while deleting: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> AddEdit(int id = 0)
        {
            //await LoadUserTypes();
            UserTypeModel userType;

            if (id == null || id == 0)
            {
                userType = new UserTypeModel();
            }
            else
            {
                var response = await _client.GetAsync($"UserType/{id}");
                if (!response.IsSuccessStatusCode) return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                userType = JsonConvert.DeserializeObject<UserTypeModel>(json);
            }

            return View(userType);
        }

        [HttpPost]
        public async Task<IActionResult> AddEdit(UserTypeModel userType)
        {
            if (!ModelState.IsValid)
            {
                //await LoadUserTypes(userType.UserTypeId);
                return View(userType);
            }

            StringContent content = new StringContent(
                JsonConvert.SerializeObject(userType), Encoding.UTF8, "application/json");

            HttpResponseMessage response;

            if (userType.UserTypeId == 0)
            {
                response = await _client.PostAsync("UserType", content);
            }
            else
            {
                response = await _client.PutAsync($"UserType/{userType.UserTypeId}", content);
            }

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Saved successfully!";
                return RedirectToAction("Index");
            }

            TempData["Error"] = "Error occurred while saving.";
            return View(userType);
        }

        //private async Task LoadUserTypes(int? selectedId = null)
        //{
        //    var response = await _client.GetAsync("UserType");
        //    if (response.IsSuccessStatusCode)
        //    {
        //        var json = await response.Content.ReadAsStringAsync();
        //        var list = JsonConvert.DeserializeObject<List<UserTypeModel>>(json);
        //        ViewBag.UserTypes = new SelectList(list, "UserTypeId", "UserTypeName", selectedId);
        //    }
        //    else
        //    {
        //        ViewBag.UserTypes = new SelectList(Enumerable.Empty<SelectListItem>());
        //    }
        //}
    }
}
