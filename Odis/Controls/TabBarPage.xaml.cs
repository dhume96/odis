namespace Odis.Controls;

public partial class TabBarPage : ContentPage
{
    private static readonly BindableProperty OrderCreationTextProperty = BindableProperty.Create(nameof(OrderCreationText), typeof(string), typeof(TabBarPage), "Create Order");
    private static readonly BindableProperty OrdersTextProperty = BindableProperty.Create(nameof(OrderCreationText), typeof(string), typeof(TabBarPage), "All Orders");
    private static readonly BindableProperty InventoryTextProperty = BindableProperty.Create(nameof(InventoryText), typeof(string), typeof(TabBarPage), "Inventory");
    private static readonly BindableProperty ProductsTextProperty = BindableProperty.Create(nameof(ProductsText), typeof(string), typeof(TabBarPage), "Products");
    
    public string OrderCreationText
    {
        get => (string)GetValue(OrderCreationTextProperty);
        init => SetValue(OrderCreationTextProperty, value);
    }
    public string OrdersText
    {
        get => (string)GetValue(OrdersTextProperty);
        init => SetValue(OrdersTextProperty, value);
    }
    public string InventoryText
    {
        get => (string)GetValue(InventoryTextProperty);
        init => SetValue(InventoryTextProperty, value);
    }

    public string ProductsText
    {
        get => (string)GetValue(ProductsTextProperty);
        init => SetValue(ProductsTextProperty, value);
    }

    private async void NavigateTo(object sender, TappedEventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = e.Parameter as string;
        string currentRoute = Shell.Current.CurrentState.Location.ToString();
        var extractedCurrentRoute = currentRoute.Split('/').Last();
        var extractedTargetRoute = targetRoute.Split('/').Last();

        // Only navigate if the target is different from the current route
        if (!extractedCurrentRoute.Equals(extractedTargetRoute))
        {
            if (rootRoute.Equals(targetRoute)) // Validation to keep the CurrentState clean
            {
                await Shell.Current.GoToAsync(targetRoute, false);
            }
            else
            {
                await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
            }
        }
    }

    public TabBarPage()
    {
        InitializeComponent();
    }
}