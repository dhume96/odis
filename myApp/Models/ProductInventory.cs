using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace myApp.Models;

public partial class ProductInventory : ObservableObject
{
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int InventoryId { get; set; }
    public Inventory Inventory { get; set; }

    [ObservableProperty]
    private int quantity;
    public ProductInventory() { }
    public object Clone()
    {
        return this.MemberwiseClone();
    }
}
