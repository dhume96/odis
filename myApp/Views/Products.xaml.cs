using myApp.Controls;

namespace myApp.Views;

public partial class Products : TabBarPage
{
	public Products()
	{
		InitializeComponent();
        BindingContext = new Models.AllInventory(true);
    }
    async void navigateToAddProduct(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteAddProduct"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
}