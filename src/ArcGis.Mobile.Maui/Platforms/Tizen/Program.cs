using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Tizen.Applications;

namespace ArcGis.Mobile.Maui;

public class Program : MauiApplication
{
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

    public static void Main(string[] args)
    {
        var app = new Program();
        app.Run(args);
    }
}
