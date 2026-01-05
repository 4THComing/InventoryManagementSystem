using InventoryManagementSystem.Models; // Gives access to Product
using System.Text.Json;                 // Used for JSON read/write

namespace InventoryManagementSystem.Services;

// Service = logic layer
// This class manages products and file storage
public class InventoryService
{
    // Path where data is stored
    private const string FilePath = "Data/inventory.json";

    // In-memory list of products
    private List<Product> products = new();

    // Constructor runs automatically when class is created
    public InventoryService()
    {
        Load(); // Load data from file when app starts
    }

    // Add a new product to the inventory
    public void Add(Product product)
    {
        products.Add(product); // Add to list
        Save();                // Save to file
    }

    // Return all products (read-only operation)
    public List<Product> GetAll()
    {
        return products;
    }

    // Update quantity of a specific product
    public void Update(Guid id, int quantity)
    {
        // Find product by ID
        var product = products.First(p => p.Id == id);

        // Update quantity
        product.Quantity = quantity;

        // Save updated list
        Save();
    }

    // Save products list to JSON file
    private void Save()
    {
        // Convert C# objects to JSON text
        var json = JsonSerializer.Serialize(
            products,
            new JsonSerializerOptions { WriteIndented = true }
        );

        // Write JSON to file
        File.WriteAllText(FilePath, json);
    }

    // Load products from JSON file
    private void Load()
    {
        // Only load if file exists
        if (File.Exists(FilePath))
        {
            // Read JSON from file and convert back to List<Product>
            products = JsonSerializer.Deserialize<List<Product>>(
                File.ReadAllText(FilePath)
            ) ?? new();
        }
    }
}
