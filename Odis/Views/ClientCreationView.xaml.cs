using Microsoft.EntityFrameworkCore;
using Odis.Controls;
using Odis.Data;
using Odis.Models;

namespace Odis.Views;

public partial class ClientCreationView : TabBarPage
{
    private readonly AppDbContext _context;
    public ClientCreationView(AppDbContext context)
	{
		InitializeComponent();
        _context = context;
    }
    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteClientSelection"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
	{
        string cedula = CedulaEntry.Text;
        string firstName = FirstNameEntry.Text;
        string lastName = LastNameEntry.Text;
        string email = EmailEntry.Text;
        string phone = PhoneEntry.Text;

        if (string.IsNullOrWhiteSpace(cedula) ||
            string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(phone))
        {
            await DisplayAlertAsync("Error", "Please fill in all the blanks", "OK");
            return;
        }

        var userWithCedula = await _context.Clients.FirstOrDefaultAsync(u => u.Cedula.ToLower() == cedula.ToLower());
        if (userWithCedula != null)
        {
            await DisplayAlertAsync("Error", $"A user with the cedula {cedula} already exists!", "OK");
            return;
        }

        _context.Clients.Add(new Client 
        {
            Cedula = cedula,
            CedulaType = 1,
            BirthDate = DateOnly.FromDateTime(birthDatePicker.Date ?? DateTime.Now),
            Province = 1,
            Canton = 1,
            District = 1,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            CountryCode = 506,
            PhoneNumber = phone
        });
        await _context.SaveChangesAsync();
        await DisplayAlertAsync("Success", $"Added user with cedula: {cedula}!", "OK");
        navigateBack(null, null);
    }
}