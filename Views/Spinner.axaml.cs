using Avalonia.Controls;

namespace StockScreener.Views;

/// <summary>Small circular loading indicator, shown while a search or a screening run is busy.</summary>
public partial class Spinner : UserControl
{
    public Spinner()
    {
        InitializeComponent();
    }
}
