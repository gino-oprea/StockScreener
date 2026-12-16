using BL;
using CommunityToolkit.Mvvm.ComponentModel;

namespace StockScreener.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        CheckCompany = new CheckCompanyViewModel(this);
        Screener = new ScreenerViewModel(this);
    }

    public string Title => $"Stock Screener - {AppSettings.Current.DataSource}";

    public CheckCompanyViewModel CheckCompany { get; }
    public ScreenerViewModel Screener { get; }

    /// <summary>Shown in red below the tabs; shared by both tabs, as in the WinForms app.</summary>
    [ObservableProperty]
    private string errorMessage = "";
}
