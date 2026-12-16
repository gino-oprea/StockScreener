using System;
using Avalonia.Controls;

namespace StockScreener.Views;

public partial class MainWindow : Window
{
    /// <summary>Largest share of the screen's working area the window takes when it opens.</summary>
    private const double MaxScreenShare = 0.92;

    public MainWindow()
    {
        InitializeComponent();
        Opened += (_, _) => FitToScreen();
    }

    /// <summary>Shrinks the default size on small or high-DPI screens, and re-centers the window.</summary>
    private void FitToScreen()
    {
        var screen = Screens.ScreenFromWindow(this) ?? Screens.Primary;
        if (screen == null)
            return;

        var area = screen.WorkingArea.Size.ToSize(screen.Scaling);
        double width = Math.Max(MinWidth, Math.Min(Width, area.Width * MaxScreenShare));
        double height = Math.Max(MinHeight, Math.Min(Height, area.Height * MaxScreenShare));
        if (width == Width && height == Height)
            return;

        Width = width;
        Height = height;
        var origin = screen.WorkingArea.Position;
        Position = new Avalonia.PixelPoint(
            origin.X + (int)((area.Width - width) * screen.Scaling / 2),
            origin.Y + (int)((area.Height - height) * screen.Scaling / 2));
    }
}
