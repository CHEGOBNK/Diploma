using Microsoft.Extensions.Logging;
using TWAD.Core.Interfaces;
using TWAD.Core.Services;
using TWAD.Data;
using TWAD.Pages;
using TWAD.Services;
using TWAD.ViewModels;
using UraniumUI;
using ZXing.Net.Maui.Controls;
using CommunityToolkit.Maui;

namespace TWAD
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseBarcodeReader()
                .UseUraniumUI()
                .UseUraniumUIMaterial()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddMaterialIconFonts();
                });


            builder.Services.AddSingleton<IAccountRepository, SqliteRepository>();

#if ANDROID
            builder.Services.AddSingleton<ISecureVault, TWAD.Platforms.Android.AndroidSecureVault>();
#elif WINDOWS
            builder.Services.AddSingleton<ISecureVault, TWAD.Platforms.Windows.WindowsSecureVault>();
#endif

            builder.Services.AddSingleton<AccountService>();
            builder.Services.AddSingleton<TimerService>();
            builder.Services.AddSingleton<QrScannerService>();
            builder.Services.AddSingleton<ExportService>();

            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<AddAccountViewModel>();
            builder.Services.AddTransient<ExportImportViewModel>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AddAccountPage>();
            builder.Services.AddTransient<ExportImportPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
