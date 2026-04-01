using Microsoft.Extensions.Logging;
using myApp.Data;
using myApp.ViewModels;
using myApp.Views;

namespace myApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddDbContext<AppDbContext>();

            // Register ViewModel and Page as a Singleton for Product Details
            builder.Services.AddTransient<ProductDetailsViewModel>();
            builder.Services.AddTransient<ProductDetailsView>();

            // Register ViewModel and Page as a Singleton for Order Summary
            builder.Services.AddTransient<OrderSummaryViewModel>();
            builder.Services.AddTransient<OrderSummaryView>();

            // Register ViewModel and Page as a Singleton for Client Selection
            builder.Services.AddTransient<ClientSelectionViewModel>();
            builder.Services.AddTransient<ClientSelectionView>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
