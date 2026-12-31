using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API_CM.Models;

public partial class UserTypeModel
{
    public int UserTypeId { get; set; }

    public string? UserTypeName { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual ICollection<UserModel> Users { get; set; } = new List<UserModel>();
}
