using myApp.Controls;
using myApp.Data;
using myApp.Models;
using System.Collections.ObjectModel;

namespace myApp.Views;

public partial class CreateOrder : TabBarPage
{
    private readonly AppDbContext _context;
    public ObservableCollection<OrderProduct> ProductsToAdd { get; set; } = new ObservableCollection<OrderProduct>();
    public CreateOrder(AppDbContext context)
	{
		InitializeComponent();
        _context = context;

        productsCollection.ItemsSource = _context.Products.ToList();
        orderProductsCollection.ItemsSource = ProductsToAdd;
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

        var newOrder = new Order { OrderNumber = orderNumber, ClientName = clientName, PaymentMethod = (PaymentMethod)paymentMethod, OrderProduct = ProductsToAdd.ToList() };
        _context.Order.Add(newOrder);
        _context.SaveChanges();

        await DisplayAlertAsync("Success", $"Placed Order with number: {orderNumber}!", "OK");
        emptyFields();
    }
}