using CatApp.Services;
using CatApp.ViewModels;
using CatApp.Views;
using Microsoft.Extensions.Logging;

namespace CatApp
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

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<CatApiService>();

            // viewmodels
            builder.Services.AddSingleton<CatsListViewModel>();
            builder.Services.AddTransient<CatDetailViewModel>();
            builder.Services.AddTransient<AddCatViewModel>();

            // pages
            builder.Services.AddSingleton<CatsListPage>();
            builder.Services.AddTransient<CatDetailPage>();
            builder.Services.AddTransient<AddCatPage>();

            return builder.Build();
        }
    }
}