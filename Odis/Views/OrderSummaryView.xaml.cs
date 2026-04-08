using Odis.Controls;
using Odis.Data;
using Odis.Models;
using Odis.ViewModels;
using System.Diagnostics;

namespace Odis.Views;

public partial class OrderSummaryView : TabBarPage
{
    private readonly AppDbContext _context;
    private OrderSummaryViewModel ViewModel;
    public OrderSummaryView(AppDbContext context, OrderSummaryViewModel viewModel)
    {
        InitializeComponent();
        _context = context;
        BindingContext = viewModel;
        ViewModel = viewModel;
    }
    async void navigateBack(object sender, EventArgs e)
    {
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrderCreation"];
        await Shell.Current.GoToAsync(targetRoute, false);
    }
    async void OnPlaceOrderClicked(object sender, EventArgs e)
    {
        Debug.WriteLine(ViewModel.Order.Client);
        Debug.WriteLine(ViewModel.Order.ClientId);
        _context.Order.Add(ViewModel.Order);
        _context.SaveChanges();
        await DisplayAlertAsync("Success", $"Placed order with number: {ViewModel.Order.OrderNumber}!", "OK");

        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrders"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
}