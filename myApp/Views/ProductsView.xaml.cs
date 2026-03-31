using Microsoft.EntityFrameworkCore;
using myApp.Controls;
using myApp.Data;
using myApp.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace myApp.Views;

public partial class ProductsView : TabBarPage
{
    private readonly AppDbContext _context;
    public List<Product> AllProducts { get; set; } = new List<Product>();
    public ObservableCollection<Product> ProductsCollectionList { get; set; }
    public ProductsView(AppDbContext context)
	{
		InitializeComponent();
        _context = context;

        AllProducts = _context.Products.Include(p => p.ProductInventory).Include(p => p.Inventory).ToList();
        ProductsCollectionList = new ObservableCollection<Product>(AllProducts);
        productsCollection.ItemsSource = ProductsCollectionList;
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
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteViewProduct"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false, navigationParameter);
    }

    private async void OnSearch(object sender, EventArgs e)
    {
        SearchBar searchBar = (SearchBar)sender;

        var filteredProducts = AllProducts
            .Where(p =>
                p.Name.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        ProductsCollectionList.Clear();

        foreach (var product in filteredProducts)
        {
            ProductsCollectionList.Add(product);
        }
    }
}