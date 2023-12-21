using System.Windows;
using Esri.ArcGISRuntime;

namespace ArcGis.Desktop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ArcGISRuntimeEnvironment.ApiKey = Environment.GetEnvironmentVariable("ARCGIS_API_KEY") ??
                                          "INSÉRER_VOTRE_CLÉ_ARCGIS";
    }
}
