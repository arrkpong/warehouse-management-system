using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Models;

namespace Warehouse.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var product = modelBuilder.Entity<Product>();
        // A SKU identifies one product, and RowVersion detects concurrent
        // updates to the same product row.
        product.HasIndex(item => item.Sku).IsUnique();
        product.Property(item => item.Sku).HasMaxLength(50);
        product.Property(item => item.Name).HasMaxLength(200);
        product.Property(item => item.Unit).HasMaxLength(50);
        product.Property(item => item.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        product.Property(item => item.CreatedBy).HasMaxLength(256);
        product.Property(item => item.UpdatedBy).HasMaxLength(256);
        product.Property(item => item.RowVersion).IsRowVersion();
        // Enforce the non-negative stock rule in the database as a final guard,
        // even if data is written through a path other than the API.
        product.ToTable("Products", table =>
            table.HasCheckConstraint("CK_Products_Quantity", "[Quantity] >= 0"));

        var transaction = modelBuilder.Entity<StockTransaction>();
        transaction.Property(item => item.Type).HasMaxLength(10);
        transaction.Property(item => item.Note).HasMaxLength(500);
        transaction.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            // Preserve transaction history when a product is deleted.
            .OnDelete(DeleteBehavior.Restrict);
        transaction.ToTable("StockTransactions", table =>
        {
            // Keep invalid quantities and unsupported movement types out of the database.
            table.HasCheckConstraint(
                "CK_StockTransactions_Quantity",
                "[Quantity] > 0");
            table.HasCheckConstraint(
                "CK_StockTransactions_Type",
                "[Type] IN ('In', 'Out')");
        });
    }
}
