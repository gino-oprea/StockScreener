using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StockScreener.Views;

/// <summary>Startup error message (invalid settings.json or data folder). Closing it exits the app.</summary>
public partial class ErrorWindow : Window
{
    public ErrorWindow() : this("") { }

    public ErrorWindow(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
    }

    private void OnOk(object? sender, RoutedEventArgs e) => Close();
}
