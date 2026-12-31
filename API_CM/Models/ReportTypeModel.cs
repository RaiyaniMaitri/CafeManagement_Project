//using System;
//using System.Collections.Generic;
//using System.Text.Json.Serialization;

//namespace API_CM.Models;

//public partial class ReportTypeModel
//{
//    public int ReportTypeId { get; set; }

//    public string ReportTypeName { get; set; } = null!;

//    public DateTime? CreatedAt { get; set; }

//    public int? UserId { get; set; }

//    [JsonIgnore]
//    public virtual ICollection<ReportModel> Reports { get; set; } = new List<ReportModel>();

//    public virtual UserModel? User { get; set; }
//}
