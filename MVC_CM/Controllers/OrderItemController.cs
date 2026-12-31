using API_CM.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_CM.Controllers;
using Newtonsoft.Json;
using System.Text;

public class OrderItemController : BaseController
{
    private readonly HttpClient _client;

    public OrderItemController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
            : base(httpClientFactory, httpContextAccessor)
    {
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri("https://localhost:7299/api/");
    }

    //public async Task<IActionResult> Index()
    //{
    //    var response = await _client.GetAsync("OrderItems/GetAll");
    //    if (!response.IsSuccessStatusCode)
    //        return View(new List<OrderItemModel>());

    //    var json = await response.Content.ReadAsStringAsync();
    //    var items = JsonConvert.DeserializeObject<List<OrderItemModel>>(json) ?? new();

    //    var users = await GetUsers();
    //    var menuItems = await GetMenuItems();
    //    var orders = await GetOrders();

    //    foreach (var item in items)
    //    {
    //        item.User = users.FirstOrDefault(u => u.UserId == item.UserId);
    //        item.MenuItem = menuItems.FirstOrDefault(m => m.MenuItemId == item.MenuItemId);
    //        item.Order = orders.FirstOrDefault(o => o.OrderId == item.OrderId);
    //    }

    //    ViewBag.Users = users;
    //    ViewBag.MenuItems = menuItems;
    //    ViewBag.Orders = orders;

    //    return View(items);
    //}

    public async Task<IActionResult> Index(int page = 1, int pageSize = 5)
    {
        AddJwtToken();

        // ✅ Call API with pagination
        var response = await _client.GetAsync($"OrderItems/GetAll?page={page}&pageSize={pageSize}");
        if (!response.IsSuccessStatusCode)
            return View(new PaginatedResponseModel<OrderItemModel>());

        var json = await response.Content.ReadAsStringAsync();
        var paginatedData = JsonConvert.DeserializeObject<PaginatedResponseModel<OrderItemModel>>(json) ?? new();

        // ✅ Load related data
        var users = await GetUsers();
        var menuItems = await GetMenuItems();
        var orders = await GetOrders();

        // ✅ Map related entities
        foreach (var item in paginatedData.Data)
        {
            item.User = users.FirstOrDefault(u => u.UserId == item.UserId);
            item.MenuItem = menuItems.FirstOrDefault(m => m.MenuItemId == item.MenuItemId);
            item.Order = orders.FirstOrDefault(o => o.OrderId == item.OrderId);
        }

        // ✅ Pass lists to view for dropdowns/filters
        ViewBag.Users = users;
        ViewBag.MenuItems = menuItems;
        ViewBag.Orders = orders;

        return View(paginatedData); // return paginated data instead of list
    }


    public async Task<IActionResult> AddEdit(int? id)
    {
        await LoadDropdowns();

        if (id == null)
            return View(new OrderItemModel());

        var response = await _client.GetAsync($"OrderItems/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var model = JsonConvert.DeserializeObject<OrderItemModel>(json);

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddEdit(OrderItemModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdowns();
            return View(model);
        }

        var json = JsonConvert.SerializeObject(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response;
        if (model.OrderItemId == 0)
            response = await _client.PostAsync("OrderItems/Add", content);
        else
            response = await _client.PutAsync($"OrderItems/{model.OrderItemId}", content);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] = "Save failed.";
            await LoadDropdowns();
            return View(model);
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _client.DeleteAsync($"OrderItems/{id}");
        return RedirectToAction("Index");
    }

    private async Task LoadDropdowns()
    {
        var users = await GetUsers();
        var menuItems = await GetMenuItems();
        var orders = await GetOrders();

        ViewBag.Users = new SelectList(users, "UserId", "FullName");
        ViewBag.MenuItems = new SelectList(menuItems, "MenuItemId", "Name");
        ViewBag.Orders = new SelectList(orders, "OrderId", "OrderId"); // Or a display property if available
    }

    private async Task<List<UserModel>> GetUsers()
    {
        var res = await _client.GetStringAsync("OrderItems/dropdown/users");
        return JsonConvert.DeserializeObject<List<UserModel>>(res) ?? new();
    }

    private async Task<List<MenuItemModel>> GetMenuItems()
    {
        var res = await _client.GetStringAsync("OrderItems/dropdown/menuitems");
        return JsonConvert.DeserializeObject<List<MenuItemModel>>(res) ?? new();
    }

    private async Task<List<OrderModel>> GetOrders()
    {
        var res = await _client.GetStringAsync("OrderItems/dropdown/orders");
        return JsonConvert.DeserializeObject<List<OrderModel>>(res) ?? new();
    }
}
