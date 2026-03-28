using myApp.Controls;
using myApp.Data;

namespace myApp.Views;

public partial class CreateOrder : TabBarPage
{
    private readonly AppDbContext _context;
    public CreateOrder(AppDbContext context)
	{
		InitializeComponent();
        _context = context;

        inventoryCollection.ItemsSource = _context.Inventory.ToList();
    }
}