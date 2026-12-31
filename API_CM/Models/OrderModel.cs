using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API_CM.Models;

public partial class OrderModel
{
    public int OrderId { get; set; }

    public int? UserId { get; set; }

    public string? OrderType { get; set; }

    public string? Status { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? OrderedAt { get; set; }

    [JsonIgnore]
    public virtual ICollection<KitchenOrderModel> KitchenOrders { get; set; } = new List<KitchenOrderModel>();

    [JsonIgnore]
    public virtual ICollection<OrderItemModel> OrderItems { get; set; } = new List<OrderItemModel>();

    [JsonIgnore]
    public virtual ICollection<PaymentModel> Payments { get; set; } = new List<PaymentModel>();

    public virtual UserModel? User { get; set; }
}
