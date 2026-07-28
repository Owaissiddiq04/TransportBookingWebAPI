using Microsoft.EntityFrameworkCore;
using TaxiBookingWeb.Domain.Entities;

namespace TaxiBookingWeb.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<TravelType> TravelTypes => Set<TravelType>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingHistory> BookingHistories => Set<BookingHistory>();
    public DbSet<ExpenseType> ExpenseTypes => Set<ExpenseType>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(e =>
        {
            e.ToTable("Roles");
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.MobileNumber).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.MobileNumber).IsUnique();
            e.HasOne(x => x.Role).WithMany(r => r.Users).HasForeignKey(x => x.RoleId);
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.Property(x => x.Token).HasMaxLength(500).IsRequired();
            e.HasOne(x => x.User).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<TravelType>(e =>
        {
            e.ToTable("TravelTypes");
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<ExpenseType>(e =>
        {
            e.ToTable("ExpenseTypes");
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Booking>(e =>
        {
            // Bookings has AFTER triggers (BookingNumber assignment + history logging).
            // SQL Server forbids INSERT/UPDATE ... OUTPUT on a table with enabled triggers,
            // so EF Core must be told not to use the OUTPUT clause for this table.
            e.ToTable("Bookings", tb => tb.UseSqlOutputClause(false));
            e.Property(x => x.BookingNumber).HasMaxLength(20);
            e.HasIndex(x => x.BookingNumber).IsUnique();
            e.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
            e.Property(x => x.MobileNumber).HasMaxLength(20).IsRequired();
            e.Property(x => x.PickupLocation).HasMaxLength(250).IsRequired();
            e.Property(x => x.DropLocation).HasMaxLength(250).IsRequired();
            e.Property(x => x.DriverName).HasMaxLength(150);
            e.Property(x => x.VehicleNumber).HasMaxLength(30);
            e.Property(x => x.TotalFare).HasColumnType("decimal(12,2)");
            e.Property(x => x.AdvanceAmount).HasColumnType("decimal(12,2)");
            // RemainingAmount is a DB-computed persisted column - EF must never write to it
            e.Property(x => x.RemainingAmount)
                .HasColumnType("decimal(12,2)")
                .ValueGeneratedOnAddOrUpdate()
                .Metadata.SetAfterSaveBehavior(Microsoft.EntityFrameworkCore.Metadata.PropertySaveBehavior.Ignore);
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(500);

            e.HasOne(x => x.TravelType).WithMany(t => t.Bookings).HasForeignKey(x => x.TravelTypeId);
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy);
        });

        modelBuilder.Entity<BookingHistory>(e =>
        {
            e.ToTable("BookingHistory");
            e.Property(x => x.FieldName).HasMaxLength(50).IsRequired();
            e.Property(x => x.OldValue).HasMaxLength(500);
            e.Property(x => x.NewValue).HasMaxLength(500);
            e.HasOne(x => x.Booking).WithMany(b => b.History).HasForeignKey(x => x.BookingId);
        });

        modelBuilder.Entity<Expense>(e =>
        {
            e.ToTable("Expenses");
            e.Property(x => x.Amount).HasColumnType("decimal(12,2)").IsRequired();
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.AttachmentPath).HasMaxLength(300);
            e.HasOne(x => x.ExpenseType).WithMany(t => t.Expenses).HasForeignKey(x => x.ExpenseTypeId);
            e.HasOne(x => x.Booking).WithMany(b => b.Expenses).HasForeignKey(x => x.BookingId).IsRequired(false);
            e.HasOne(x => x.CreatedByUser).WithMany().HasForeignKey(x => x.CreatedBy);
        });

        modelBuilder.Entity<Setting>(e =>
        {
            e.ToTable("Settings");
            e.Property(x => x.Key).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Key).IsUnique();
            e.Property(x => x.Value).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<AuditLog>(e =>
        {
            e.ToTable("AuditLogs");
            e.Property(x => x.Action).HasMaxLength(50).IsRequired();
            e.Property(x => x.EntityName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Details).HasMaxLength(1000);
        });
    }
}