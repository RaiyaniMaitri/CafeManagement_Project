using System;
using System.Collections.Generic;

namespace API_CM.Models;

public partial class StaffScheduleModel
{
    public int ScheduleId { get; set; }

    public int? StaffId { get; set; }

    public DateOnly? ShiftDate { get; set; }

    public TimeOnly? ShiftStart { get; set; }

    public TimeOnly? ShiftEnd { get; set; }

    public virtual UserModel? Staff { get; set; }
}
