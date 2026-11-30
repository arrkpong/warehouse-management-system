// Import data validation attributes.
using System.ComponentModel.DataAnnotations;

// Define the namespace for data transfer objects.
namespace Warehouse.Api.DTOs;

// Represent product creation and update requests.
public class ProductRequest
{
    // Require a product code with a maximum length of 50.
    [Required]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    // Require a product name with a maximum length of 200.
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    // Require a unit with a maximum length of 50.
    [Required]
    [MaxLength(50)]
    public string Unit { get; set; } = string.Empty;
}