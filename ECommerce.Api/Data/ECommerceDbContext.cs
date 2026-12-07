
using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public class ECommerceDbContext : DbContext
{
    public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.CategoryName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(500)
                .HasDefaultValue("");

            entity.Property(c => c.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.HasIndex(c => c.CategoryName)
                .IsUnique();

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_Categories_CategoryName",
                    "LEN(LTRIM(RTRIM([CategoryName]))) > 0"));

            entity.HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.ProductName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(1000)
                .HasDefaultValue("");

            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            entity.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Products_ProductName",
                    "LEN(LTRIM(RTRIM([ProductName]))) > 0");

                table.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] > 0");

                table.HasCheckConstraint(
                    "CK_Products_Stock",
                    "[Stock] >= 0");
            });
        });

        modelBuilder.Entity<OrderItem>()
            .Property(oi => oi.UnitPrice)
            .HasPrecision(18, 2);
    }
}
