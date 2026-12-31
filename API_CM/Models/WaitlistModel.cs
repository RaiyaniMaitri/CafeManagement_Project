using System;
using System.Collections.Generic;

namespace API_CM.Models;

public partial class WaitlistModel
{
    public int WaitlistId { get; set; }

    public int? UserId { get; set; }

    public int? GuestsCount { get; set; }

    public DateTime? AddedAt { get; set; }

    public virtual UserModel? User { get; set; }
}
