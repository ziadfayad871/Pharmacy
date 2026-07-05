using Microsoft.EntityFrameworkCore;
using Pharmacy.Models;

namespace Pharmacy.Data
{
    public class PharmacyDbContext : DbContext
    {
         public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }
        // public DbSets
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

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchases>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetails>()
                .Property(pd => pd.UnitPrice)
                .HasPrecision(18, 2);

            // Sale -> SaleDetails (One to Many)
            modelBuilder.Entity<Sales>()
                .HasMany(s => s.SaleDetails)
                .WithOne(sd => sd.Sale)
                .HasForeignKey(sd => sd.SaleId);

            // Purchase -> PurchaseDetails (One to Many)
            modelBuilder.Entity<Purchases>()
                .HasMany(p => p.PurchaseDetails)
                .WithOne(pd => pd.Purchases)
                .HasForeignKey(pd => pd.PurchaseId);
        }
    }
}
