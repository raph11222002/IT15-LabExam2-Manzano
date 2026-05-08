using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductInventoryApi.Models;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18, 2)")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be zero or greater.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "StockQuantity must be zero or greater.")]
    public int StockQuantity { get; set; }

    public DateTime DateCreated { get; set; } = DateTime.Now;
}

public class StockRequest
{
    public int Quantity { get; set; }
}
