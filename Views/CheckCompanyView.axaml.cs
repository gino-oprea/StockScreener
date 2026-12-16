using System;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data.Converters;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Media;
using StockScreener.ViewModels;

namespace StockScreener.Views;

public partial class CheckCompanyView : UserControl
{
    private CheckCompanyViewModel? viewModel;

    public CheckCompanyView()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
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
            Width = new GridLength(152),
        });

        for (int i = 0; i < viewModel.YearLabels.Count; i++)
        {
            columns.Add(new TableViewColumn
            {
                Header = viewModel.YearLabels[i],
                CellTemplate = YearCellTemplate(i),
                HorizontalContentAlignment = HorizontalAlignment.Right,
                MinWidth = 90,
            });
        }
    }

    private static readonly FuncValueConverter<bool, IBrush?> GrowthBrush = new(negative =>
        Avalonia.Application.Current!.FindResource(negative ? "NegativeText" : "PositiveText") as IBrush);

    /// <summary>The value, followed by its growth in a smaller green or red figure.</summary>
    private static FuncDataTemplate<FinancialRow> YearCellTemplate(int index) => new((_, _) =>
    {
        string cell = $"{nameof(FinancialRow.Cells)}[{index}]";

        var value = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        value.Bind(TextBlock.TextProperty, new ReflectionBinding($"{cell}.{nameof(FinancialCell.Value)}"));

        var growth = new TextBlock { MinWidth = 36, TextAlignment = TextAlignment.Right };
        growth.Classes.Add("growth");
        growth.Bind(TextBlock.TextProperty, new ReflectionBinding($"{cell}.{nameof(FinancialCell.Growth)}"));
        growth.Bind(TextBlock.ForegroundProperty, new ReflectionBinding($"{cell}.{nameof(FinancialCell.IsNegativeGrowth)}") { Converter = GrowthBrush });

        return new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 4,
            Children = { value, growth },
        };
    }, supportsRecycling: true);
}
