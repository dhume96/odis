using Odis.Views;

namespace Odis
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            Routing.RegisterRoute("orders", typeof(OrdersView));
            Routing.RegisterRoute("inventory", typeof(InventoryView));
            Routing.RegisterRoute("products", typeof(ProductsView));
            Routing.RegisterRoute("addInventory", typeof(AddInventoryView));
            Routing.RegisterRoute("addProduct", typeof(AddProductView));
            Routing.RegisterRoute("productDetails", typeof(ProductDetailsView));
            Routing.RegisterRoute("clientSelection", typeof(ClientSelectionView));
            Routing.RegisterRoute("orderSummary", typeof(OrderSummaryView));
            Routing.RegisterRoute("inventoryDetails", typeof(InventoryDetailsView));
            Routing.RegisterRoute("clientCreation", typeof(ClientCreationView));
            InitializeComponent();
        }
    }
}
