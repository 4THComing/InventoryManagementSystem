// This namespace groups all model (data) classes together
namespace InventoryManagementSystem.Models;

// Product is a DATA MODEL
// It represents how a product looks in our system
public class Product
{
    // Unique identifier for each product
    // Guid generates a globally unique ID automatically
    public Guid Id { get; set; } = Guid.NewGuid();

    // Name of the product
    // string.Empty prevents null warnings
    public string Name { get; set; } = string.Empty;

    // How many items are in stock
    public int Quantity { get; set; }

    // Price of ONE item
    public decimal Price { get; set; }
}
