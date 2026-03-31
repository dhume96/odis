using Microsoft.Extensions.Logging;
using myApp.Data;
using myApp.ProductDetialsViewModel;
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

            // Register ViewModel as a Singleton
            builder.Services.AddTransient<ProductDetailsViewModel>();
            // Register the View (Page)
            builder.Services.AddTransient<ProductDetialsView>();

            // Register ViewModel as a Singleton
            builder.Services.AddTransient<CreateOrderViewModel>();
            // Register the View (Page)
            builder.Services.AddTransient<CreateOrderView>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
