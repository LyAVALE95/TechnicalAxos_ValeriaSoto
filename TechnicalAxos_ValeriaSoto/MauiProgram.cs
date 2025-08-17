using Microsoft.Extensions.Logging;
using TechnicalAxos_ValeriaSoto.Services;
using Microsoft.Extensions.DependencyInjection;
//using Windows.Devices.Bluetooth;
using TechnicalAxos_ValeriaSoto.ViewModels;
using TechnicalAxos_ValeriaSoto.Views;

namespace TechnicalAxos_ValeriaSoto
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

            builder.Services.AddSingleton<INetworkService, NetworkService>();
            builder.Services.AddSingleton<IPicturePickerService, PicturePickerService>();
            builder.Services.AddSingleton<ICountryService, CountryService>();
            builder.Services.AddSingleton<IAppInfoService, AppInfoService>();

            builder.Services.AddSingleton<PictureViewModel>();
            builder.Services.AddSingleton<CountryViewModel>();

            builder.Services.AddSingleton<PicturePage>();
            builder.Services.AddSingleton<CountriesPage>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
