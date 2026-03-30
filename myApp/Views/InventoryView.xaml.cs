using myApp.Controls;
using myApp.Data;
using myApp.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace myApp.Views;

public partial class InventoryView : TabBarPage
{
    private readonly AppDbContext _context;
    public List<Inventory> AllInventory { get; set; } = new List<Inventory>();
    public ObservableCollection<Inventory> InventoryCollectionList { get; set; }
    public InventoryView(AppDbContext context)
	{
        InitializeComponent();
        _context = context;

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