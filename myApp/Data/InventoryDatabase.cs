using myApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace myApp.Data
{
    public class InventoryDatabase
    {
        SQLiteAsyncConnection database;

        async Task Init()
        {
            if (database is not null)
                return;

            database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
            var result = await database.CreateTableAsync<Inventory>();
        }

        public async Task<List<Inventory>> GetItemsAsync()
        {
            await Init();
            return await database.Table<Inventory>().ToListAsync();
        }

        public async Task<Inventory> GetItemAsync(int id)
        {
            await Init();
            return await database.Table<Inventory>().Where(i => i.ID == id).FirstOrDefaultAsync();
        }

        public async Task<int> SaveItemAsync(Inventory item)
        {
            await Init();
            if (item.ID != 0)
            {
                return await database.UpdateAsync(item);
            }
            else
            {
                return await database.InsertAsync(item);
            }
        }

        public async Task<int> DeleteItemAsync(Inventory item)
        {
            await Init();
            return await database.DeleteAsync(item);
        }
    }
}
