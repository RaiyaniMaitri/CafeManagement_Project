using API_CM.Models;
using Microsoft.AspNetCore.Mvc;
using MVC_CM.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;

public class AdminController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AdminController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IActionResult> Index() // <-- must be Index
    {
        var model = await GetDashboardData();
        return View(model); // will render Index.cshtml
    }

    private async Task<AdminDashboardViewModel> GetDashboardData()
    {
        var model = new AdminDashboardViewModel();
        var client = _httpClientFactory.CreateClient();
        var token = _httpContextAccessor.HttpContext?.Session.GetString("JWTToken");
        if (!string.IsNullOrEmpty(token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Fetch menu items
        var menuResponse = await client.GetAsync("https://localhost:7299/api/MenuItem/GetAll");
        var menuJson = await menuResponse.Content.ReadAsStringAsync();
        var menu = JsonConvert.DeserializeObject<PaginatedResponseModel<MenuItemModel>>(menuJson)?.Data ?? new List<MenuItemModel>();

        // Fetch orders
        var ordersResponse = await client.GetAsync("https://localhost:7299/api/Order/GetAll");
        var ordersJson = await ordersResponse.Content.ReadAsStringAsync();
        var orders = JsonConvert.DeserializeObject<PaginatedResponseModel<OrderModel>>(ordersJson)?.Data ?? new List<OrderModel>();

        // Fetch order items
        var orderItemsResponse = await client.GetAsync("https://localhost:7299/api/OrderItems/GetAll");
        var orderItemsJson = await orderItemsResponse.Content.ReadAsStringAsync();
        var orderItems = JsonConvert.DeserializeObject<PaginatedResponseModel<OrderItemModel>>(orderItemsJson)?.Data ?? new List<OrderItemModel>();

        model.AvailableDishes = menu.Count;
        model.TotalOrders = orders.Count;
        model.TotalSales = orders.Where(o => o.Status == "Completed").Sum(o => o.TotalAmount ?? 0);
        model.TotalProfit = orderItems.Sum(oi =>
        {
            var mi = menu.FirstOrDefault(m => m.MenuItemId == oi.MenuItemId);
            var cost = mi?.Cost ?? 0;
            return ((oi.Price ?? 0) - cost) * (oi.Quantity ?? 0);
        });

        // Last 12 months
        var months = Enumerable.Range(0, 12).Select(i => DateTime.Now.AddMonths(-11 + i)).ToList();
        model.Months = months.Select(m => m.ToString("MMM")).ToList();
        model.RevenueData = months.Select(m =>
            orders.Where(o => o.OrderedAt.HasValue
                              && o.OrderedAt.Value.Month == m.Month
                              && o.OrderedAt.Value.Year == m.Year
                              && o.Status == "Completed")
                  .Sum(o => o.TotalAmount ?? 0)
        ).ToList();

        model.PerformanceData = new List<int>
        {
            orders.Count(o => o.Status == "Completed"),
            orders.Count(o => o.Status == "Pending"),
            orders.Count(o => o.Status == "Cancelled")
        };

        model.RecentOrders = orders.OrderByDescending(o => o.OrderedAt).Take(5).Select(o =>
        {
            var firstItem = orderItems.FirstOrDefault(oi => oi.OrderId == o.OrderId);
            return new RecentOrderItem
            {
                OrderId = o.OrderId,
                ItemName = firstItem?.MenuItem?.Name ?? "—",
                Price = firstItem?.Price ?? o.TotalAmount ?? 0,
                Status = o.Status,
                OrderDate = o.OrderedAt
            };
        }).ToList();

        return model;
    }
}
