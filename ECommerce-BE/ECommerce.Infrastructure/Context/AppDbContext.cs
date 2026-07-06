using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Context;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductImage> ProductImages { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<CustomerAddress> CustomerAddresses { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Wishlist>().HasKey(w => new { w.UserId, w.ProductId });

        builder.Entity<Wishlist>().HasOne(w => w.User).WithMany(u => u.Wishlists).HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Wishlist>().HasOne(w => w.Product).WithMany(p => p.Wishlists).HasForeignKey(w => w.ProductId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>().HasOne(o => o.Customer).WithMany(u => u.Orders).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Review>().HasOne(r => r.Customer).WithMany(u => u.Reviews).HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Review>().HasOne(r => r.Order).WithOne(o => o.Review).HasForeignKey<Review>(r => r.OrderId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>().HasIndex(o => o.OrderNumber).IsUnique();
        builder.Entity<Order>().HasIndex(o => o.Status);
        builder.Entity<Product>().HasIndex(p => p.CategoryId);
        builder.Entity<Product>().HasIndex(p => p.BrandId);

        builder.Entity<Order>().Property(o => o.TotalPrice).HasPrecision(18, 2);
        builder.Entity<OrderDetail>().Property(d => d.UnitPrice).HasPrecision(18, 2);
        builder.Entity<OrderDetail>().Property(d => d.NetPrice).HasPrecision(18, 2);
        builder.Entity<OrderDetail>().Property(d => d.TaxPercentage).HasPrecision(5, 2);
        builder.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        builder.Entity<Product>().Property(p => p.TaxPercentage).HasPrecision(5, 2);
    }
}
