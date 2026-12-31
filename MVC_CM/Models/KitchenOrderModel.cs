using System;
using System.Collections.Generic;

namespace API_CM.Models;

public partial class KitchenOrderModel
{
    public int KitchenOrderId { get; set; }

    public int? OrderId { get; set; }

    public string? Status { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UserId { get; set; }

    public int? MenuItemId { get; set; }

    public virtual OrderModel? Order { get; set; }

    public virtual UserModel? User { get; set; }
}
