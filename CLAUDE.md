# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Windows Forms (.NET 9) stock screener. It estimates intrinsic value with a 10-year discounted cash flow model, using Roic.ai fundamentals stored as local JSON and live prices scraped from Finviz.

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

- `StockScreener.csproj` (repo root, `net9.0-windows7.0`): the UI, all in `Form1`. The `BL/` folder sits inside this project's directory and is excluded with `Compile Remove="BL\**"`.
- `BL/BL.csproj` (`net9.0`): data loading, scraping and valuation. It has no WinForms dependency.

## Local data (not in git)

`Constants.WorkingDirectory` is a relative path to a folder with one subfolder per ticker. Folder names are uppercase, and share classes use a dash. Each holds `{TICKER}_{dataset}.json`, where the datasets loaded are `profile`, `income_statement`, `balance_sheet`, `cash_flow_statement`, `per_share_data`, `profitability_ratios` and `valuation_multiples`. The data lives under the gitignored `bin/` output, so deleting `bin/` deletes it. No code in this repo downloads it.

## Data flow

`CompanyDataAggregator.GetCompany(ticker)` (`BL/Services`) is the pipeline for both the single-ticker search and the bulk screener:

1. Deserialize the ticker's JSON files into `RoicAiCompany` (the raw API shape).
2. `CompanyRoicAiAdapter` maps that to `Company`/`Financials` (`BL/Models`, the domain model, which also contains the valuation logic). The raw models and the adapter are in `BL/RoicAI`; the JSON file loading is in `CompanyDataAggregator`.
3. `FinvizHelper` adds name, current price, market cap and P/E. This needs `SharesOutstanding` and `EPS` from step 2, so the order matters.
4. `Company.CalculateValues()` sets `Growth`, the terminal multiple, the intrinsic value and the 10/30/50% margin-of-safety values. It is the only public calculation method and must run after the model is populated. `Form1` also calls it with user-entered overrides to recalculate the intrinsic value.

`CompaniesScreener.GetFilteredCompanies` (also `BL/Services`) runs this for every ticker folder, sleeping 200-400 ms between companies to throttle Finviz requests. It runs on a `BackgroundWorker`; `Form1` timers poll its public fields (`currentTicker`, `progress`, `currentfilteredCompanies`) to show live progress.

## Conventions and pitfalls

- **Ordering:** the JSON is newest year first. The adapter keeps the latest 10 years and reverses them, so `Financials` lists are oldest first and `.Last()` is the latest year.
- **Alignment:** the adapter pairs values with years by list index, using income-statement years for balance sheet and cash flow data, and profitability-ratio years for per-share data.
- **Units:** statement totals and share counts are divided by 1e9 (billions). EPS, FCF per share, margins and ROIC are not scaled.
- **Valuation rules:** `Growth` is the mean of the growth averages (operating margin and ROIC excluded), capped at 15. The terminal multiple is the median historical P/FCF capped at 15, or floored `Growth` if higher. If book equity exceeds the DCF result, equity is used as the intrinsic value.
- **Swallowed errors:** `GetCompany` catches everything and returns `null`, and the screener loop has an empty `catch`. Missing data or a broken scrape therefore shows up as missing results, not an error. Break inside those catches when debugging.
- **Finviz scraping** matches CSS class names line by line, and the company name is read from two lines after its match. When names or prices go missing, check `FinvizHelper` and the URL in `CompanyDataAggregator.GetGeneralInfo` against the current page first.
- **Filter order:** `PriceFilter` enum values must match the item order of `cbFilterValue` in `Form1.Designer.cs`, which is cast by index.
- **Duplicated logic:** the "average of last 3 years' FCF, else last positive" starting cash flow exists in both `Company` and `Form1.bgwCheckCompany_RunWorkerCompleted`.
- Some code comments are in Romanian.
