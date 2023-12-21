using Esri.ArcGISRuntime;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

namespace ArcGis.Mobile.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => { });

        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        ArcGISRuntimeEnvironment.ApiKey = Environment.GetEnvironmentVariable("ARCGIS_API_KEY") ?? "INSERER_VOTRE_CLE_ARCGIS";

        return builder.Build();
    }
}
