using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using StockScreener.ViewModels;

namespace StockScreener.Views;

public partial class CheckCompanyView : UserControl
{
    private CheckCompanyViewModel? viewModel;

    public CheckCompanyView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(System.EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (viewModel != null)
            viewModel.PropertyChanged -= OnViewModelPropertyChanged;

        viewModel = DataContext as CheckCompanyViewModel;

        if (viewModel != null)
            viewModel.PropertyChanged += OnViewModelPropertyChanged;

        BuildFinancialsColumns();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CheckCompanyViewModel.YearLabels))
            BuildFinancialsColumns();
    }

    /// <summary>The year columns depend on the company's data, so they cannot be declared in XAML.</summary>
    private void BuildFinancialsColumns()
    {
        var columns = FinancialsTable.Columns;
        columns.Clear();

        if (viewModel == null || viewModel.YearLabels.Count == 0)
            return;

        columns.Add(new TableViewColumn
        {
            Header = "Item",
            Binding = new ReflectionBinding(nameof(FinancialRow.Item)),
            Width = new GridLength(1.4, GridUnitType.Star),
        });

        for (int i = 0; i < viewModel.YearLabels.Count; i++)
        {
            columns.Add(new TableViewColumn
            {
                Header = viewModel.YearLabels[i],
                Binding = new ReflectionBinding($"{nameof(FinancialRow.Cells)}[{i}]"),
                HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Right,
            });
        }
    }
}
