using System;
using System.Collections.Generic;

namespace API_CM.Models;

public partial class OrderItemModel
{
    public int OrderItemId { get; set; }

    public int? OrderId { get; set; }

    public int? MenuItemId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UserId { get; set; }

    public virtual MenuItemModel? MenuItem { get; set; }

    public virtual OrderModel? Order { get; set; }

    public virtual UserModel? User { get; set; }
}
