using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Models;

namespace Odis.ViewModels
{
    [QueryProperty(nameof(Inventory), "inventory")]
    public partial class InventoryDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        Inventory inventory;
    }
}
