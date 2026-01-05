// See https://aka.ms/new-console-template for more information
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;

// Main entry point of the application
class Program
{
    // One shared service instance
    static InventoryService service = new();

    static void Main()
    {
        // Infinite loop so the menu keeps showing
        while (true)
        {
            Console.WriteLine("\n====== Inventory Management System ======");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Product Quantity");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            // Read user input
            var choice = Console.ReadLine();

            // Decide what to do based on choice
            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;

                case "2":
                    ViewProducts();
                    break;

                case "3":
                    UpdateProductQuantity();
                    break;

                case "4":
                    return; // Exit application
            }
        }
    }

    // Handles adding a new product
    static void AddProduct()
    {
        Console.Write("Enter product name: ");
        var name = Console.ReadLine()!;

        Console.Write("Enter product quantity: ");
        var quantity = int.Parse(Console.ReadLine()!);

        Console.Write("Enter product price: ");
        var price = decimal.Parse(Console.ReadLine()!);

        // Create a Product object
        var product = new Product
        {
            Name = name,
            Quantity = quantity,
            Price = price
        };

        // Send product to service layer
        service.Add(product);

        Console.WriteLine("Product added successfully.");
    }

    // Displays all products
    static void ViewProducts()
    {
        var products = service.GetAll();

        // Loop through list and print each product
        foreach (var p in products)
        {
            Console.WriteLine(
                $"ID: {p.Id} | Name: {p.Name} | Qty: {p.Quantity} | Price: R{p.Price}"
            );
        }
    }

    // Updates quantity of an existing product
    static void UpdateProductQuantity()
    {
        Console.Write("Enter Product ID: ");
        var id = Guid.Parse(Console.ReadLine()!);

        Console.Write("Enter new quantity: ");
        var quantity = int.Parse(Console.ReadLine()!);

        service.Update(id, quantity);

        Console.WriteLine("Product updated.");
    }
}
