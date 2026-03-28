using CommunityToolkit.Mvvm.ComponentModel;
using myApp.Controls;
using myApp.Models;
using myApp.ProductDetialsViewModel;
using System.Diagnostics;

namespace myApp.Views;

public partial class ProductDetialsView : TabBarPage
{
    public ProductDetialsView(ProductDetailsViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}