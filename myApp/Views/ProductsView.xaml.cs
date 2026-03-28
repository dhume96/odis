using Microsoft.EntityFrameworkCore;
using myApp.Controls;
using myApp.Data;
using myApp.Models;
using System.Diagnostics;

namespace myApp.Views;

public partial class ProductsView : TabBarPage
{
    private readonly AppDbContext _context;
    public ProductsView(AppDbContext context)
	{
		InitializeComponent();
        _context = context;

        productsCollection.ItemsSource = _context.Products.ToList();
    }
    async void navigateToAddProduct(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteAddProduct"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }

    async void navigateToViewProduct(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var product = (Product)button.BindingContext;
        var navigationParameter = new ShellNavigationQueryParameters
        {
            { "product", product }
        };
        Debug.WriteLine(product.Name);
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteViewProduct"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false, navigationParameter);
    }
}