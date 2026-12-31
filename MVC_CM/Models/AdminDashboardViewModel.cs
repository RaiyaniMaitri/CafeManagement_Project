namespace MVC_CM.Models
{
    public class AdminDashboardViewModel
    {
        public int AvailableDishes { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
        public decimal TotalProfit { get; set; }

        public List<string> Months { get; set; } = new();
        public List<decimal> RevenueData { get; set; } = new();
        public List<int> PerformanceData { get; set; } = new();
        public List<RecentOrderItem> RecentOrders { get; set; } = new();
    }

    public class RecentOrderItem
    {
        public int OrderId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? OrderDate { get; set; }
    }
}
 