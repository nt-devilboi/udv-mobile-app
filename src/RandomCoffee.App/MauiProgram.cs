using Microsoft.Extensions.Logging;
using RandomCoffee.App.Services;
using RandomCoffee.App.ViewModels;
using RandomCoffee.App.Views;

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

        builder.Services.AddSingleton<ProfileViewModel>();
        builder.Services.AddSingleton<ProfilePage>();
        builder.Services.AddSingleton<SearchViewModel>();
        builder.Services.AddSingleton<SearchPage>();
        builder.Services.AddSingleton<MeetingsViewModel>();
        builder.Services.AddSingleton<MeetingsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
