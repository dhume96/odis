using CommunityToolkit.Mvvm.ComponentModel;
using Odis.Controls;
using Odis.Models;
using Odis.ViewModels;
using System.Diagnostics;

namespace Odis.Views;

public partial class ProductDetailsView : TabBarPage
{
    public ProductDetailsView(ProductDetailsViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteProducts"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }
}