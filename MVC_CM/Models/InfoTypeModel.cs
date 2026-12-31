//using System;
//using System.Collections.Generic;
//using System.Text.Json.Serialization;

//namespace API_CM.Models;

//public partial class InfoTypeModel
//{
//    public int InfoTypeId { get; set; }

//    public string InfoTypeName { get; set; } = null!;

//    public DateTime? CreatedAt { get; set; }

//    public int? UserId { get; set; }
//    public string UserName { get; set; }



//    [JsonIgnore]
//    public virtual ICollection<CafeInfoModel> CafeInfos { get; set; } = new List<CafeInfoModel>();

//    public virtual UserModel? User { get; set; }
//}
