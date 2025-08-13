using AniLink.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace AniLink.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<FarmersTB> Farmers { get; set; }
        public DbSet<ProductsINV> Products { get; set; }
        public DbSet<BuyersTB> Buyers { get; set; }
        public DbSet<OrdersTB> Orders { get; set; }
        public DbSet<Courier> Couriers { get; set; }
        public DbSet<TransactionHistoryTB> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);  // important!!

            // Configure relationships with safe delete behaviors
            modelBuilder.Entity<ProductsINV>()
                .HasOne(p => p.Farmer)
                .WithMany(f => f.Products)
                .HasForeignKey(p => p.FarmerID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrdersTB>()
                .HasOne(o => o.Buyer)
                .WithMany(b => b.Orders)
                .HasForeignKey(o => o.BuyerID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdersTB>()
                .HasOne(o => o.Product)
                .WithMany(p => p.Orders)
                .HasForeignKey(o => o.ProductID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrdersTB>()
                .HasOne(o => o.Farmer)
                .WithMany(f => f.Orders)
                .HasForeignKey(o => o.FarmerID)
                .OnDelete(DeleteBehavior.Restrict);

            // Fixed Courier relationship - only one configuration here
            modelBuilder.Entity<OrdersTB>()
                .HasOne(o => o.Courier)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CourierID)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Modified transaction relationships to avoid cascade conflicts
            modelBuilder.Entity<TransactionHistoryTB>()
                .HasOne(t => t.Order)
                .WithMany()
                .HasForeignKey(t => t.OrderID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TransactionHistoryTB>()
                .HasOne(t => t.Farmer)
                .WithMany()
                .HasForeignKey(t => t.FarmerID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TransactionHistoryTB>()
                .HasOne(t => t.Product)
                .WithMany()
                .HasForeignKey(t => t.ProductID)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<FarmersTB>()
                .HasOne(f => f.ApplicationUser)
                .WithOne()
                .HasForeignKey<FarmersTB>(f => f.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BuyersTB>()
                .HasOne(b => b.ApplicationUser)
                .WithOne()
                .HasForeignKey<BuyersTB>(b => b.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Courier>()
                .HasOne(c => c.ApplicationUser)
                .WithOne()
                .HasForeignKey<Courier>(c => c.ApplicationUserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
