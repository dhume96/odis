using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Odis.ViewModels
{
    [QueryProperty(nameof(Product), "product")]
    public partial class ProductDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        Product product;
    }
}
