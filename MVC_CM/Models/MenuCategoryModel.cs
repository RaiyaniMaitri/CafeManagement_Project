using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API_CM.Models;

public partial class MenuCategoryModel
{
    public int MenuCategoryId { get; set; }

    public string MenuCategoryType { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public int? UserId { get; set; }

    //public string? FullName { get; set; }


    [JsonIgnore]
    public virtual ICollection<MenuItemModel> MenuItems { get; set; } = new List<MenuItemModel>();

    public virtual UserModel? User { get; set; }
}
