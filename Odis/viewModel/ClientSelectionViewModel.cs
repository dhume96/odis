using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Odis.ViewModels
{
    [QueryProperty(nameof(Order), "order")]
    public partial class ClientSelectionViewModel : ObservableObject
    {
        [ObservableProperty]
        Order order;
    }
}
