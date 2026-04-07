using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Models;

namespace Odis.ViewModels
{
    [QueryProperty(nameof(Product), "product")]
    public partial class ProductDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        Product product;
    }
}
