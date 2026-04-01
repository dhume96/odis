using myApp.Controls;
using myApp.Data;
using myApp.Models;
using myApp.ViewModels;

namespace myApp.Views;

public partial class OrderSummaryView : TabBarPage
{
    private readonly AppDbContext _context;
    public OrderSummaryView(AppDbContext context, OrderSummaryViewModel viewModel)
	{
		InitializeComponent();
        _context = context;
        BindingContext = viewModel;
    }
    async void navigateBack(object sender, EventArgs e)
    {
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteCreateOrder"];
        await Shell.Current.GoToAsync(targetRoute, false);
    }
    async void OnPlaceOrderClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var order = (Order)button.BindingContext;
        var navigationParameter = new ShellNavigationQueryParameters
        {
            { "order", order }
        };
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteProducts"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false, navigationParameter);
    }
}