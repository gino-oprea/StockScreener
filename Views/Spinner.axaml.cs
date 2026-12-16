using System;
using System.Threading;
using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace StockScreener.Views;

/// <summary>
/// Small circular loading indicator, shown while a search or a screening run is busy.
/// The rotation runs from code while the spinner is in a window: an infinite style animation
/// does not restart when the spinner leaves the window and comes back, as it does on a tab switch.
/// </summary>
public partial class Spinner : UserControl
{
    private static readonly Animation Rotation = new()
    {
        Duration = TimeSpan.FromSeconds(0.8),
        IterationCount = IterationCount.Infinite,
        Children =
        {
            new KeyFrame { Cue = new Cue(0d), Setters = { new Setter(RotateTransform.AngleProperty, 0d) } },
            new KeyFrame { Cue = new Cue(1d), Setters = { new Setter(RotateTransform.AngleProperty, 360d) } },
        },
    };

    private CancellationTokenSource? spinning;

    public Spinner()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        spinning?.Cancel();
        spinning = new CancellationTokenSource();
        _ = Rotation.RunAsync(SpinnerArc, spinning.Token);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        spinning?.Cancel();
        spinning = null;
        base.OnDetachedFromVisualTree(e);
    }
}
