using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using BL.Models;
using BL.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StockScreener.ViewModels;

/// <summary>One result row of the screener, formatted as in the WinForms app.</summary>
public record ScreenedCompanyRow(
    string Ticker, string Name, string PE, string Price,
    string IntrinsicValue, string IntrinsicValue50, string PriceValueDelta,
    string ROIC, string Growth, string TerminalMultiple);

public record PriceFilterOption(PriceFilter Value, string Name)
{
    public override string ToString() => Name;
}

public partial class ScreenerViewModel : ViewModelBase
{
    private static readonly TimeSpan ResultsRefreshInterval = TimeSpan.FromSeconds(30);

    private readonly MainWindowViewModel main;
    private CompaniesScreener screener = new();
    private readonly DispatcherTimer progressTimer;
    private BackgroundWorker? cancellation;
    private DateTime lastResultsRefresh;

    public ScreenerViewModel(MainWindowViewModel main)
    {
        this.main = main;
        selectedPriceFilter = PriceFilters.First(f => f.Value == PriceFilter.MOS30);
        progressTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        progressTimer.Tick += (_, _) => UpdateProgress();
    }

    public IReadOnlyList<PriceFilterOption> PriceFilters { get; } =
    [
        new(PriceFilter.IntrinsicValue, "Intrinsic Value"),
        new(PriceFilter.MOS10, "MOS 10%"),
        new(PriceFilter.MOS30, "MOS 30%"),
        new(PriceFilter.MOS50, "MOS 50%"),
        new(PriceFilter.IntrinsicValuePremium10, "Premium 10%"),
        new(PriceFilter.IntrinsicValuePremium20, "Premium 20%"),
        new(PriceFilter.Unlimited, "Unlimited"),
    ];

    [ObservableProperty] private PriceFilterOption selectedPriceFilter;
    [ObservableProperty] private string rateOfReturn = "13";
    [ObservableProperty] private string minAvgEqGrowth = "0";
    [ObservableProperty] private string minAvgRevenueGrowth = "0";
    [ObservableProperty] private string minAvgEPSGrowth = "0";
    [ObservableProperty] private string minAvgFcfGrowth = "0";
    [ObservableProperty] private string minAvgROIC = "10";

    [ObservableProperty] private string currentTicker = "";
    [ObservableProperty] private string progress = "";
    [ObservableProperty] private string matchesSummary = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand), nameof(StopCommand))]
    private bool isRunning;

    public ObservableCollection<ScreenedCompanyRow> Companies { get; } = new();

    /// <summary>Raised after the rows are replaced, so the view can scroll to the last one.</summary>
    public event EventHandler? CompaniesRefreshed;

    private bool CanStart() => !IsRunning;
    private bool CanStop() => IsRunning;

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync()
    {
        main.ErrorMessage = "";
        CurrentTicker = "";
        Progress = "";
        Companies.Clear();
        MatchesSummary = "";

        var filter = GetFilter();
        if (filter == null)
        {
            main.ErrorMessage = "All filter values must be whole numbers.";
            return;
        }

        // GetFilteredCompanies only reads CancellationPending; the worker itself is never run.
        // A new screener per run, so its progress fields and results start empty.
        screener = new CompaniesScreener();
        var worker = new BackgroundWorker { WorkerSupportsCancellation = true };
        cancellation = worker;
        IsRunning = true;
        lastResultsRefresh = DateTime.Now;
        progressTimer.Start();

        try
        {
            var result = await Task.Run(() => screener.GetFilteredCompanies(filter, worker));

            if (worker.CancellationPending)
                main.ErrorMessage = "Cancelled";
            else
                ShowCompanies(result);
        }
        catch (Exception ex)
        {
            main.ErrorMessage = ex.ToString();
        }
        finally
        {
            progressTimer.Stop();
            IsRunning = false;
            cancellation = null;
            CurrentTicker = "";
            Progress = "";
        }
    }

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void Stop() => cancellation?.CancelAsync();

    private void UpdateProgress()
    {
        CurrentTicker = screener.currentTicker ?? "";
        Progress = screener.progress ?? "";

        if (DateTime.Now - lastResultsRefresh < ResultsRefreshInterval)
            return;
        lastResultsRefresh = DateTime.Now;

        try
        {
            // The screener adds to this list on its worker thread, so copy it first.
            var current = screener.currentfilteredCompanies?.ToList();
            if (current != null && current.Count > 0)
                ShowCompanies(current);
        }
        catch (InvalidOperationException)
        {
            // The list changed while it was copied; the next refresh will catch up.
        }
    }

    private void ShowCompanies(List<Company> companies)
    {
        Companies.Clear();
        foreach (var c in companies)
            Companies.Add(ToRow(c));
        MatchesSummary = companies.Count == 1 ? "1 match" : $"{companies.Count} matches";
        CompaniesRefreshed?.Invoke(this, EventArgs.Empty);
    }

    private CompanyFilter? GetFilter()
    {
        if (!int.TryParse(RateOfReturn.Trim(), out int rate)
            || !int.TryParse(MinAvgEqGrowth.Trim(), out int eq)
            || !int.TryParse(MinAvgRevenueGrowth.Trim(), out int rev)
            || !int.TryParse(MinAvgEPSGrowth.Trim(), out int eps)
            || !int.TryParse(MinAvgFcfGrowth.Trim(), out int fcf)
            || !int.TryParse(MinAvgROIC.Trim(), out int roic))
            return null;

        return new CompanyFilter
        {
            PriceFilter = SelectedPriceFilter.Value,
            DiscountRate = rate,
            MinAvgEqGrowth = eq,
            MinAvgRevenueGrowth = rev,
            MinAvgEPSGrowth = eps,
            MinAvgFreeCashFlowGrowth = fcf,
            MinAvgROIC = roic,
        };
    }

    private static ScreenedCompanyRow ToRow(Company c) => new(
        c.Ticker ?? "",
        c.Name ?? "",
        Format(c.PE_Ratio),
        Format(c.CurrentPrice),
        Format(c.IntrinsicValue),
        Format(c.IntrinsicValue_Discounted50),
        Format((c.CurrentPrice / c.IntrinsicValue - 1) * 100),
        Format(c.AverageROIC),
        Format(c.Growth),
        string.Format("{0:0}", c.Average_P_FCF_Multiple));

    private static string Format(decimal? value) => string.Format("{0:0.00}", value);
}
