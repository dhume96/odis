using Microsoft.EntityFrameworkCore;
using Odis.Controls;
using Odis.Data;
using Odis.Models;
using System.Collections.ObjectModel;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;

namespace Odis.Views;

public partial class OrderCreationView : TabBarPage
{
    private readonly AppDbContext _context;
    public List<Product> AllProducts { get; set; } = new List<Product>();
    public ObservableCollection<Product> ProductsCollectionList { get; set; }
    public ObservableCollection<OrderProduct> ProductsToAdd { get; set; } = new ObservableCollection<OrderProduct>();
    public OrderCreationView(AppDbContext context)
    {
        InitializeComponent();
        _context = context;

        //_context.Clients.Add(new Client { Cedula="116560744", CedulaType=1, FirstName="Daniel", LastName="Hume", BirthDate=new DateOnly(1996,10,12), Province=1, Canton=1, District=1, CountryCode=506, Email="dhume2112@gmail.com", PhoneNumber="87359225" });
        //_context.SaveChanges();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Your initialization or refresh logic here
        AllProducts = _context.Products.ToList();
        ProductsCollectionList = new ObservableCollection<Product>(AllProducts);
        productsCollection.ItemsSource = ProductsCollectionList;
        orderProductsCollection.ItemsSource = ProductsToAdd;
    }

    async void NavigateToClientSelection(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteClientSelection"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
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

    private void emptyFields()
    {
        ProductsToAdd.Clear();
        OrderNumberEntry.Text = "";
        ClientNameEntry.Text = "";
        TotalLabel.Text = "Total: 0";
        PaymentMethodPicker.SelectedIndex = -1;
    }

    private void calculateTotal()
    {
        double total = 0;
        foreach (var orderProduct in ProductsToAdd)
        {
            total += orderProduct.Product.Price * orderProduct.Quantity;
        }
        TotalLabel.Text = "Total: " + total.ToString();
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var productToAdd = (Product)button.BindingContext;
        bool exists = ProductsToAdd.Any(pi => pi.Product.Code == productToAdd.Code);
        if (exists)
        {
            var foundProduct = ProductsToAdd.FirstOrDefault(p => p.Product.Code == productToAdd.Code);
            if (foundProduct is not null) foundProduct.Quantity++;
        }
        else
        {
            ProductsToAdd.Add(new OrderProduct { Product = productToAdd, Quantity = 1 });
        }
        calculateTotal();
    }

    private async void OnRemoveProductClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var productToRemove = (OrderProduct)button.BindingContext;
        bool exists = ProductsToAdd.Any(pi => pi.Product.Code == productToRemove.Product.Code);
        if (exists)
        {
            var foundProduct = ProductsToAdd.FirstOrDefault(p => p.Product.Code == productToRemove.Product.Code);
            if (foundProduct is not null)
            {
                if (foundProduct.Quantity == 1)
                {
                    ProductsToAdd.Remove(foundProduct);
                }
                else
                {
                    foundProduct.Quantity--;
                }
            }
            calculateTotal();
        }
    }

    private async void OnCreateOrderClicked(object sender, EventArgs e)
    {
        string orderNumber = OrderNumberEntry.Text;
        string clientName = ClientNameEntry.Text;
        int paymentMethod = PaymentMethodPicker.SelectedIndex;
        double total = Double.Parse(TotalLabel.Text.Replace("Total: ", ""));

        if (string.IsNullOrWhiteSpace(orderNumber) ||
            string.IsNullOrWhiteSpace(clientName))
        {
            await DisplayAlertAsync("Error", "Please fill in all the blanks", "OK");
            return;
        }

        if (paymentMethod == -1)
        {
            await DisplayAlertAsync("Error", "Please pick a payment method", "OK");
            return;
        }

        var orderWithNumber = await _context.Order.FirstOrDefaultAsync(u => u.OrderNumber == orderNumber);
        if (orderWithNumber != null)
        {
            await DisplayAlertAsync("Error", $"Order with number {orderNumber} is already in use, choose another!", "OK");
            return;
        }

        var newOrder = new Order 
        {
            OrderNumber = orderNumber,
            ClientName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(clientName.ToLower()),
            PaymentMethod = (PaymentMethod)paymentMethod,
            OrderProduct = ProductsToAdd.ToList(),
            Total = total 
        };

        var navigationParameter = new ShellNavigationQueryParameters
        {
            { "order", newOrder }
        };

        bool createElectronicInvoice = await DisplayAlertAsync("Electronic Invoice", "Do you want to create an electronic invoice?", "Yes", "No");

        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = "";

        if (createElectronicInvoice)
        {
            targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteClientSelection"];
        }
        else
        {
            targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteOrderSummary"];
        }

        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false, navigationParameter);
        
        //emptyFields();
    }
}