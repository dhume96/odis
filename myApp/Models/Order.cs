using System.Collections.ObjectModel;

namespace myApp.Models;

public enum PaymentMethod
{
    Cash,
    Card,
    Sinpe
}
public enum OrderStatus
{
    Open,
    PendingPayment,
    Closed
}
public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }
    public string ClientName { get; set; }
    public List<Product> Products { get; set; } = [];
    public List<OrderProduct> OrderProduct { get; set; } = [];
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public double Total { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public OrderStatus Status { get; set; }
    public Order() { }
}
