using System;
using System.Collections.Generic;

namespace API_CM.Models;

public partial class InventoryModel
{
    public int InventoryId { get; set; }

    public string? ItemName { get; set; }

    public int? Quantity { get; set; }

    public string? Unit { get; set; }

    public string? SupplierName { get; set; }

    public DateTime? LastUpdated { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? UserId { get; set; }

    public int? MenuCategoryId { get; set; }

    public virtual UserModel? User { get; set; }
}
