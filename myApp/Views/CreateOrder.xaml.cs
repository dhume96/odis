using myApp.Controls;

namespace myApp.Views;

public partial class CreateOrder : TabBarPage
{
	public CreateOrder()
	{
		InitializeComponent();
        BindingContext = new Models.AllInventory(true);
    }
}