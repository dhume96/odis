using myApp.Controls;
using myApp.Data;
using myApp.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace myApp.Views;

public partial class AddProductView : TabBarPage
{
    private readonly AppDbContext _context;
    public ObservableCollection<ProductInventory> ProductInventory { get; set; } = new ObservableCollection<ProductInventory>();
    public AddProductView(AppDbContext context)
	{
		InitializeComponent();
        _context = context;

        inventoryCollection.ItemsSource = _context.Inventory.ToList();
        productInventoryCollection.ItemsSource = ProductInventory;
    }
    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteProducts"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var inventory = (Inventory)button.BindingContext;
        bool exists = ProductInventory.Any(pi => pi.Inventory.Code == inventory.Code);
        if (exists) 
        {
            var foundProductInventory = ProductInventory.FirstOrDefault(pi => pi.Inventory.Code == inventory.Code);
            if (foundProductInventory is not null) foundProductInventory.Quantity++;
        }
        else
        {
            ProductInventory.Add(new ProductInventory { Inventory = inventory, Quantity = 1 });
        }
    }
    private async void OnProductAddClicked(object sender, EventArgs e)
    {
        string code = CodeEntry.Text;
        string name = NameEntry.Text;
        string description = DescriptionEntry.Text;
        string price = PriceEntry.Text;

        var newProduct = new Product { Code = code, Name = name, Description = description, Price = Double.Parse(price), ProductInventory = ProductInventory.ToList() };
        _context.Products.Add(newProduct);
        _context.SaveChanges();
        await DisplayAlertAsync("Success", $"Added {name}!", "OK");
        navigateBack(null, null);
    }
}