using Microsoft.EntityFrameworkCore;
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
    private int orderNumber;
    public OrderSummaryView(AppDbContext context, OrderSummaryViewModel viewModel)
    {
        InitializeComponent();
        _context = context;
        BindingContext = viewModel;
        ViewModel = viewModel;
    }
    protected override void OnAppearing()
    {
        DateTime today = DateTime.Today;
        DateTime tomorrow = today.AddDays(1);
        var ordersCount = _context.Order
            .Where(o => o.CreatedDate >= today && o.CreatedDate < tomorrow)
            .Count();
        orderNumber = ordersCount + 1;
        orderNumberLabel.Text = $"Order Number: {orderNumber}";
    }
    async void navigateBack(object sender, EventArgs e)
    {
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrderCreation"];
        await Shell.Current.GoToAsync(targetRoute, false);
    }
    async void OnPlaceOrderClicked(object sender, EventArgs e)
    {
        var orderWithNumber = await _context.Order.FirstOrDefaultAsync(u => u.OrderNumber == orderNumber);
        if (orderWithNumber != null)
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            var ordersCount = _context.Order
                .Where(o => o.CreatedDate >= today && o.CreatedDate < tomorrow)
                .Count();
            orderNumber = ordersCount + 1;
        }

        ViewModel.Order.OrderNumber = orderNumber;
        _context.Order.Add(ViewModel.Order);
        _context.SaveChanges();
        await DisplayAlertAsync("Success", $"Placed order with number: {ViewModel.Order.OrderNumber}!", "OK");

        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrders"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
}