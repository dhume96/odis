using System.Collections.ObjectModel;

namespace myApp.Models;

public class Client
{
    public int Id { get; set; }
    public string Cedula { get; set; }
    public int CedulaType { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly? BirthDate { get; set; }
    public int Province { get; set; }
    public int Canton { get; set; }
    public int District { get; set; }
    public int? Neighborhood { get; set; }
    public int CountryCode { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public List<Order> Orders { get; set; } = [];

    public Client() { }
}
