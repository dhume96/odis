using Microsoft.EntityFrameworkCore;
using Odis.Controls;
using Odis.Data;
using Odis.ViewModels;
using System.Diagnostics;

namespace Odis.Views;

public partial class InventoryDetailsView : TabBarPage
{
    private readonly AppDbContext _context;
    private InventoryDetailsViewModel ViewModel;
    private string originalCode;
    public InventoryDetailsView(InventoryDetailsViewModel viewModel, AppDbContext context)
    {
        InitializeComponent();
        BindingContext = viewModel;
        ViewModel = viewModel;
        _context = context;
    }
    protected override void OnAppearing()
    {
        originalCode = ViewModel.Inventory.Code;
    }
    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteInventory"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
    async void toggleInputField(object sender, EventArgs e)
    {
        Button editButton = ((Button)sender);
        string inputName = (string)editButton.CommandParameter;

        if (editButton.ImageSource == null)
        {
            editButton.ImageSource = ImageSource.FromFile("check.png");
            editButton.Text = "";

            if (inputName.Contains("Entry"))
            {
                Entry entryToEdit = this.FindByName<Entry>(inputName);

                if (entryToEdit != null)
                {
                    entryToEdit.IsEnabled = true;
                }
            }
            else
            {
                Editor entryToEdit = this.FindByName<Editor>(inputName);

                if (entryToEdit != null)
                {
                    entryToEdit.IsEnabled = true;
                }
            }
        }
        else
        {
            if (inputName.Contains("Entry"))
            {
                Entry entryToEdit = this.FindByName<Entry>(inputName);

                if (entryToEdit != null)
                {
                    EditInventory(inputName.Replace("Entry", ""), entryToEdit.Text);
                    entryToEdit.IsEnabled = false;
                }
            }
            else
            {
                Editor entryToEdit = this.FindByName<Editor>(inputName);

                if (entryToEdit != null)
                {
                    EditInventory(inputName.Replace("Editor", ""), entryToEdit.Text);
                    entryToEdit.IsEnabled = false;
                }
            }
            editButton.ImageSource = null;
            editButton.Text = "Edit";
        }

        
    }
    async void EditInventory<T>(string propertyName, T propertyValue)
    {
        if (string.IsNullOrWhiteSpace(propertyValue.ToString()))
        {
            await DisplayAlertAsync("Error", "Please fill in all the blanks", "OK");
            return;
        }

        if (originalCode != ViewModel.Inventory.Code)
        {
            var inventoryWithCode = await _context.Inventory.FirstOrDefaultAsync(u => u.Code.ToLower() == ViewModel.Inventory.Code.ToLower());
            if (inventoryWithCode != null)
            {
                await DisplayAlertAsync("Error", $"Code {ViewModel.Inventory.Code} is already in use, choose another!", "OK");
                ViewModel.Inventory.Code = originalCode;
                CodeEntry.Text = originalCode;
                return;
            }
        }

        var inventoryToEdit = await _context.Inventory.FindAsync(ViewModel.Inventory.Id);
        if (inventoryToEdit != null)
        {
            if (propertyName == "Price")
            {
                inventoryToEdit.GetType().GetProperty(propertyName).SetValue(inventoryToEdit, Convert.ToDouble(propertyValue));
            }
            else if (propertyName == "Quantity")
            {
                inventoryToEdit.GetType().GetProperty(propertyName).SetValue(inventoryToEdit, Convert.ToInt32(propertyValue));
            }
            else
            {
                inventoryToEdit.GetType().GetProperty(propertyName).SetValue(inventoryToEdit, propertyValue);
            }

            await _context.SaveChangesAsync();

            await DisplayAlertAsync("Success", $"Updated {ViewModel.Inventory.Name}!", "OK");
        }
    }

    // Unused Method for saving the full inventory
    async void saveInventory(object sender, EventArgs e)
    {
        string code = CodeEntry.Text;
        string name = NameEntry.Text;
        string description = DescriptionEditor.Text;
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

        if (originalCode != code)
        {
            var inventoryWithCode = await _context.Inventory.FirstOrDefaultAsync(u => u.Code == code);
            if (inventoryWithCode != null)
            {
                await DisplayAlertAsync("Error", $"Code {code} is already in use, choose another!", "OK");
                return;
            }
        }

        var inventoryToEdit = await _context.Inventory.FindAsync(ViewModel.Inventory.Id);
        if (inventoryToEdit != null)
        {
            inventoryToEdit.Code = code;
            inventoryToEdit.Name = name;
            inventoryToEdit.Description = description;
            inventoryToEdit.Price = Double.Parse(price);
            inventoryToEdit.Quantity = int.Parse(quantity);

            await _context.SaveChangesAsync();

            await DisplayAlertAsync("Success", $"Updated {name}!", "OK");
        }

        navigateBack(null, null);
    }
}