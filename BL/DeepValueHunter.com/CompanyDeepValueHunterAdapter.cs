using BL.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BL.DeepValueHunter
{
    public class CompanyDeepValueHunterAdapter
    {
        private const int lastNoOfYears = 10;
        private const decimal finDataDivider = 1000000000;//billions
        private const string ttmKey = "TTM";
        private const int maxTerminalMultiple = 15;

        //fiscal years can end a few days apart from one statement to another (52/53 week years)
        private const int yearEndToleranceDays = 15;

        public static void MergeCompanyFromDeepValueHunter(DeepValueHunterCompany comp, Company company)
        {
            //the prices are in the quote currency, so prefer the statements in the same currency
            string currency = GetCurrency(comp);

            var income = GetStatements(comp.Income, currency);
            var balance = GetStatements(comp.Balance, currency);
            var cashFlow = GetStatements(comp.CashFlow, currency);
            var keyData = comp.KeyData?.Annual ?? new Dictionary<string, KeyData>();

            //oldest first, TTM last
            List<string> periods = income.Keys
                .Where(k => k != ttmKey)
                .OrderBy(k => int.Parse(k, CultureInfo.InvariantCulture))
                .TakeLast(lastNoOfYears)
                .ToList();
            List<string> fiscalYears = periods.ToList();
            if (income.ContainsKey(ttmKey))
                periods.Add(ttmKey);

            string lastYear = fiscalYears.LastOrDefault() ?? "";
            TtmStatus incomeTtm = GetTtmStatus(income.GetValueOrDefault(ttmKey)?.Date, income.GetValueOrDefault(lastYear)?.Date);
            TtmStatus balanceTtm = GetTtmStatus(balance.GetValueOrDefault(ttmKey)?.Date, balance.GetValueOrDefault(lastYear)?.Date);
            TtmStatus cashFlowTtm = GetTtmStatus(cashFlow.GetValueOrDefault(ttmKey)?.Date, cashFlow.GetValueOrDefault(lastYear)?.Date);

            bool isTtmEpsComplete = IsTtmEpsComplete(comp, currency);

            List<YearVal> FromIncome(Func<IncomeStatement, decimal?> value) =>
                GetFinancialData(periods, p => Get(income, p, value), incomeTtm);
            List<YearVal> FromBalance(Func<BalanceSheet, decimal?> value) =>
                GetFinancialData(periods, p => Get(balance, p, value) / finDataDivider, balanceTtm);
            List<YearVal> FromCashFlow(Func<CashFlowStatement, decimal?> value) =>
                GetFinancialData(periods, p => Get(cashFlow, p, value) / finDataDivider, cashFlowTtm);
            List<YearVal> FromKeyData(Func<KeyData, decimal?> value) =>
                GetFinancialData(periods, p => Get(keyData, p, value) * 100, incomeTtm);

            company.Financials = new Financials
            {
                Revenue = FromIncome(i => i.Revenue / finDataDivider),
                NetIncome = FromIncome(i => i.NetIncome / finDataDivider),
                EPS = GetFinancialData(periods,
                    p => Get(income, p, i => GetEps(i, p == ttmKey && !isTtmEpsComplete)), incomeTtm),
                Shares = FromIncome(i => GetDilutedShares(i) / finDataDivider),

                Cash = FromBalance(b => b.CashAndShortTermInvestments),
                ShortTermDebt = FromBalance(b => b.ShortTermDebt),
                LongTermDebt = FromBalance(b => b.LongTermDebt),
                Equity = FromBalance(b => b.TotalEquity),
                RetainedEarnings = FromBalance(b => b.RetainedEarnings),

                FreeCashFlow = FromCashFlow(c => c.FreeCashFlow),
                CapitalExpenditures = FromCashFlow(c => c.CapitalExpenditure),

                //not taken from key data because there it is in the reported currency
                FCFperShare = GetFinancialData(periods,
                    p => Divide(Get(cashFlow, p, c => c.FreeCashFlow), Get(income, p, GetDilutedShares)), cashFlowTtm),

                OperatingMargin = FromKeyData(k => k.OperatingProfitMargin),
                ROIC = FromKeyData(k => k.ReturnOnInvestedCapital)
            };

            decimal? medianMultiple = GetMedian(fiscalYears
                .Select(y => Divide(Get(income, y, i => i.MarketCap), Get(cashFlow, y, c => c.FreeCashFlow))));
            if (medianMultiple != null)
                company.Average_P_FCF_Multiple = (int)Math.Clamp(medianMultiple.Value, int.MinValue, maxTerminalMultiple);

            company.SharesOutstanding = company.Financials.Shares.LastOrDefault(s => s.Value != null)?.Value;
            company.FinancialDataCurrency = currency;
        }

        private static string GetCurrency(DeepValueHunterCompany comp)
        {
            bool hasQuoteCurrency = comp.QuoteCurrency != null
                && comp.Income?.Annual?.Values.Any(v => v.ContainsKey(comp.QuoteCurrency)) == true;

            return hasQuoteCurrency ? comp.QuoteCurrency : comp.ReportedCurrency;
        }

        private static Dictionary<string, T> GetStatements<T>(PeriodData<Dictionary<string, T>> data, string currency)
        {
            var statements = new Dictionary<string, T>();

            foreach (var period in data?.Annual ?? new Dictionary<string, Dictionary<string, T>>())
            {
                if (period.Value != null && period.Value.TryGetValue(currency, out T statement))
                    statements[period.Key] = statement;
            }

            return statements;
        }

        private static decimal? Get<T>(Dictionary<string, T> data, string period, Func<T, decimal?> value) where T : class
        {
            return data.TryGetValue(period, out T item) && item != null ? value(item) : null;
        }

        private static decimal? Divide(decimal? value, decimal? divisor)
        {
            return divisor == null || divisor == 0 ? null : value / divisor;
        }

        //the source uses 0 for missing share counts
        private static decimal? GetDilutedShares(IncomeStatement income)
        {
            return income.WeightedAverageShsOutDil > 0 ? income.WeightedAverageShsOutDil
                : income.WeightedAverageShsOut > 0 ? income.WeightedAverageShsOut : null;
        }

        private static decimal? GetEps(IncomeStatement income, bool ignoreEpsDiluted)
        {
            return (ignoreEpsDiluted ? null : income.EpsDiluted)
                ?? income.EpsDilutedFmp
                ?? Divide(income.NetIncome, GetDilutedShares(income));
        }

        //the source sums only the quarters that have an EPS, so with a missing quarter the TTM EPS is far too small
        private static bool IsTtmEpsComplete(DeepValueHunterCompany comp, string currency)
        {
            return comp.Income?.Quarterly == null || comp.Income.Quarterly
                .OrderByDescending(q => q.Key, StringComparer.Ordinal)
                .Take(4)
                .All(q => q.Value != null && q.Value.TryGetValue(currency, out IncomeStatement i) && i?.EpsDiluted != null);
        }

        private enum TtmStatus
        {
            NewerThanLastYear,
            SameAsLastYear,
            OlderThanLastYear
        }

        //checked for each statement, because their TTM can end on different dates
        private static TtmStatus GetTtmStatus(string ttmDate, string lastYearDate)
        {
            if (!DateTime.TryParse(ttmDate, CultureInfo.InvariantCulture, out DateTime ttmEnd)
                || !DateTime.TryParse(lastYearDate, CultureInfo.InvariantCulture, out DateTime yearEnd))
                return TtmStatus.NewerThanLastYear;

            double days = (ttmEnd - yearEnd).TotalDays;
            if (days > yearEndToleranceDays)
                return TtmStatus.NewerThanLastYear;

            return days < -yearEndToleranceDays ? TtmStatus.OlderThanLastYear : TtmStatus.SameAsLastYear;
        }

        private static List<YearVal> GetFinancialData(List<string> periods, Func<string, decimal?> getValue, TtmStatus ttmStatus)
        {
            List<YearVal> financialData = new List<YearVal>();

            foreach (string period in periods)
            {
                YearVal previous = financialData.LastOrDefault();
                YearVal yearVal = new YearVal();

                if (period == ttmKey)
                {
                    yearVal.IsTTM = true;
                    yearVal.Year = previous != null ? previous.Year + 1 : 0;
                    yearVal.ExcludedFromAverages = ttmStatus != TtmStatus.NewerThanLastYear;
                    //an outdated TTM must not be taken as the latest value
                    yearVal.Value = ttmStatus == TtmStatus.OlderThanLastYear ? null : getValue(period);
                }
                else
                {
                    yearVal.Year = int.Parse(period, CultureInfo.InvariantCulture);
                    yearVal.Value = getValue(period);
                }

                if (!yearVal.ExcludedFromAverages && yearVal.Value != null && previous?.Value != null && previous.Value != 0)
                    yearVal.Growth = (yearVal.Value - previous.Value) / Math.Abs(previous.Value.Value) * 100;

                financialData.Add(yearVal);
            }

            return financialData;
        }

        private static decimal? GetMedian(IEnumerable<decimal?> values)
        {
            List<decimal> sorted = values.Where(v => v != null).Select(v => v.Value).Order().ToList();

            if (sorted.Count == 0) return null;

            int mid = sorted.Count / 2;
            return sorted.Count % 2 != 0 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2m;
        }
    }
}
