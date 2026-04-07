using Odis.Controls;

namespace Odis.Views;

public partial class ClientCreationView : TabBarPage
{
	public ClientCreationView()
	{
		InitializeComponent();
	}
    async void navigateBack(object sender, EventArgs e)
    {
        string rootRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteRoot"];
        var targetRoute = (string)Microsoft.Maui.Controls.Application.Current.Resources["RouteClientSelection"];
        await Shell.Current.GoToAsync(rootRoute + "/" + targetRoute, false);
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
	{

	}
}