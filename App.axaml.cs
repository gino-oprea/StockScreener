using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using StockScreener.ViewModels;
using StockScreener.Views;

namespace StockScreener;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        // The theme's tab template fixes the selected-tab underline at 16 px, centered, as a template value
        // that styles cannot override. Stretch it under the whole tab instead.
        TemplatedControl.TemplateAppliedEvent.AddClassHandler<TabItem>((_, e) =>
        {
            if (e.NameScope.Find<Rectangle>("PART_SelectedPipe") is { } pipe)
            {
                pipe.Width = double.NaN;
                pipe.HorizontalAlignment = HorizontalAlignment.Stretch;
                pipe.Margin = new Thickness(4, 0);
            }
        });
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
