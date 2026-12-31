using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using API_CM.Models;
using MVC_CM.Models;

public interface IDashboardService
{
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
    Task<CustomerDashboardViewModel> GetCustomerDashboardAsync();
    Task<MenuItemModel?> GetMenuItemByIdAsync(int id);
}

public class DashboardService : IDashboardService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly JsonSerializerOptions _opts = new() { PropertyNameCaseInsensitive = true };

    public DashboardService(IHttpClientFactory httpFactory)
    {
        _httpFactory = httpFactory;
    }

    //public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    //{
    //    var client = _httpFactory.CreateClient("API"); // ✅ fixed

    //    var menuJson = await client.GetStringAsync("MenuItem/GetAll");
    //    var menuResponse = JsonSerializer.Deserialize<ApiResponse<List<MenuItemModel>>>(menuJson, _opts);
    //    var menu = menuResponse?.Data ?? new();

    //    var ordersJson = await client.GetStringAsync("Order/GetAll");
    //    var ordersResponse = JsonSerializer.Deserialize<ApiResponse<List<OrderModel>>>(ordersJson, _opts);
    //    var orders = ordersResponse?.Data ?? new();

    //    var orderItemsJson = await client.GetStringAsync("OrderItems/GetAll");
    //    var orderItemsResponse = JsonSerializer.Deserialize<ApiResponse<List<OrderItemModel>>>(orderItemsJson, _opts);
    //    var orderItems = orderItemsResponse?.Data ?? new();

    //    var paymentsJson = await client.GetStringAsync("Payment/GetAll");
    //    var paymentsResponse = JsonSerializer.Deserialize<ApiResponse<List<PaymentModel>>>(paymentsJson, _opts);
    //    var payments = paymentsResponse?.Data ?? new();



    //    var model = new AdminDashboardViewModel
    //    {
    //        AvailableDishes = menu.Count(m => true),
    //        TotalOrders = orders.Count,
    //        TotalSales = orders
    //            .Where(o => string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase))
    //            .Sum(o => o.TotalAmount ?? 0m)
    //    };

    //    // Profit calculation
    //    if (menu.Any(m => m.GetType().GetProperty("Cost") != null))
    //    {
    //        decimal profit = 0m;
    //        foreach (var oi in orderItems)
    //        {
    //            var mi = menu.FirstOrDefault(m => m.MenuItemId == (oi.MenuItemId ?? 0));
    //            if (mi != null)
    //            {
    //                var costProp = mi.GetType().GetProperty("Cost");
    //                decimal cost = 0m;
    //                if (costProp != null)
    //                    cost = Convert.ToDecimal(costProp.GetValue(mi) ?? 0m);

    //                profit += ((oi.Price ?? 0m) - cost) * (oi.Quantity ?? 0);
    //            }
    //        }
    //        model.TotalProfit = profit;
    //    }
    //    else
    //    {
    //        model.TotalProfit = model.TotalSales * 0.20m;
    //    }

    //    // last 12 months revenue
    //    var now = DateTime.Now; 
    //    var months = Enumerable.Range(0, 12).Select(i => now.AddMonths(-11 + i)).ToList();
    //    model.Months = months.Select(m => m.ToString("MMM")).ToList();
    //    foreach (var order in orders)
    //    {
    //        Console.WriteLine($"ORDER: ID={order.OrderId}, Status={order.Status}, OrderedAt={order.OrderedAt}, Amount={order.TotalAmount}");
    //    }

    //    model.RevenueData = months.Select(mon =>
    //        orders.Where(o => o.OrderedAt.HasValue
    //                           && o.OrderedAt.Value.Year == mon.Year
    //                           && o.OrderedAt.Value.Month == mon.Month
    //                           && string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase))
    //              .Sum(o => o.TotalAmount ?? 0m)
    //    ).ToList();

    //    // performance data
    //    var completed = orders.Count(o => string.Equals(o.Status, "Completed", StringComparison.OrdinalIgnoreCase));
    //    var pending = orders.Count(o => string.Equals(o.Status, "Pending", StringComparison.OrdinalIgnoreCase));
    //    var cancelled = orders.Count(o => string.Equals(o.Status, "Cancelled", StringComparison.OrdinalIgnoreCase));
    //    model.PerformanceData = new List<int> { completed, pending, cancelled };

    //    // recent orders
    //    var recents = orders.OrderByDescending(o => o.OrderedAt).Take(5).ToList();
    //    foreach (var o in recents)
    //    {
    //        var firstItem = orderItems.FirstOrDefault(x => x.OrderId == o.OrderId);
    //        model.RecentOrders.Add(new RecentOrderItem
    //        {
    //            OrderId = o.OrderId,
    //            ItemName = firstItem?.MenuItem?.Name ?? "—",
    //            Price = firstItem?.Price ?? o.TotalAmount ?? 0m,
    //            Status = o.Status,
    //            OrderDate = o.OrderedAt
    //        });
    //    }

    //    return model;
    //}

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync()
    {
        var client = _httpFactory.CreateClient("API");

        // Fetch menu
        var menuJson = await client.GetStringAsync("MenuItem/GetAll");
        var menu = JsonSerializer.Deserialize<ApiResponse<List<MenuItemModel>>>(menuJson)?.Data ?? new List<MenuItemModel>();

        // Fetch orders
        var ordersJson = await client.GetStringAsync("Order/GetAll");
        var orders = JsonSerializer.Deserialize<ApiResponse<List<OrderModel>>>(ordersJson)?.Data ?? new List<OrderModel>();

        // Fetch order items
        var orderItemsJson = await client.GetStringAsync("OrderItems/GetAll");
        var orderItems = JsonSerializer.Deserialize<ApiResponse<List<OrderItemModel>>>(orderItemsJson)?.Data ?? new List<OrderItemModel>();

        var model = new AdminDashboardViewModel
        {
            AvailableDishes = menu.Count,
            TotalOrders = orders.Count,
            TotalSales = orders.Where(o => o.Status == "Completed").Sum(o => o.TotalAmount ?? 0),
            TotalProfit = orderItems.Sum(oi =>
            {
                var menuItem = menu.FirstOrDefault(m => m.MenuItemId == oi.MenuItemId);
                var cost = menuItem?.Cost ?? 0; // Make sure Cost exists in MenuItemModel
                return ((oi.Price ?? 0) - cost) * (oi.Quantity ?? 0);
            }),
            // Last 12 months
            Months = Enumerable.Range(0, 12)
                .Select(i => DateTime.Now.AddMonths(-11 + i).ToString("MMM"))
                .ToList(),
            RevenueData = Enumerable.Range(0, 12)
                .Select(i =>
                {
                    var month = DateTime.Now.AddMonths(-11 + i);
                    return orders
                        .Where(o => o.OrderedAt.HasValue
                                    && o.OrderedAt.Value.Month == month.Month
                                    && o.OrderedAt.Value.Year == month.Year
                                    && o.Status == "Completed")
                        .Sum(o => o.TotalAmount ?? 0);
                }).ToList(),
            PerformanceData = new List<int>
        {
            orders.Count(o => o.Status == "Completed"),
            orders.Count(o => o.Status == "Pending"),
            orders.Count(o => o.Status == "Cancelled")
        },
            RecentOrders = orders.OrderByDescending(o => o.OrderedAt).Take(5).Select(o =>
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
            }).ToList()
        };

        return model;
    }


    public async Task<CustomerDashboardViewModel> GetCustomerDashboardAsync()
    {
        var client = _httpFactory.CreateClient("API"); // ✅ fixed

        var catJson = await client.GetStringAsync("MenuCategory/GetAll");
        var catResponse = JsonSerializer.Deserialize<ApiResponse<List<MenuCategoryModel>>>(catJson, _opts);
        var cats = catResponse?.Data ?? new();

        var menuJson = await client.GetStringAsync("MenuItem/GetAll");
        var menuResponse = JsonSerializer.Deserialize<ApiResponse<List<MenuItemModel>>>(menuJson, _opts);
        var menu = menuResponse?.Data ?? new();

        var model = new CustomerDashboardViewModel
        {
            Categories = cats.Select(c => c.MenuCategoryType).Distinct().ToList(),
            MenuItems = menu.Select(m => new CustomerMenuItem
            {
                Id = m.MenuItemId,
                Name = m.Name,
                Description = m.Description,
                Price = m.Price ?? 0m,
                ImageUrl = m.GetType().GetProperty("ImageUrl") != null
                   ? (string?)m.GetType().GetProperty("ImageUrl")?.GetValue(m)
                   : "/images/placeholder.png",
                Category = m.MenuCategoryType
            }).ToList(),

            // counters
            NewOrders = 0,
            Payments = 0,
            Reservations = 0,
            Waitlist = 0
        };

        return model;
    }

    public async Task<MenuItemModel?> GetMenuItemByIdAsync(int id)
    {
        var client = _httpFactory.CreateClient("API");
        var json = await client.GetStringAsync($"MenuItem/{id}");
        var response = JsonSerializer.Deserialize<ApiResponse<List<MenuItemModel>>>(json, _opts);
        return response?.Data?.FirstOrDefault();

    }
}
