using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API_CM.Models;

public partial class MenuItemModel
{
    public int MenuItemId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public int? MenuCategoryId { get; set; }

    public int? UserId { get; set; }

    public bool? IsAvailable { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual MenuCategoryModel? MenuCategory { get; set; }

    [JsonIgnore]
    public virtual ICollection<OrderItemModel> OrderItems { get; set; } = new List<OrderItemModel>();

    [JsonIgnore]
    public virtual UserModel? User { get; set; }
}
