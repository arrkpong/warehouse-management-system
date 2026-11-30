// Import Entity Framework Core.
using Microsoft.EntityFrameworkCore;

// Import entity models.
using Warehouse.Api.Models;

// Define the namespace for data access.
namespace Warehouse.Api.Data;

// Manage database access and entity mappings.
public class AppDbContext : DbContext
{
    // Receive database configuration through dependency injection.
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Provide access to the Products table.
    public DbSet<Product> Products => Set<Product>();

    // Provide access to the StockTransactions table.
    public DbSet<StockTransaction> StockTransactions
        => Set<StockTransaction>();

    // Configure database rules and relationships.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply the base model configuration.
        base.OnModelCreating(modelBuilder);

        // Prevent duplicate product codes.
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Sku)
            .IsUnique();

        // Limit the product code to 50 characters.
        modelBuilder.Entity<Product>()
            .Property(p => p.Sku)
            .HasMaxLength(50);

        // Limit the product name to 200 characters.
        modelBuilder.Entity<Product>()
            .Property(p => p.Name)
            .HasMaxLength(200);

        // Limit the unit to 50 characters.
        modelBuilder.Entity<Product>()
            .Property(p => p.Unit)
            .HasMaxLength(50);

        // Enable optimistic concurrency protection.
        modelBuilder.Entity<Product>()
            .Property(p => p.RowVersion)
            .IsRowVersion();

        // Prevent negative stock quantities.
        modelBuilder.Entity<Product>()
            .ToTable("Products", table =>
                table.HasCheckConstraint(
                    "CK_Products_Quantity",
                    "[Quantity] >= 0"));

        // Limit the transaction type to 10 characters.
        modelBuilder.Entity<StockTransaction>()
            .Property(t => t.Type)
            .HasMaxLength(10);

        // Limit the transaction note to 500 characters.
        modelBuilder.Entity<StockTransaction>()
            .Property(t => t.Note)
            .HasMaxLength(500);

        // Configure the relationship between transactions and products.
        modelBuilder.Entity<StockTransaction>()
            .HasOne(t => t.Product)
            .WithMany()
            .HasForeignKey(t => t.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure stock transaction constraints.
        modelBuilder.Entity<StockTransaction>()
            .ToTable("StockTransactions", table =>
            {
                // Require a positive movement quantity.
                table.HasCheckConstraint(
                    "CK_StockTransactions_Quantity",
                    "[Quantity] > 0");

                // Allow only In and Out transaction types.
                table.HasCheckConstraint(
                    "CK_StockTransactions_Type",
                    "[Type] IN ('In', 'Out')");
            });
    }
}