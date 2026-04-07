using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Models;

namespace Odis.ViewModels
{
    [QueryProperty(nameof(Order), "order")]
    public partial class OrderSummaryViewModel : ObservableObject
    {
        [ObservableProperty]
        Order order;
    }
}
