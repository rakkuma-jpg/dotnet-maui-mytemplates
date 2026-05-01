using MauiAppTest.ViewModels;
using MauiAppTest.Views.Pages;
using Microsoft.Extensions.Logging;
using Sharpnado.Tabs;

namespace MauiAppTest
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSharpnadoTabs(loggerEnable: false)
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Add services here
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainViewModel>();

            // Add debug logging in debug mode
#if DEBUG
            builder.Logging.AddDebug(); 
#endif

            return builder.Build();
        }
    }
}
