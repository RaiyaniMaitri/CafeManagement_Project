using System;
using System.Collections.Generic;

namespace API_CM.Models;

public partial class ReservationModel
{
    public int ReservationId { get; set; }

    public int? UserId { get; set; }

    public int? TableNumber { get; set; }

    public int? GuestsCount { get; set; }

    public DateTime? ReservationDate { get; set; }

    public string? Status { get; set; }

    public virtual UserModel? User { get; set; }
}
