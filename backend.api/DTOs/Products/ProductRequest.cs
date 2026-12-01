using System.ComponentModel.DataAnnotations;

namespace Warehouse.Api.DTOs.Products;

// Shared request body for both product creation and product updates.
// With [ApiController], invalid values automatically produce HTTP 400.
public class ProductRequest
{
    [Required]
    [MaxLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(PCS|BOX|PACK)$", ErrorMessage = "Unit must be PCS, BOX, or PACK.")]
    public string Unit { get; set; } = string.Empty;
}
