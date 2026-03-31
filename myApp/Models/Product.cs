using System.Collections.ObjectModel;

namespace myApp.Models;

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public List<Inventory> Inventory { get; set; } = [];
    public List<ProductInventory> ProductInventory { get; set; } = [];
    public List<Order> Order { get; set; } = [];
    public List<OrderProduct> OrderProduct { get; set; } = [];
    public Product() { }
}
