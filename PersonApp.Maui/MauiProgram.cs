using Microsoft.Extensions.Logging;
using PersonApp.Core.Repositories;
using PersonApp.Core.ViewModels;

namespace PersonApp.Maui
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

            // SOLID: Vi registrerer vores repository og ViewModel centralt her
            builder.Services.AddSingleton<IPersonRepository, InMemPersonRepository>();
            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<MainPage>(); // Selve viewet skal også kende DI

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
