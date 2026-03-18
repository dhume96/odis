using myApp.Views;

namespace myApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            Routing.RegisterRoute("inventory", typeof(Inventory));
            Routing.RegisterRoute("products", typeof(Products));
            Routing.RegisterRoute("addInventory", typeof(AddInventory));
            InitializeComponent();
        }
    }
}
