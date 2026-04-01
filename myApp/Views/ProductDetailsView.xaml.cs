using CommunityToolkit.Mvvm.ComponentModel;
using myApp.Controls;
using myApp.Models;
using myApp.ViewModels;
using System.Diagnostics;

namespace myApp.Views;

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