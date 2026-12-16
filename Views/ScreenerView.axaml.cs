using System;
using Avalonia.Controls;
using StockScreener.ViewModels;

namespace StockScreener.Views;

public partial class ScreenerView : UserControl
{
    private ScreenerViewModel? viewModel;

    public ScreenerView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (viewModel != null)
            viewModel.CompaniesRefreshed -= OnCompaniesRefreshed;

        viewModel = DataContext as ScreenerViewModel;

        if (viewModel != null)
            viewModel.CompaniesRefreshed += OnCompaniesRefreshed;
    }

    /// <summary>Show the newest match, as the WinForms grid did.</summary>
    private void OnCompaniesRefreshed(object? sender, EventArgs e)
    {
        if (viewModel?.Companies.Count > 0)
            CompaniesTable.ScrollIntoView(viewModel.Companies.Count - 1);
    }
}
