using Odis.Controls;
using Odis.Data;
using Odis.Models;
using Odis.ViewModels;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Odis.Views;

public partial class ClientSelectionView : TabBarPage
{
    private readonly AppDbContext _context;
    private ClientSelectionViewModel ViewModel;
    public List<Client> AllClients { get; set; } = new List<Client>();
    public ObservableCollection<Client> ClientsCollectionList { get; set; }
    public ClientSelectionView(AppDbContext context, ClientSelectionViewModel viewModel)
    {
        InitializeComponent();
        _context = context;
        BindingContext = viewModel;
        ViewModel = viewModel;

        AllClients = _context.Clients.ToList();
        ClientsCollectionList = new ObservableCollection<Client>(AllClients);
        ClientsCollection.ItemsSource = ClientsCollectionList;

    }

    private async void OnSearch(object sender, EventArgs e)
    {
        SearchBar searchBar = (SearchBar)sender;

        var filteredClients = AllClients
            .Where(p =>
                p.FirstName.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase) ||
                p.LastName.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase) ||
                p.Cedula.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        ClientsCollectionList.Clear();

        foreach (var client in filteredClients)
        {
            ClientsCollectionList.Add(client);
        }
    }

    async void CancelSelection(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrderCreation"];
        await Shell.Current.GoToAsync(targetRoute, false);
    }
    async void navigateToAddClient(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteClientCreation"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
    async void SelectClient(object sender, EventArgs e)
    {
        Debug.WriteLine($"Product Received with name: {ViewModel.Order.OrderNumber}");
        var button = (Button)sender;
        var client = (Client)button.BindingContext;
        ViewModel.Order.Client = client;
        var navigationParameter = new ShellNavigationQueryParameters
        {
            { "order", ViewModel.Order }
        };
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrderSummary"];
        await Shell.Current.GoToAsync(targetRoute, false, navigationParameter);
    }
}