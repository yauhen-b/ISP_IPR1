using ISP_IPR1.Pages;
using ISP_IPR1.Services;
using Microsoft.Extensions.Logging;

namespace ISP_IPR1;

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

        builder.Services.AddHttpClient<IRateService, RateService>(opt =>
        {
            opt.BaseAddress = new Uri("https://api.nbrb.by/exrates/rates");
        });

        builder.Services.AddTransient<CurrencyConverterPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}