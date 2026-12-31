using System.Collections.Generic;

namespace MVC_CM.Models
{
    public class CustomerDashboardViewModel
    {
        public List<string> Categories { get; set; } = new();
        public List<CustomerMenuItem> MenuItems { get; set; } = new();

        // keep the existing quick counters if you use them
        public int NewOrders { get; set; }
        public int Payments { get; set; }
        public int Reservations { get; set; }
        public int Waitlist { get; set; }
    }

    public class CustomerMenuItem
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public string? Category { get; set; }
    }
}
