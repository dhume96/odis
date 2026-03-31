using CommunityToolkit.Mvvm.ComponentModel;
using myApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace myApp.ProductDetialsViewModel
{
    [QueryProperty(nameof(Client), "client")]
    public partial class CreateOrderViewModel : ObservableObject
    {
        [ObservableProperty]
        Client client;
    }
}
