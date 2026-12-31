using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace API_CM.Models;

public partial class PaymentModel
{
    public int PaymentId { get; set; }

    public int? OrderId { get; set; }

    public decimal? AmountPaid { get; set; }

    public string? PaymentMode { get; set; }

    public DateTime? PaymentDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public int? UserId { get; set; }

    [JsonIgnore]
    public virtual OrderModel? Order { get; set; }

    [JsonIgnore]
    public virtual UserModel? User { get; set; }
}
