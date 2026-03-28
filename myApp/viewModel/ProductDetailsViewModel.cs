using CommunityToolkit.Mvvm.ComponentModel;
using myApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace myApp.ProductDetialsViewModel
{
    [QueryProperty(nameof(Product), "product")]
    public partial class ProductDetailsViewModel : ObservableObject
    {
        [ObservableProperty]
        Product product;
    }
}
