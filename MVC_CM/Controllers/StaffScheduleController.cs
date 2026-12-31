using API_CM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_CM.Controllers;
using Newtonsoft.Json;
using System.Text;

public class StaffScheduleController : BaseController
{
    private readonly HttpClient _client;

    public StaffScheduleController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
           : base(httpClientFactory, httpContextAccessor)
    {
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri("https://localhost:7299/api/");
    }

    //public async Task<IActionResult> Index()
    //{
    //    var response = await _client.GetAsync("StaffSchedule/GetAll");
    //    if (response.IsSuccessStatusCode)
    //    {
    //        var json = await response.Content.ReadAsStringAsync();
    //        var schedules = JsonConvert.DeserializeObject<List<StaffScheduleModel>>(json) ?? new();

    //        var userResponse = await _client.GetAsync("StaffSchedule/dropdown/user");
    //        var userJson = await userResponse.Content.ReadAsStringAsync();
    //        var users = JsonConvert.DeserializeObject<List<UserModel>>(userJson) ?? new();

    //        foreach (var schedule in schedules)
    //        {
    //            schedule.Staff = users.FirstOrDefault(u => u.UserId == schedule.StaffId);
    //        }

    //        ViewBag.Users = users;
    //        return View(schedules);
    //    }

    //    return View(new List<StaffScheduleModel>());
    //}

    public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
    {
        AddJwtToken();

        // ✅ Call API with pagination
        var response = await _client.GetAsync($"StaffSchedule/GetAll?page={page}&pageSize={pageSize}");
        if (!response.IsSuccessStatusCode)
            return View(new PaginatedResponseModel<StaffScheduleModel>());

        var json = await response.Content.ReadAsStringAsync();
        var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<StaffScheduleModel>>(json) ?? new();

        // ✅ Fetch users for StaffId → Staff mapping
        var userResponse = await _client.GetAsync("StaffSchedule/dropdown/user");
        var userJson = await userResponse.Content.ReadAsStringAsync();
        var users = JsonConvert.DeserializeObject<List<UserModel>>(userJson) ?? new();

        foreach (var schedule in paginatedData.Data)
        {
            schedule.Staff = users.FirstOrDefault(u => u.UserId == schedule.StaffId);
        }

        // ✅ Dropdown for filters
        ViewBag.Users = new SelectList(users, "UserId", "FullName");

        return View(paginatedData);
    }



    public async Task<IActionResult> AddEdit(int? id)
    {
        await LoadUsers();

        if (id == null)
            return View(new StaffScheduleModel());

        var response = await _client.GetAsync($"StaffSchedule/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var schedule = JsonConvert.DeserializeObject<StaffScheduleModel>(json);

        return View(schedule);
    }

    [HttpPost]
    public async Task<IActionResult> AddEdit(StaffScheduleModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadUsers();
            return View(model);
        }

        var json = JsonConvert.SerializeObject(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        if (model.ScheduleId == 0)
            response = await _client.PostAsync("StaffSchedule/Add", content);
        else
            response = await _client.PutAsync($"StaffSchedule/{model.ScheduleId}", content);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Save failed.";
            await LoadUsers();
            return View(model);
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _client.DeleteAsync($"StaffSchedule/{id}");
        return RedirectToAction("Index");
    }

    private async Task LoadUsers()
    {
        var response = await _client.GetStringAsync("StaffSchedule/dropdown/user");
        var users = JsonConvert.DeserializeObject<List<UserModel>>(response);
        ViewBag.Users = new SelectList(users, "UserId", "FullName");
    }
}
