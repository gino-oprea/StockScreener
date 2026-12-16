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

/// <summary>One cell of the financials table: the value, and its growth over the previous year if there is one.</summary>
public record FinancialCell(string Value, string Growth, bool IsNegativeGrowth);

/// <summary>One row of the financials table: the item name and one cell per year label (null when the year is missing).</summary>
public record FinancialRow(string Item, FinancialCell?[] Cells);


/// <summary>Valuation inputs and results as the search calculated them, before any user override.</summary>
public record CalculatedValuation(string DiscountRate, string Growth, string LastFreeCashFlow, string TerminalMultiple,
    string SharesOutstanding, decimal? IntrinsicValue, decimal? IntrinsicValue30, decimal? IntrinsicValue50);

public partial class CheckCompanyViewModel : ViewModelBase
{
    private readonly MainWindowViewModel main;
    private Company? company;

    /// <summary>Discount rate the search values companies at (the default of <see cref="CompanyDataAggregator.GetCompany"/>).</summary>
    private const string CalculatedDiscountRate = "13";

    /// <summary>The inputs and results as calculated by the search, restored by <see cref="ResetInputsCommand"/>.</summary>
    private CalculatedValuation? calculated;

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
    [ObservableProperty] private string intrinsicValue = "";
    [ObservableProperty] private string intrinsicValue30 = "";
    [ObservableProperty] private string intrinsicValue50 = "";

    /// <summary>How the current price compares with the intrinsic value, e.g. "Price is 25% below intrinsic value".</summary>
    [ObservableProperty] private string priceVsValue = "";

    /// <summary>True when the price is above the intrinsic value: the comparison text is then red, otherwise green.</summary>
    [ObservableProperty] private bool isPriceAboveValue;

    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(RecalculateCommand), nameof(ResetInputsCommand))] private bool hasCompany;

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

        DiscountRate = CalculatedDiscountRate;
        FillFinancials(company);
        SetIntrinsicValues(company.IntrinsicValue, company.IntrinsicValue_Discounted30, company.IntrinsicValue_Discounted50);

        var startingCashFlow = company.GetStartingCashFlow();
        LastFreeCashFlow = Format(startingCashFlow);
        if (startingCashFlow == null)
            main.ErrorMessage = "No positive cashflow found!";

        // Snapshot before any Recalculate, which changes the company's values.
        calculated = new CalculatedValuation(DiscountRate, Growth, LastFreeCashFlow, TerminalMultiple, SharesOutstanding,
            company.IntrinsicValue, company.IntrinsicValue_Discounted30, company.IntrinsicValue_Discounted50);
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

    /// <summary>Restores the valuation inputs and the intrinsic values the search calculated.</summary>
    [RelayCommand(CanExecute = nameof(HasCompany))]
    private void ResetInputs()
    {
        if (calculated == null)
            return;

        main.ErrorMessage = "";
        DiscountRate = calculated.DiscountRate;
        Growth = calculated.Growth;
        LastFreeCashFlow = calculated.LastFreeCashFlow;
        TerminalMultiple = calculated.TerminalMultiple;
        SharesOutstanding = calculated.SharesOutstanding;
        SetIntrinsicValues(calculated.IntrinsicValue, calculated.IntrinsicValue30, calculated.IntrinsicValue50);
    }

    private void SetIntrinsicValues(decimal? value, decimal? discounted30, decimal? discounted50)
    {
        IntrinsicValue = Format(value);
        IntrinsicValue30 = Format(discounted30);
        IntrinsicValue50 = Format(discounted50);

        var price = company?.CurrentPrice;
        if (price == null || value == null || value <= 0)
        {
            PriceVsValue = "";
            return;
        }
        var delta = (price.Value / value.Value - 1) * 100;
        IsPriceAboveValue = delta > 0;
        PriceVsValue = $"Price {price.Value:0.00} is {Math.Abs(delta):0}% {(delta >= 0 ? "above" : "below")} the intrinsic value";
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
        AddRow("Net Income", f.NetIncome, labels);
        AddRow("Free Cash Flow", f.FreeCashFlow, labels);
        AddRow("EPS", f.EPS, labels);
        AddRow("FCF per Share", f.FCFperShare, labels);
        AddRow("Capital Expenditures", f.CapitalExpenditures, labels);
        AddRow("Cash and Equivalents", f.Cash, labels);
        AddRow("Shares Outstanding", f.Shares, labels);
        AddRow("Retained earnings", f.RetainedEarnings, labels);
        AddRow("Short Term Debt", f.ShortTermDebt, labels);
        AddRow("Long Term Debt", f.LongTermDebt, labels);
        AddRow("Operating Margin %", f.OperatingMargin, labels);
        AddRow("ROIC %", f.ROIC, labels);

        YearLabels = labels;
    }

    /// <summary>Values are matched to columns by label, so a statement missing a year leaves that cell empty.</summary>
    private void AddRow(string item, List<YearVal>? values, List<string> labels)
    {
        if (values == null || values.Count == 0)
            return;

        var cells = new FinancialCell?[labels.Count];
        foreach (var v in values)
        {
            int i = labels.IndexOf(v.Label);
            if (i >= 0)
                cells[i] = new FinancialCell(Format(v.Value), FormatGrowth(v.Growth), v.Growth < 0);
        }
        Financials.Add(new FinancialRow(item, cells));
    }

    private static string Format(decimal? value, string format = "0.00") =>
        string.Format("{0:" + format + "}", value);

    /// <summary>"+15.9%" / "-2.0%"; whole percents from 100% up, so outliers like -8850% still fit the cell.</summary>
    private static string FormatGrowth(decimal? growth) => growth switch
    {
        null => "",
        _ when Math.Abs(growth.Value) >= 100 => string.Format("{0:+0;-0;0}%", growth),
        _ => string.Format("{0:+0.0;-0.0;0.0}%", growth),
    };
}
