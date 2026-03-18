using myApp.Data;
using System.Collections.ObjectModel;

namespace myApp.Models
{
    public class AllInventory
    {
        InventoryDatabase database;
        public ObservableCollection<Inventory> Inventory { get; set; } = new ObservableCollection<Inventory>();

        public AllInventory(InventoryDatabase inventoryDatabase)
        {
            database = inventoryDatabase;
            LoadInventory();
        }
            

        public AllInventory(bool isProduct) =>
            LoadProducts();

        public async void LoadInventory()
        {
            var items = await database.GetItemsAsync();
            Inventory.Clear();
            foreach (var item in items) Inventory.Add(item);
        }

        public async void LoadProducts()
        {
            for (int i = 0; i < 5; i++)
            {
                Inventory.Add(new Inventory("testId", "Product" + i, "This is another description", 200 * i, 5 * i));
            }
        }
    }
}
