using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using ErciBell.ViewModels;
using ErciBell.Views;
using SukiUI;
using SukiUI.Models;

namespace ErciBell;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var morado = new SukiColorTheme("ErciBell", Colors.MediumPurple, Color.Parse("#18022F"));
        var tema = SukiTheme.GetInstance();
        tema.AddColorTheme(morado);
        tema.ChangeColorTheme(morado);
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}