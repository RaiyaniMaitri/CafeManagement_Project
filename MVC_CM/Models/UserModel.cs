using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace API_CM.Models;

public partial class UserModel
{
    public int UserId { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public int? UserTypeId { get; set; }

    public string? UserTypeName { get; set; }


    public string? PhoneNumber { get; set; }

    public string? Address { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? LastLogin { get; set; }

    //[JsonIgnore]
    //public virtual ICollection<CafeInfoModel> CafeInfos { get; set; } = new List<CafeInfoModel>();

    //[JsonIgnore]
    //public virtual ICollection<InfoTypeModel> InfoTypes { get; set; } = new List<InfoTypeModel>();

    [JsonIgnore]
    public virtual ICollection<InventoryModel> Inventories { get; set; } = new List<InventoryModel>();

    [JsonIgnore]
    public virtual ICollection<KitchenOrderModel> KitchenOrders { get; set; } = new List<KitchenOrderModel>();

    [JsonIgnore]
    public virtual ICollection<MenuCategoryModel> MenuCategories { get; set; } = new List<MenuCategoryModel>();

    [JsonIgnore]
    public virtual ICollection<MenuItemModel> MenuItems { get; set; } = new List<MenuItemModel>();

    //[JsonIgnore]
    //public virtual ICollection<MessageModel> MessageReceivers { get; set; } = new List<MessageModel>();

    //[JsonIgnore]
    //public virtual ICollection<MessageModel> MessageSenders { get; set; } = new List<MessageModel>();

    [JsonIgnore]
    public virtual ICollection<OrderItemModel> OrderItems { get; set; } = new List<OrderItemModel>();

    [JsonIgnore]
    public virtual ICollection<OrderModel> Orders { get; set; } = new List<OrderModel>();

    [JsonIgnore]
    public virtual ICollection<PaymentModel> Payments { get; set; } = new List<PaymentModel>();

    //[JsonIgnore]
    //public virtual ICollection<ReportTypeModel> ReportTypes { get; set; } = new List<ReportTypeModel>();

    //[JsonIgnore]
    //public virtual ICollection<ReportModel> Reports { get; set; } = new List<ReportModel>();

    [JsonIgnore]
    public virtual ICollection<ReservationModel> Reservations { get; set; } = new List<ReservationModel>();

    [JsonIgnore]
    public virtual ICollection<StaffScheduleModel> StaffSchedules { get; set; } = new List<StaffScheduleModel>();

    [JsonIgnore]
    public virtual UserTypeModel? UserType { get; set; }

    [JsonIgnore]
    public virtual ICollection<WaitlistModel> Waitlists { get; set; } = new List<WaitlistModel>();
}
