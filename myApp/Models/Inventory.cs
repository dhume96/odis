using System.Collections.ObjectModel;

namespace myApp.Models;

public class Inventory
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public List<Product> Product { get; } = [];
    public List<ProductInventory> ProductInventory { get; } = [];
    public Inventory() { }
    public Inventory(string code, string name, string description, double price, int quantity)
    {
        Code = code;
        Name = name;
        Description = description;
        Price = price;
        Quantity = quantity;
    }
}
