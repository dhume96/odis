using Microsoft.EntityFrameworkCore;
using Odis.Controls;
using Odis.Data;
using Odis.Models;

namespace Odis.Views;

public partial class AddInventoryView : TabBarPage
{
    private readonly AppDbContext _context;

    public AddInventoryView(AppDbContext context)
    {
        InitializeComponent();
        _context = context;
    }

    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteInventory"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        string code = CodeEntry.Text;
        string name = NameEntry.Text;
        string description = DescriptionEntry.Text;
        string price = PriceEntry.Text;
        string quantity = QuantityEntry.Text;

        if (string.IsNullOrWhiteSpace(code) ||
            string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(description) ||
            string.IsNullOrWhiteSpace(price) ||
            string.IsNullOrWhiteSpace(quantity))
        {
            await DisplayAlertAsync("Error", "Please fill in all the blanks", "OK");
            return;
        }

        var inventoryWithCode = await _context.Inventory.FirstOrDefaultAsync(u => u.Code.ToLower() == code.ToLower());
        if (inventoryWithCode != null)
        {
            await DisplayAlertAsync("Error", $"Code {code} is already in use, choose another!", "OK");
            return;
        }

        _context.Inventory.Add(new Inventory { Code = code, Name = name, Description = description, Price = Double.Parse(price), Quantity = int.Parse(quantity) });
        await _context.SaveChangesAsync();
        await DisplayAlertAsync("Success", $"Added {name}!", "OK");
        navigateBack(null, null);
    }
}