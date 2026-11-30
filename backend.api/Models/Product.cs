// Define the namespace for entity models.
namespace Warehouse.Api.Models;

// Represent a product in the warehouse.
public class Product
{
    // Store the product's primary key.
    public int Id { get; set; }

    // Store the unique product code.
    public string Sku { get; set; } = string.Empty;

    // Store the product name.
    public string Name { get; set; } = string.Empty;

    // Store the unit of measurement.
    public string Unit { get; set; } = string.Empty;

    // Store the current stock quantity.
    public int Quantity { get; set; }

    // Detect concurrent updates to the product.
    public byte[] RowVersion { get; set; } = [];
}