using Microsoft.Extensions.Logging;
using RandomCoffee.App.Services;

namespace RandomCoffee.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Manrope-Regular.ttf", "ManropeRegular");
                fonts.AddFont("Manrope-SemiBold.ttf", "ManropeSemiBold");
                fonts.AddFont("Manrope-ExtraBold.ttf", "ManropeExtraBold");
                fonts.AddFont("Unbounded-Bold.ttf", "UnboundedBold");
            });

        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<AlertService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
