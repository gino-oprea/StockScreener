using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BL.Models;
using BL.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StockScreener.ViewModels;

/// <summary>One row of the financials table: the item name and one formatted cell per year label.</summary>
public record FinancialRow(string Item, string[] Cells);

/// <summary>The intrinsic value and its 30% and 50% margin-of-safety values, formatted.</summary>
public record IntrinsicValueRow(string IntrinsicValue, string Discounted30, string Discounted50);

public partial class CheckCompanyViewModel : ViewModelBase
{
    private readonly MainWindowViewModel main;
    private Company? company;

    public CheckCompanyViewModel(MainWindowViewModel main)
    {
        this.main = main;
    }

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(SearchCommand))] private string ticker = "";
    [ObservableProperty] private string companyName = "";
    [ObservableProperty] private string currentPrice = "";
    [ObservableProperty] private string marketCap = "";
    [ObservableProperty] private string sharesOutstanding = "";
    [ObservableProperty] private string financialDataCurrency = "";

    [ObservableProperty] private string avgEquityGrowth = "";
    [ObservableProperty] private string avgRevenueGrowth = "";
    [ObservableProperty] private string avgEPSGrowth = "";
    [ObservableProperty] private string avgFcfPerShareGrowth = "";
    [ObservableProperty] private string avgNetIncomeGrowth = "";
    [ObservableProperty] private string avgFreeCashFlowGrowth = "";
    [ObservableProperty] private string avgOperatingMarginGrowth = "";
    [ObservableProperty] private string avgROIC = "";

    [ObservableProperty] private string discountRate = "13";
    [ObservableProperty] private string growth = "";
    [ObservableProperty] private string lastFreeCashFlow = "";
    [ObservableProperty] private string terminalMultiple = "";

    /// <summary>Column headers of the year columns ("2016" … "2025", "TTM"). The view rebuilds its columns when this changes.</summary>
    [ObservableProperty] private IReadOnlyList<string> yearLabels = Array.Empty<string>();

    public ObservableCollection<FinancialRow> Financials { get; } = new();
    public ObservableCollection<IntrinsicValueRow> IntrinsicValues { get; } = new();

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(RecalculateCommand))] private bool hasCompany;

    private bool CanSearch() => !string.IsNullOrWhiteSpace(Ticker);

    [RelayCommand(CanExecute = nameof(CanSearch))]
    private async Task SearchAsync()
    {
        main.ErrorMessage = "";
        var symbol = Ticker.Trim();

        var loaded = await Task.Run(() => new CompanyDataAggregator().GetCompany(symbol));
        if (loaded == null)
        {
            main.ErrorMessage = "Company has no data or error occured!";
            return;
        }

        company = loaded;
        HasCompany = true;

        CompanyName = company.Name ?? "";
        SharesOutstanding = Format(company.SharesOutstanding, "0.000");
        CurrentPrice = Format(company.CurrentPrice, "0.00");
        MarketCap = Format(company.MarketCap, "0.000");

        AvgRevenueGrowth = Format(company.AverageRevenueGrowth);
        AvgEquityGrowth = Format(company.AverageEquityGrowth);
        Growth = Format(company.Growth);
        AvgEPSGrowth = Format(company.AverageEPSGrowth);
        AvgFcfPerShareGrowth = Format(company.AverageFCFperShareGrowth);
        AvgNetIncomeGrowth = Format(company.AverageNetIncomeGrowth);
        AvgOperatingMarginGrowth = Format(company.AverageOperatingMarginGrowth);
        AvgFreeCashFlowGrowth = Format(company.AverageFreeCashFlowGrowth);
        AvgROIC = Format(company.AverageROIC);
        TerminalMultiple = company.Average_P_FCF_Multiple?.ToString() ?? "";
        FinancialDataCurrency = company.FinancialDataCurrency ?? "";

        FillFinancials(company);
        SetIntrinsicValues(company.IntrinsicValue, company.IntrinsicValue_Discounted30, company.IntrinsicValue_Discounted50);

        var startingCashFlow = company.GetStartingCashFlow();
        if (startingCashFlow == null)
        {
            LastFreeCashFlow = "";
            main.ErrorMessage = "No positive cashflow found!";
            return;
        }
        LastFreeCashFlow = Format(startingCashFlow);
    }

    [RelayCommand(CanExecute = nameof(HasCompany))]
    private void Recalculate()
    {
        main.ErrorMessage = "";
        if (company == null)
            return;

        if (!int.TryParse(DiscountRate.Trim(), out int discount)
            || !decimal.TryParse(LastFreeCashFlow.Trim(), out decimal cashFlow)
            || !decimal.TryParse(Growth.Trim(), out decimal growthRate)
            || !decimal.TryParse(SharesOutstanding.Trim(), out decimal shares)
            || !int.TryParse(TerminalMultiple.Trim(), out int multiple))
        {
            main.ErrorMessage = "Discount rate and terminal multiple must be whole numbers; growth, free cash flow and shares must be numbers.";
            return;
        }

        try
        {
            var values = company.CalculateValues(
                discountedInterestRate: discount,
                lastCashFlow: cashFlow,
                growth: growthRate,
                sharesOutstanding: shares,
                terminalMultiple: multiple);

            SetIntrinsicValues(values[0], values[2], values[3]);
        }
        catch (Exception ex)
        {
            main.ErrorMessage = ex.Message;
        }
    }

    private void SetIntrinsicValues(decimal? value, decimal? discounted30, decimal? discounted50)
    {
        IntrinsicValues.Clear();
        IntrinsicValues.Add(new IntrinsicValueRow(Format(value), Format(discounted30), Format(discounted50)));
    }

    private void FillFinancials(Company c)
    {
        Financials.Clear();
        var f = c.Financials;
        if (f?.NetIncome == null)
        {
            YearLabels = Array.Empty<string>();
            return;
        }

        var labels = f.NetIncome.Select(v => v.Label).ToList();

        AddRow("Revenue", f.Revenue, labels);
        AddRow("Equity", f.Equity, labels);
        AddRow("EPS", f.EPS, labels);
        AddRow("FCF per Share", f.FCFperShare, labels);
        AddRow("Net Income", f.NetIncome, labels);
        AddRow("Operating Margin %", f.OperatingMargin, labels);
        AddRow("ROIC %", f.ROIC, labels);
        AddRow("Retained earnings", f.RetainedEarnings, labels);
        AddRow("Free Cash Flow", f.FreeCashFlow, labels);
        AddRow("Capital Expenditures", f.CapitalExpenditures, labels);
        AddRow("Short Term Debt", f.ShortTermDebt, labels);
        AddRow("Long Term Debt", f.LongTermDebt, labels);
        AddRow("Cash and Equivalents", f.Cash, labels);
        AddRow("Shares Outstanding", f.Shares, labels);

        YearLabels = labels;
    }

    /// <summary>Values are matched to columns by label, so a statement missing a year leaves that cell empty.</summary>
    private void AddRow(string item, List<YearVal>? values, List<string> labels)
    {
        if (values == null || values.Count == 0)
            return;

        var cells = new string[labels.Count];
        foreach (var v in values)
        {
            int i = labels.IndexOf(v.Label);
            if (i >= 0)
                cells[i] = Format(v.Value) + (v.Growth != null ? "   (" + Format(v.Growth, "0.0") + "%)" : "");
        }
        Financials.Add(new FinancialRow(item, cells));
    }

    private static string Format(decimal? value, string format = "0.00") =>
        string.Format("{0:" + format + "}", value);
}
