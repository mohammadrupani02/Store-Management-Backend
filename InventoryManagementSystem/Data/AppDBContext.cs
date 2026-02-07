using InventoryManagementSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Data
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        
        public DbSet<Store> Stores { get; set; }
        public DbSet<Product> Products{get;set;}
        public DbSet<Category> Categories{get;set;}
        public DbSet<Customer> Customers{get;set;}
        public DbSet<OrderDetail> OrderDetails{get;set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<StoreCustomer> StoreCustomers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Store)
                .WithMany(s => s.Products)
                .HasForeignKey(p => p.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Store)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasIndex(od => od.ProductId)
                .IsUnique(false);
        }


    }
}
