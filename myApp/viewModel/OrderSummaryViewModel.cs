using CommunityToolkit.Mvvm.ComponentModel;
using myApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace myApp.ViewModels
{
    [QueryProperty(nameof(Order), "order")]
    public partial class OrderSummaryViewModel : ObservableObject
    {
        [ObservableProperty]
        Order order;
    }
}
