using Microsoft.EntityFrameworkCore;
using Odis.Controls;
using Odis.Data;
using Odis.Models;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Odis.Views;

public partial class OrdersView : TabBarPage
{
    private readonly AppDbContext _context;
    public List<Order> AllOrders { get; set; } = new List<Order>();
    public ObservableCollection<Order> OrdersCollectionList { get; set; }
    private IDispatcherTimer _timer;
    public OrdersView(AppDbContext context)
	{
		InitializeComponent();
        _context = context;
    }
    protected override void OnAppearing()
    {
        AllOrders = _context.Order
            .Include(o => o.Client)
            .OrderByDescending(o => o.CreatedDate)
            .ToList();
        OrdersCollectionList = new ObservableCollection<Order>(AllOrders);
        OrdersCollection.ItemsSource = OrdersCollectionList;

        /* TODO: REFRESH TABLE EVERY MINUTE
        IDispatcherTimer timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMinutes(1);
        timer.Tick += (s, e) =>
        {
            Debug.WriteLine($"Updating at {DateTime.Now}...");
            OrdersCollectionList.Clear();
            foreach (var order in AllOrders)
            {
                OrdersCollectionList.Add(order);
            }
        };
        timer.Start();
        */
    }
    private async void OnSearch(object sender, EventArgs e)
    {
        SearchBar searchBar = (SearchBar)sender;

        var filteredOrders = AllOrders
            .Where(p =>
            p.ClientName.Contains(searchBar.Text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        OrdersCollectionList.Clear();

        foreach (var order in filteredOrders)
        {
            OrdersCollectionList.Add(order);
        }
    }
}