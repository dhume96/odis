using myApp.Controls;
using myApp.Data;
using System.Diagnostics;

namespace myApp.Views;

public partial class Inventory : TabBarPage
{
	public Inventory(InventoryDatabase inventoryDatabase)
	{
        Debug.WriteLine("*******************");
        Debug.WriteLine(FileSystem.AppDataDirectory);
        InitializeComponent();
		BindingContext = new Models.AllInventory(inventoryDatabase);
	}

    async void navigateToAddInventory(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteAddInventory"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
}