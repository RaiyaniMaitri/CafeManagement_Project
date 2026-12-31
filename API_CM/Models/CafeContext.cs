using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace API_CM.Models;

public partial class CafeContext : DbContext
{
    public CafeContext()
    {
    }

    public CafeContext(DbContextOptions<CafeContext> options)
        : base(options)
    {
    }

    //public virtual DbSet<CafeInfoModel> CafeInfos { get; set; }

    //public virtual DbSet<InfoTypeModel> InfoTypes { get; set; }

    public virtual DbSet<InventoryModel> Inventories { get; set; }

    public virtual DbSet<KitchenOrderModel> KitchenOrders { get; set; }

    public virtual DbSet<MenuCategoryModel> MenuCategories { get; set; }

    public virtual DbSet<MenuItemModel> MenuItems { get; set; }

    //public virtual DbSet<MessageModel> Messages { get; set; }

    public virtual DbSet<OrderModel> Orders { get; set; }

    public virtual DbSet<OrderItemModel> OrderItems { get; set; }

    public virtual DbSet<PaymentModel> Payments { get; set; }

    //public virtual DbSet<ReportModel> Reports { get; set; }

    //public virtual DbSet<ReportTypeModel> ReportTypes { get; set; }

    public virtual DbSet<ReservationModel> Reservations { get; set; }

    public virtual DbSet<StaffScheduleModel> StaffSchedules { get; set; }

    public virtual DbSet<UserModel> Users { get; set; }

    public virtual DbSet<UserTypeModel> UserTypes { get; set; }

    public virtual DbSet<WaitlistModel> Waitlists { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.Entity<CafeInfoModel>(entity =>
        //{
        //    entity.HasKey(e => e.CafeInfoId).HasName("PK__CafeInfo__62FC6D5EED03049D");

        //    entity.ToTable("CafeInfo");

        //    entity.Property(e => e.CafeInfoId).HasColumnName("CafeInfoID");
        //    entity.Property(e => e.CreatedAt)
        //        .HasDefaultValueSql("(getdate())")
        //        .HasColumnType("datetime");
        //    entity.Property(e => e.InfoTypeId).HasColumnName("InfoTypeID");
        //    entity.Property(e => e.Title).HasMaxLength(100);
        //    entity.Property(e => e.UserId).HasColumnName("UserID");

        //    entity.HasOne(d => d.InfoType).WithMany(p => p.CafeInfos)
        //        .HasForeignKey(d => d.InfoTypeId)
        //        .HasConstraintName("FK__CafeInfo__InfoTy__0B91BA14");

        //    entity.HasOne(d => d.User).WithMany(p => p.CafeInfos)
        //        .HasForeignKey(d => d.UserId)
        //        .HasConstraintName("FK__CafeInfo__UserID__0D7A0286");
        //});

        //modelBuilder.Entity<InfoTypeModel>(entity =>
        //{
        //    entity.HasKey(e => e.InfoTypeId).HasName("PK__InfoType__E94AB2C4DFD26279");

        //    entity.HasIndex(e => e.InfoTypeName, "UQ__InfoType__650E8CF85C67DF9E").IsUnique();

        //    entity.Property(e => e.InfoTypeId).HasColumnName("InfoTypeID");
        //    entity.Property(e => e.CreatedAt)
        //        .HasDefaultValueSql("(getdate())")
        //        .HasColumnType("datetime");
        //    entity.Property(e => e.InfoTypeName).HasMaxLength(50);
        //    entity.Property(e => e.UserId).HasColumnName("UserID");

        //    entity.HasOne(d => d.User).WithMany(p => p.InfoTypes)
        //        .HasForeignKey(d => d.UserId)
        //        .HasConstraintName("FK__InfoTypes__UserI__08B54D69");
        //});

        modelBuilder.Entity<InventoryModel>(entity =>
        {
            entity.HasKey(e => e.InventoryId).HasName("PK__Inventor__F5FDE6D352FC9C6B");

            entity.ToTable("Inventory");

            entity.Property(e => e.InventoryId).HasColumnName("InventoryID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ItemName).HasMaxLength(100);
            entity.Property(e => e.LastUpdated)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SupplierName).HasMaxLength(100);
            entity.Property(e => e.Unit).HasMaxLength(20);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Inventories)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Inventory__UserI__6FE99F9F");
        });

        modelBuilder.Entity<KitchenOrderModel>(entity =>
        {
            entity.HasKey(e => e.KitchenOrderId).HasName("PK__KitchenO__4F08F9A5549EEC1A");

            entity.Property(e => e.KitchenOrderId).HasColumnName("KitchenOrderID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Order).WithMany(p => p.KitchenOrders)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__KitchenOr__Order__17F790F9");

            entity.HasOne(d => d.User).WithMany(p => p.KitchenOrders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__KitchenOr__UserI__1AD3FDA4");
        });

        modelBuilder.Entity<MenuCategoryModel>(entity =>
        {
            entity.HasKey(e => e.MenuCategoryId).HasName("PK__MenuCate__5AF617DB1A1B2F51");

            entity.ToTable("MenuCategory");

            entity.HasIndex(e => e.MenuCategoryType, "UQ__MenuCate__12A9949540DD74EF").IsUnique();

            entity.Property(e => e.MenuCategoryId).HasColumnName("MenuCategoryID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MenuCategoryType).HasMaxLength(100);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.MenuCategories)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__MenuCateg__UserI__5441852A");
        });

        modelBuilder.Entity<MenuItemModel>(entity =>
        {
            entity.HasKey(e => e.MenuItemId).HasName("PK__MenuItem__8943F702F344DF06");

            entity.Property(e => e.MenuItemId).HasColumnName("MenuItemID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.Property(e => e.MenuCategoryId).HasColumnName("MenuCategoryID");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.MenuCategory).WithMany(p => p.MenuItems)
                .HasForeignKey(d => d.MenuCategoryId)
                .HasConstraintName("FK__MenuItems__MenuC__571DF1D5");

            entity.HasOne(d => d.User).WithMany(p => p.MenuItems)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__MenuItems__UserI__5812160E");
        });

        //modelBuilder.Entity<MessageModel>(entity =>
        //{
        //    entity.HasKey(e => e.MessageId).HasName("PK__Messages__C87C037CF13BC48D");

        //    entity.Property(e => e.MessageId).HasColumnName("MessageID");
        //    entity.Property(e => e.Content).HasMaxLength(500);
        //    entity.Property(e => e.ReceiverId).HasColumnName("ReceiverID");
        //    entity.Property(e => e.SenderId).HasColumnName("SenderID");
        //    entity.Property(e => e.SentAt)
        //        .HasDefaultValueSql("(getdate())")
        //        .HasColumnType("datetime");

        //    entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
        //        .HasForeignKey(d => d.ReceiverId)
        //        .HasConstraintName("FK__Messages__Receiv__797309D9");

        //    entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
        //        .HasForeignKey(d => d.SenderId)
        //        .HasConstraintName("FK__Messages__Sender__787EE5A0");
        //});

        modelBuilder.Entity<OrderModel>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BAF58808124");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.OrderType).HasMaxLength(20);
            entity.Property(e => e.OrderedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Orders__UserID__5CD6CB2B");
        });

        modelBuilder.Entity<OrderItemModel>(entity =>
        {
            entity.HasKey(e => e.OrderItemId).HasName("PK__OrderIte__57ED06A1109034B7");

            entity.Property(e => e.OrderItemId).HasColumnName("OrderItemID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MenuItemId).HasColumnName("MenuItemID");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.MenuItem).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.MenuItemId)
                .HasConstraintName("FK__OrderItem__MenuI__6477ECF3");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__OrderItem__Order__6383C8BA");

            entity.HasOne(d => d.User).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__OrderItem__UserI__66603565");
        });

        modelBuilder.Entity<PaymentModel>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payments__9B556A58376BD13F");

            entity.Property(e => e.PaymentId).HasColumnName("PaymentID");
            entity.Property(e => e.AmountPaid).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.PaymentDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PaymentMode).HasMaxLength(30);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__Payments__OrderI__72C60C4A");

            entity.HasOne(d => d.User).WithMany(p => p.Payments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Payments__UserID__75A278F5");
        });

        //modelBuilder.Entity<ReportModel>(entity =>
        //{
        //    entity.HasKey(e => e.ReportId).HasName("PK__Reports__D5BD48E5ADD55D8A");

        //    entity.Property(e => e.ReportId).HasColumnName("ReportID");
        //    entity.Property(e => e.ReportDate)
        //        .HasDefaultValueSql("(getdate())")
        //        .HasColumnType("datetime");
        //    entity.Property(e => e.ReportTypeId).HasColumnName("ReportTypeID");
        //    entity.Property(e => e.UserId).HasColumnName("UserID");

        //    entity.HasOne(d => d.ReportType).WithMany(p => p.Reports)
        //        .HasForeignKey(d => d.ReportTypeId)
        //        .HasConstraintName("FK__Reports__ReportT__02084FDA");

        //    entity.HasOne(d => d.User).WithMany(p => p.Reports)
        //        .HasForeignKey(d => d.UserId)
        //        .HasConstraintName("FK__Reports__UserID__03F0984C");
        //});

        //modelBuilder.Entity<ReportTypeModel>(entity =>
        //{
        //    entity.HasKey(e => e.ReportTypeId).HasName("PK__ReportTy__78CF8C834DCD030A");

        //    entity.HasIndex(e => e.ReportTypeName, "UQ__ReportTy__D0F3D656FFE77EA7").IsUnique();

        //    entity.Property(e => e.ReportTypeId).HasColumnName("ReportTypeID");
        //    entity.Property(e => e.CreatedAt)
        //        .HasDefaultValueSql("(getdate())")
        //        .HasColumnType("datetime");
        //    entity.Property(e => e.ReportTypeName).HasMaxLength(100);
        //    entity.Property(e => e.UserId).HasColumnName("UserID");

        //    entity.HasOne(d => d.User).WithMany(p => p.ReportTypes)
        //        .HasForeignKey(d => d.UserId)
        //        .HasConstraintName("FK__ReportTyp__UserI__7F2BE32F");
        //});

        modelBuilder.Entity<ReservationModel>(entity =>
        {
            entity.HasKey(e => e.ReservationId).HasName("PK__Reservat__B7EE5F045BCE107E");

            entity.Property(e => e.ReservationId).HasColumnName("ReservationID");
            entity.Property(e => e.ReservationDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Reservati__UserI__693CA210");
        });

        modelBuilder.Entity<StaffScheduleModel>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__StaffSch__9C8A5B69BBAC4440");

            entity.ToTable("StaffSchedule");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.ShiftDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");

            entity.HasOne(d => d.Staff).WithMany(p => p.StaffSchedules)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK__StaffSche__Staff__10566F31");
        });

        modelBuilder.Entity<UserModel>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CCAC83073F89");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ__User__A9D105345862C972").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(15);
            entity.Property(e => e.UserTypeId).HasColumnName("UserTypeID");

            entity.HasOne(d => d.UserType).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserTypeId)
                .HasConstraintName("FK__User__UserTypeID__4E88ABD4");
        });

        modelBuilder.Entity<UserTypeModel>(entity =>
        {
            entity.HasKey(e => e.UserTypeId).HasName("PK__UserType__40D2D8F666EEB1A3");

            entity.ToTable("UserType");

            entity.HasIndex(e => e.UserTypeName, "UQ__UserType__9262CB71A522D3B7").IsUnique();

            entity.Property(e => e.UserTypeId).HasColumnName("UserTypeID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserTypeName).HasMaxLength(50);
        });

        modelBuilder.Entity<WaitlistModel>(entity =>
        {
            entity.HasKey(e => e.WaitlistId).HasName("PK__Waitlist__FE78FE80314ADAC4");

            entity.ToTable("Waitlist");

            entity.Property(e => e.WaitlistId).HasColumnName("WaitlistID");
            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Waitlists)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Waitlist__UserID__14270015");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
