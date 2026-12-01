using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(order =>
        {
            order.Property(o => o.Amount).HasPrecision(18, 2);

            // Stored as text: reordering the enum must not silently remap existing rows
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

            order.Property(o => o.Currency).IsRequired().HasMaxLength(3);
            order.Property(o => o.StripeSessionId).HasMaxLength(255);

            // One Checkout Session belongs to one order. Webhook replay protection is separate: store processed event ids
            order.HasIndex(o => o.StripeSessionId).IsUnique();

            // Restrict, not Cascade: deleting a product must not erase its order history
            order.HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
