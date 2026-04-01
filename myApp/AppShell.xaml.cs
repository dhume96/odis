using myApp.Views;

namespace myApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            Routing.RegisterRoute("inventory", typeof(InventoryView));
            Routing.RegisterRoute("products", typeof(ProductsView));
            Routing.RegisterRoute("addInventory", typeof(AddInventoryView));
            Routing.RegisterRoute("addProduct", typeof(AddProductView));
            Routing.RegisterRoute("viewProduct", typeof(ProductDetailsView));
            Routing.RegisterRoute("clientSelection", typeof(ClientSelectionView));
            Routing.RegisterRoute("orderSummary", typeof(OrderSummaryView));
            InitializeComponent();
        }
    }
}
