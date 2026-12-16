# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Avalonia (.NET 9, Windows) stock screener. It estimates intrinsic value with a 10-year discounted cash flow model, using fundamentals from DeepValueHunter.com or Roic.ai stored as local JSON and live prices scraped from Finviz.

## Commands

```bash
dotnet build StockScreener.sln
```

Run the app from its output directory, because the data folder is resolved against the current directory (see below). `dotnet run` from the repo root starts the app but finds no data:

```powershell
Set-Location bin\Debug\net9.0-windows7.0; .\StockScreener.exe
```

There is no test project and no lint configuration.

## Projects

- `StockScreener.csproj` (repo root, `net9.0-windows7.0`, kept so the output folder that holds the data does not move): the Avalonia 12 UI, MVVM with CommunityToolkit.Mvvm. `MainWindow` has two tabs, `Views/CheckCompanyView` and `Views/ScreenerView`, each with a view model in `ViewModels/`, matched by `ViewLocator`. Tables use the built-in `TableView`, not the deprecated DataGrid package. The financials table's year columns are created in `CheckCompanyView.axaml.cs` from `YearLabels`. Numeric text boxes use the attached `Behaviors/NumericInput.Kind`. The `BL/` folder sits inside this project's directory and is excluded with `Compile Remove="BL\**"` (and `AvaloniaXaml Remove`).
- `BL/BL.csproj` (`net9.0`): data loading, scraping and valuation. It has no UI dependency. Its HTTP code blocks on async calls, so the UI calls it through `Task.Run`, never on the UI thread, where it would deadlock.

## Data source and local data

`settings.json` (repo root, copied to the output folder when newer, read once at startup from the exe's folder by `BL/AppSettings.cs`) selects the data source (`DeepValueHunter` or `RoicAI`) and its folder. Folders are relative to the current directory. `App.OnFrameworkInitializationCompleted` shows `ErrorWindow` instead of the main window if the settings or the folder are invalid.

Each data folder has one subfolder per ticker. Folder names are uppercase, and share classes use a dash. The data lives under the gitignored `bin/` output, so deleting `bin/` deletes it. No code in this repo downloads it.

- **DeepValueHunter:** one `{TICKER}_financials.json`. Values are keyed by section (`income`, `balance`, `cashflow`, `keydata`), `annual`/`quarterly`, period (`"2025"`, `"TTM"`) and currency. `keydata` has no currency level and is in the reported currency.
- **RoicAI:** one `{TICKER}_{dataset}.json` per dataset: `profile`, `income_statement`, `balance_sheet`, `cash_flow_statement`, `per_share_data`, `profitability_ratios` and `valuation_multiples`. No TTM.

To add a source: add raw models and an adapter in their own folder, a `DataSource` value, and a case in `CompanyDataAggregator.GetFinancialData`.

## Data flow

`CompanyDataAggregator.GetCompany(ticker)` (`BL/Services`) is the pipeline for both the single-ticker search and the bulk screener:

1. Deserialize the ticker's JSON into the raw model of the selected source: `DeepValueHunterCompany` or `RoicAiCompany`.
2. `CompanyDeepValueHunterAdapter` or `CompanyRoicAiAdapter` maps that to `Company`/`Financials` (`BL/Models`, the domain model, which also contains the valuation logic). The raw models and adapters are in `BL/DeepValueHunter.com` (namespace `BL.DeepValueHunter`) and `BL/RoicAI`; the JSON file loading is in `CompanyDataAggregator`.
3. `FinvizHelper` adds name, current price, market cap and P/E. This needs `SharesOutstanding` and `EPS` from step 2, so the order matters.
4. `Company.CalculateValues()` sets `Growth`, the terminal multiple, the intrinsic value and the 10/30/50% margin-of-safety values. It is the only public calculation method and must run after the model is populated. `CheckCompanyViewModel.Recalculate` also calls it with user-entered overrides to recalculate the intrinsic value.

`CompaniesScreener.GetFilteredCompanies` (also `BL/Services`) runs this for every ticker folder, sleeping 200-400 ms between companies to throttle Finviz requests. It takes a `BackgroundWorker` only to read `CancellationPending`: `ScreenerViewModel` runs it with `Task.Run`, cancels with `CancelAsync()`, and a `DispatcherTimer` polls its public fields (`currentTicker`, `progress` every 500 ms, `currentfilteredCompanies` every 30 s) to show live progress.

## Conventions and pitfalls

- **Ordering:** `Financials` lists hold the latest 10 fiscal years, oldest first, plus TTM at the end for DeepValueHunter. `.Last()` is the latest value. Roic.ai JSON is newest first, so its adapter reverses it.
- **TTM:** it counts as the latest year in the averages, except when `YearVal.ExcludedFromAverages` is set because it is not newer than the last fiscal year. This is decided per statement, since their TTM end dates can differ. A TTM older than the last fiscal year gets a null value. New averages must respect this flag.
- **Currency:** the DeepValueHunter adapter uses the quote currency (USD) values, also for foreign filers. Roic.ai values are in the reported currency, while Finviz prices are in USD.
- **Alignment:** the DeepValueHunter adapter matches by period key. The Roic.ai adapter pairs values with years by list index, using income-statement years for balance sheet and cash flow data, and profitability-ratio years for per-share data.
- **Units:** statement totals and share counts are divided by 1e9 (billions). EPS, FCF per share, margins and ROIC are not scaled.
- **Valuation rules:** `Growth` is the mean of the growth averages (operating margin and ROIC excluded), capped at 15. The terminal multiple is the median historical P/FCF capped at 15, or floored `Growth` if higher. If book equity exceeds the DCF result, equity is used as the intrinsic value.
- **Swallowed errors:** `GetCompany` catches everything and returns `null`, and the screener loop has an empty `catch`. Missing data or a broken scrape therefore shows up as missing results, not an error. Break inside those catches when debugging.
- **Finviz scraping** matches CSS class names line by line, and the company name is read from two lines after its match. When names or prices go missing, check `FinvizHelper` and the URL in `CompanyDataAggregator.GetGeneralInfo` against the current page first.
- Some code comments are in Romanian.
