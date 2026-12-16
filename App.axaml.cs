using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using StockScreener.ViewModels;
using StockScreener.Views;

namespace StockScreener;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            try
            {
                _ = BL.AppSettings.Current;
                desktop.MainWindow = new MainWindow { DataContext = new MainWindowViewModel() };
            }
            catch (InvalidOperationException ex)
            {
                // settings.json or the data folder is invalid: show why, and exit when the window closes.
                desktop.MainWindow = new ErrorWindow(ex.Message);
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}
