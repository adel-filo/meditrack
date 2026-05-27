using Meditrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Meditrack.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Medication> Medications => Set<Medication>();
    public DbSet<CareUnit> CareUnits => Set<CareUnit>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Medication>()
            .HasIndex(m => m.AtcCode);

        modelBuilder.Entity<Medication>()
            .Property(m => m.Name)
            .IsRequired();

        modelBuilder.Entity<Medication>()
            .Property(m => m.AtcCode)
            .IsRequired();

        modelBuilder.Entity<Order>()
            .HasOne(o => o.CareUnit)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CareUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Medication)
            .WithMany()
            .HasForeignKey(i => i.MedicationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasCheckConstraint("CK_OrderItems_Quantity_Positive", "Quantity > 0");

        modelBuilder.Entity<Medication>()
            .HasCheckConstraint("CK_Medications_CurrentStock_NonNegative", "CurrentStock >= 0");

        modelBuilder.Entity<Medication>()
            .HasCheckConstraint("CK_Medications_MinimumStock_NonNegative", "MinimumStock >= 0");
    }
}