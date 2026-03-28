using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace myApp.Models;

public partial class OrderProduct : ObservableObject
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    [ObservableProperty]
    private int quantity;
    public OrderProduct() { }
    public object Clone()
    {
        return this.MemberwiseClone();
    }
}
