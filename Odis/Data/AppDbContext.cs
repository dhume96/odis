using Microsoft.EntityFrameworkCore;
using Odis.Models;
using System.Diagnostics;

namespace Odis.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<ProductInventory> ProductInventory { get; set; }
        public DbSet<OrderProduct> OrderProduct { get; set; }
        public DbSet<Client> Clients { get; set; }

        public AppDbContext()
        {
            SQLitePCL.Batteries_V2.Init();

            this.Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "truthSource.db3");

            Debug.WriteLine(dbPath);

            optionsBuilder
                .UseSqlite($"Filename={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasMany(e => e.Inventory)
                .WithMany(e => e.Product)
                .UsingEntity<ProductInventory>(
                    j => j.HasKey(pi => new { pi.ProductId, pi.InventoryId }));

            modelBuilder.Entity<Order>()
                .Property(o => o.CreatedDate)
                .HasDefaultValueSql("DATETIME('now', 'localtime')");

            modelBuilder.Entity<Order>()
                .HasMany(e => e.Products)
                .WithMany(e => e.Order)
                .UsingEntity<OrderProduct>(
                    j => j.HasKey(pi => new { pi.OrderId, pi.ProductId }));

            modelBuilder.Entity<ProductInventory>()
                .HasKey(pi => new { pi.ProductId, pi.InventoryId });

            modelBuilder.Entity<Client>()
                .HasMany(e => e.Orders)
                .WithOne(e => e.Client)
                .HasForeignKey(e => e.ClientId)
                .IsRequired(false);
        }
    }
}
