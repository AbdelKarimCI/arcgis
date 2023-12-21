using Microsoft.Maui.Controls;

namespace ArcGis.Mobile.Maui;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(mainPage);
    }
}
