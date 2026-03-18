using myApp.Controls;
using myApp.Data;

namespace myApp.Views;

public partial class AddInventory : TabBarPage
{
    InventoryDatabase database;

    public AddInventory(InventoryDatabase inventoryDatabase)
	{
		InitializeComponent();
        database = inventoryDatabase;
	}

    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteInventory"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        string code = CodeEntry.Text;
        string name = NameEntry.Text;
        string description = DescriptionEntry.Text;
        string price = PriceEntry.Text;
        string quantity = QuantityEntry.Text;

        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description) ||
            string.IsNullOrWhiteSpace(price) ||
            string.IsNullOrWhiteSpace(quantity))
        {
            await DisplayAlertAsync("Error", "Please fill in all the blanks", "OK");
            return;
        }

        await database.SaveItemAsync(new Models.Inventory(code, name, description, double.Parse(price), int.Parse(quantity)));
        await DisplayAlertAsync("Success", $"Added {name}!", "OK");
        navigateBack(null, null);
    }
}