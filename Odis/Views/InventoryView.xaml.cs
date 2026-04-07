using Odis.Controls;
using Odis.Data;
using Odis.Models;
using System.Collections.ObjectModel;

namespace Odis.Views;

public partial class InventoryView : TabBarPage
{
    private readonly AppDbContext _context;
    public List<Inventory> AllInventory { get; set; } = new List<Inventory>();
    public ObservableCollection<Inventory> InventoryCollectionList { get; set; }
    public InventoryView(AppDbContext context)
    {
        InitializeComponent();
        _context = context;
    }
    protected override void OnAppearing()
    {
        AllInventory = _context.Inventory.ToList();
        InventoryCollectionList = new ObservableCollection<Inventory>(AllInventory);
        inventoryCollection.ItemsSource = InventoryCollectionList;
    }

    async void navigateToAddInventory(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteAddInventory"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
    async void navigateToInventoryDetails(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var inventory = (Inventory)button.BindingContext;
        var navigationParameter = new ShellNavigationQueryParameters
        {
            { "inventory", inventory }
        };
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteInventoryDetails"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false, navigationParameter);
    }

    private async void OnSearch(object sender, EventArgs e)
    {
        SearchBar searchBar = (SearchBar)sender;

        var filteredInventory = AllInventory
            .Where(p =>
            p.Name.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase) ||
            p.Description.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        InventoryCollectionList.Clear();

        foreach (var inventory in filteredInventory)
        {
            InventoryCollectionList.Add(inventory);
        }
    }
}