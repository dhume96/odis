using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Models;

namespace Odis.ViewModels
{
    [QueryProperty(nameof(Order), "order")]
    public partial class ClientSelectionViewModel : ObservableObject
    {
        [ObservableProperty]
        Order order;
    }
}
