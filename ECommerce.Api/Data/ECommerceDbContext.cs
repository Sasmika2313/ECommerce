
using Microsoft.EntityFrameworkCore;
using ECommerce.Api.Models;

namespace ECommerce.Api.Data;

public class ECommerceDbContext : DbContext
{
    public ECommerceDbContext(
        DbContextOptions<ECommerceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Inventory> Inventories => Set<Inventory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // CATEGORY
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

        // PRODUCT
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

            entity.HasIndex(p => p.ProductName);

            entity.HasIndex(p => new
            {
                p.CategoryId,
                p.Price
            });

            entity.HasIndex(p => new
            {
                p.IsActive,
                p.Price
            });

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

        // INVENTORY
        modelBuilder.Entity<Inventory>(entity =>
        {
            entity.HasKey(i => i.InventoryId);

            entity.Property(i => i.AvailableStock)
                .IsRequired();

            entity.Property(i => i.ReorderLevel)
                .IsRequired();

            entity.Property(i => i.LastUpdated)
                .IsRequired();

            entity.HasIndex(i => i.ProductId)
                .IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Inventory_AvailableStock",
                    "[AvailableStock] >= 0");

                table.HasCheckConstraint(
                    "CK_Inventory_ReorderLevel",
                    "[ReorderLevel] >= 0");
            });

            entity.HasOne(i => i.Product)
                .WithOne(p => p.Inventory)
                .HasForeignKey<Inventory>(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // USER
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Customer");

            entity.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Users_Name",
                    "LEN(LTRIM(RTRIM([Name]))) > 0");

                table.HasCheckConstraint(
                    "CK_Users_Email",
                    "LEN(LTRIM(RTRIM([Email]))) > 0");

                table.HasCheckConstraint(
                    "CK_Users_Role",
                    "[Role] IN ('Admin', 'Customer')");
            });
        });

        // CART
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.CartId);

            entity.Property(c => c.CreatedAt)
                .IsRequired();

            entity.HasIndex(c => c.UserId)
                .IsUnique();

            entity.HasOne(c => c.User)
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // CART ITEM
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.CartItemId);

            entity.HasIndex(ci => new
            {
                ci.CartId,
                ci.ProductId
            }).IsUnique();

            entity.Property(ci => ci.Quantity)
                .IsRequired();

            entity.ToTable(table =>
                table.HasCheckConstraint(
                    "CK_CartItems_Quantity",
                    "[Quantity] > 0"));

            entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ORDER
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);

            entity.Property(o => o.OrderDate)
                .IsRequired();

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            entity.Property(o => o.OrderStatus)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending");

            entity.Property(o => o.DeliveryAddress)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasIndex(o => o.UserId);

            entity.HasIndex(o => o.OrderDate);

            entity.HasIndex(o => o.OrderStatus);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Orders_TotalAmount",
                    "[TotalAmount] >= 0");

                table.HasCheckConstraint(
                    "CK_Orders_OrderStatus",
                    "[OrderStatus] IN ('Pending', 'Confirmed', 'Shipped', 'Delivered', 'Cancelled')");

                table.HasCheckConstraint(
                    "CK_Orders_DeliveryAddress",
                    "LEN(LTRIM(RTRIM([DeliveryAddress]))) > 0");
            });

            entity.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ORDER ITEM
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.OrderItemId);

            entity.Property(oi => oi.Quantity)
                .IsRequired();

            entity.Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_OrderItems_Quantity",
                    "[Quantity] > 0");

                table.HasCheckConstraint(
                    "CK_OrderItems_UnitPrice",
                    "[UnitPrice] >= 0");
            });

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PAYMENT
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);

            entity.Property(p => p.PaymentMethod)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(p => p.Amount)
                .HasPrecision(18, 2);

            entity.Property(p => p.PaymentStatus)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending");

            entity.HasIndex(p => p.OrderId)
                .IsUnique();

            entity.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_Payments_Amount",
                    "[Amount] >= 0");

                table.HasCheckConstraint(
                    "CK_Payments_PaymentMethod",
                    "LEN(LTRIM(RTRIM([PaymentMethod]))) > 0");

                table.HasCheckConstraint(
                    "CK_Payments_PaymentStatus",
                    "[PaymentStatus] IN ('Pending', 'Completed', 'Failed', 'Refunded')");
            });

            entity.HasOne(p => p.Order)
                .WithOne(o => o.Payment)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
