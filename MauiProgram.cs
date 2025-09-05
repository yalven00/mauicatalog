using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using MauiAppCatalog.Models;
using MauiAppCatalog.Views;
using MauiAppCatalog.ViewModels;
using MauiAppCatalog.Services;

namespace MauiAppCatalog
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();

            builder.Services.AddSingleton<IDatabaseService>(provider =>
          new DatabaseService("server=your_server;database=your_db;user=your_user;password=your_password"));

            builder.Services.AddSingleton<ProductsViewModel>();
            builder.Services.AddSingleton<ProductsPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}