using RandomLinqSolid.Services;
using RandomLinqSolid.ModelViews;
using Microsoft.Extensions.Logging;

namespace RandomLinqSolid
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

            // Servicio (DIP - Dependency Inversion)
            builder.Services.AddSingleton<IRandomService, RandomService>();

            // ViewModel
            builder.Services.AddSingleton<MainViewModel>();

            // Vista
            builder.Services.AddSingleton<MainPage>();

            return builder.Build();
        }
    }
}
