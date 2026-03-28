using myApp.Controls;
using myApp.Data;
using System.Diagnostics;

namespace myApp.Views;

public partial class InventoryView : TabBarPage
{
    private readonly AppDbContext _context;
    public InventoryView(AppDbContext context)
	{
        InitializeComponent();
        _context = context;

        inventoryCollection.ItemsSource = _context.Inventory.ToList();
    }

    async void navigateToAddInventory(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteAddInventory"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
}