using API_CM.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using MVC_CM.Controllers;

public class UserController : BaseController
{
    private readonly HttpClient _client;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
           : base(httpClientFactory, httpContextAccessor)
    {
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri("https://localhost:7299/api/");
    }

    private void AddJwtToken()
    {
        var token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
        if (!string.IsNullOrEmpty(token))
        {
            _client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
    }

    //public async Task<IActionResult> Index(string? name, string? email, string? phone, int? userTypeId, DateTime? createdDate)
    //{
    //    // Prepare query string for filters
    //    var queryParams = new List<string>();
    //    if (!string.IsNullOrWhiteSpace(name)) queryParams.Add($"name={Uri.EscapeDataString(name)}");
    //    if (!string.IsNullOrWhiteSpace(email)) queryParams.Add($"email={Uri.EscapeDataString(email)}");
    //    if (!string.IsNullOrWhiteSpace(phone)) queryParams.Add($"phone={Uri.EscapeDataString(phone)}");
    //    if (userTypeId.HasValue) queryParams.Add($"userTypeId={userTypeId.Value}");
    //    if (createdDate.HasValue) queryParams.Add($"createdDate={createdDate.Value:yyyy-MM-dd}");

    //    var queryString = queryParams.Any() ? "Filter?" + string.Join("&", queryParams) : "GetAll";

    //    // 🔗 Call API (Filter or GetAll based on filters)
    //    var response = await _client.GetAsync($"User/{queryString}");
    //    if (response.IsSuccessStatusCode)
    //    {
    //        var json = await response.Content.ReadAsStringAsync();
    //        var users = JsonConvert.DeserializeObject<List<UserModel>>(json);

    //        // Fetch user types
    //        var typeRes = await _client.GetAsync("User/dropdown/usertypes");
    //        var typeJson = await typeRes.Content.ReadAsStringAsync();
    //        var types = JsonConvert.DeserializeObject<List<UserTypeModel>>(typeJson);

    //        foreach (var user in users)
    //        {
    //            user.UserType = types.FirstOrDefault(t => t.UserTypeId == user.UserTypeId);
    //        }

    //        // ViewBag for dropdown
    //        ViewBag.UserTypes = types.Select(t => new SelectListItem
    //        {
    //            Value = t.UserTypeId.ToString(),
    //            Text = t.UserTypeName
    //        }).ToList();

    //        return View(users);
    //    }

    //    return View(new List<UserModel>());
    //}

    public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
    {
        AddJwtToken();

        // 🔗 Call API with pagination
        var response = await _client.GetAsync($"User/GetAll?page={page}&pageSize={pageSize}");
        if (!response.IsSuccessStatusCode)
            return View(new PaginatedResponseModel<UserModel>());

        var json = await response.Content.ReadAsStringAsync();
        var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<UserModel>>(json) ?? new();

        // Fetch user types
        var typeRes = await _client.GetAsync("User/dropdown/usertypes");
        var typeJson = await typeRes.Content.ReadAsStringAsync();
        var types = JsonConvert.DeserializeObject<List<UserTypeModel>>(typeJson) ?? new();

        foreach (var user in paginatedData.Data)
        {
            user.UserType = types.FirstOrDefault(t => t.UserTypeId == user.UserTypeId);
        }

        // ViewBag for dropdown
        ViewBag.UserTypes = types.Select(t => new SelectListItem
        {
            Value = t.UserTypeId.ToString(),
            Text = t.UserTypeName
        }).ToList();

        return View(paginatedData);
    }


    public async Task<IActionResult> AddEdit(int? id)
    {
        await LoadUserTypes();

        if (id == null)
            return View(new UserModel());

        var response = await _client.GetAsync($"User/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var user = JsonConvert.DeserializeObject<UserModel>(json);
        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> AddEdit(UserModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadUserTypes();
            return View(model);
        }

        var json = JsonConvert.SerializeObject(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;

        if (model.UserId == 0)
            response = await _client.PostAsync("User/Add", content);
        else
            response = await _client.PutAsync($"User/{model.UserId}", content);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Save failed.";
            await LoadUserTypes();
            return View(model);
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _client.DeleteAsync($"User/{id}");
        return RedirectToAction("Index");
    }

    private async Task LoadUserTypes()
    {
        var response = await _client.GetStringAsync("User/dropdown/usertypes");
        var types = JsonConvert.DeserializeObject<List<UserTypeModel>>(response);
        ViewBag.UserTypes = new SelectList(types, "UserTypeId", "UserTypeName");
    }
}
