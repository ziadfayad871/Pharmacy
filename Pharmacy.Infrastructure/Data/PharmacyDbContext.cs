using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Infrastructure.Data
{
    public class PharmacyDbContext : DbContext
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options, IHttpContextAccessor? httpContextAccessor = null)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public DbSet<Medicines> Medicines { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Manufacturers> Manufacturers { get; set; }
        public DbSet<Suppliers> Suppliers { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Sales> Sales { get; set; }
        public DbSet<SaleDetails> SaleDetails { get; set; }
        public DbSet<Purchases> Purchases { get; set; }
        public DbSet<PurchaseDetails> PurchaseDetails { get; set; }
        public DbSet<InventoryLogs> InventoryLogs { get; set; }
        public DbSet<Notifications> Notifications { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<PendingPayments> PendingPayments { get; set; }
        public DbSet<PasswordResetRequests> PasswordResetRequests { get; set; }

        public override int SaveChanges()
        {
            AddAuditLogs();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddAuditLogs();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void AddAuditLogs()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is not AuditLog &&
                            (e.State == EntityState.Added ||
                             e.State == EntityState.Modified ||
                             e.State == EntityState.Deleted))
                .ToList();

            if (entries.Count == 0)
                return;

            var httpContext = _httpContextAccessor?.HttpContext;
            var userName = httpContext?.User?.Identity?.Name ?? "System";
            var ipAddress = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;

            foreach (var entry in entries)
            {
                var tableName = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name;
                var action = entry.State switch
                {
                    EntityState.Added => "Create",
                    EntityState.Modified => "Update",
                    _ => "Delete"
                };

                var keyProperty = entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                var recordId = keyProperty?.CurrentValue?.ToString() ?? string.Empty;

                AuditLogs.Add(new AuditLog
                {
                    UserName = userName,
                    Action = action,
                    TableName = tableName,
                    RecordId = recordId,
                    OldValue = entry.State == EntityState.Added ? null : SerializeValues(entry, useOriginal: true),
                    NewValue = entry.State == EntityState.Deleted ? null : SerializeValues(entry, useOriginal: false),
                    Timestamp = DateTime.UtcNow,
                    IpAddress = ipAddress
                });
            }
        }

        private static string? SerializeValues(EntityEntry entry, bool useOriginal)
        {
            var values = new Dictionary<string, object?>();
            foreach (var property in entry.Properties)
            {
                if (property.Metadata.IsPrimaryKey())
                    continue;

                values[property.Metadata.Name] = useOriginal ? property.OriginalValue : property.CurrentValue;
            }

            return values.Count > 0 ? JsonSerializer.Serialize(values) : null;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Medicines>()
                .Property(m => m.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Medicines>()
                .Property(m => m.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sales>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sales>()
                .Property(s => s.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sales>()
                .Property(s => s.Status)
                .HasMaxLength(20);

            modelBuilder.Entity<Sales>()
                .Property(s => s.PaymentMethod)
                .HasMaxLength(20);

            modelBuilder.Entity<Sales>()
                .Property(s => s.ShippingAddress)
                .HasMaxLength(500);

            modelBuilder.Entity<Sales>()
                .Property(s => s.Notes)
                .HasMaxLength(1000);

            modelBuilder.Entity<Employees>()
                .Property(e => e.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Employees>()
                .Property(e => e.Position)
                .HasMaxLength(50);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchases>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetails>()
                .Property(pd => pd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sales>()
                .HasMany(s => s.SaleDetails)
                .WithOne(sd => sd.Sale)
                .HasForeignKey(sd => sd.SaleId);

            modelBuilder.Entity<Purchases>()
                .HasMany(p => p.PurchaseDetails)
                .WithOne(pd => pd.Purchases)
                .HasForeignKey(pd => pd.PurchaseId);

            modelBuilder.Entity<PendingPayments>()
                .Property(p => p.StripeSessionId)
                .HasMaxLength(200);

            modelBuilder.Entity<PendingPayments>()
                .Property(p => p.Address)
                .HasMaxLength(500);

            modelBuilder.Entity<PendingPayments>()
                .Property(p => p.Notes)
                .HasMaxLength(1000);

            modelBuilder.Entity<PendingPayments>()
                .Property(p => p.PaymentMethod)
                .HasMaxLength(20);

            modelBuilder.Entity<PendingPayments>()
                .Property(p => p.Status)
                .HasMaxLength(20);

            modelBuilder.Entity<PendingPayments>()
                .Property(p => p.AmountTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PendingPayments>()
                .HasIndex(p => p.StripeSessionId)
                .IsUnique();

            modelBuilder.Entity<PasswordResetRequests>()
                .Property(p => p.Email)
                .HasMaxLength(256);

            modelBuilder.Entity<PasswordResetRequests>()
                .Property(p => p.OtpHash)
                .HasMaxLength(128);

            modelBuilder.Entity<PasswordResetRequests>()
                .HasIndex(p => p.Email);
        }
    }
}
