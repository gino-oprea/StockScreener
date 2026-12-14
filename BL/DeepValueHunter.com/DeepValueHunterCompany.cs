using Newtonsoft.Json;
using System.Collections.Generic;

namespace BL.DeepValueHunter
{
    /// <summary>
    /// Raw shape of {TICKER}_financials.json.
    /// Statements are keyed by period ("2025", "TTM" or "2026Q4") and then by currency ("USD", "TWD").
    /// </summary>
    public class DeepValueHunterCompany
    {
        [JsonProperty("symbol")]
        public string Symbol { get; set; }

        [JsonProperty("beta")]
        public decimal? Beta { get; set; }

        [JsonProperty("lastDividend")]
        public decimal? LastDividend { get; set; }

        [JsonProperty("averageVolume")]
        public decimal? AverageVolume { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("quoteCurrency")]
        public string QuoteCurrency { get; set; }

        [JsonProperty("cik")]
        public string Cik { get; set; }

        [JsonProperty("isin")]
        public string Isin { get; set; }

        [JsonProperty("cusip")]
        public string Cusip { get; set; }

        [JsonProperty("exchangeFullName")]
        public string ExchangeFullName { get; set; }

        [JsonProperty("exchange")]
        public string Exchange { get; set; }

        [JsonProperty("industry")]
        public string Industry { get; set; }

        [JsonProperty("website")]
        public string Website { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("ceo")]
        public string Ceo { get; set; }

        [JsonProperty("sector")]
        public string Sector { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("fullTimeEmployees")]
        public string FullTimeEmployees { get; set; }

        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("ipoDate")]
        public string IpoDate { get; set; }

        [JsonProperty("reportedCurrency")]
        public string ReportedCurrency { get; set; }

        [JsonProperty("mostRecentQuarter")]
        public string MostRecentQuarter { get; set; }

        [JsonProperty("lastUpdated")]
        public string LastUpdated { get; set; }

        [JsonProperty("revenueGrowth")]
        public decimal? RevenueGrowth { get; set; }

        [JsonProperty("grossProfitGrowth")]
        public decimal? GrossProfitGrowth { get; set; }

        [JsonProperty("operatingIncomeGrowth")]
        public decimal? OperatingIncomeGrowth { get; set; }

        [JsonProperty("netIncomeGrowth")]
        public decimal? NetIncomeGrowth { get; set; }

        [JsonProperty("epsdilutedGrowth")]
        public decimal? EpsdilutedGrowth { get; set; }

        [JsonProperty("weightedAverageSharesDilutedGrowth")]
        public decimal? WeightedAverageSharesDilutedGrowth { get; set; }

        [JsonProperty("operatingCashFlowGrowth")]
        public decimal? OperatingCashFlowGrowth { get; set; }

        [JsonProperty("freeCashFlowGrowth")]
        public decimal? FreeCashFlowGrowth { get; set; }

        [JsonProperty("fiveYRevenueGrowthPerShare")]
        public decimal? FiveYRevenueGrowthPerShare { get; set; }

        [JsonProperty("threeYRevenueGrowthPerShare")]
        public decimal? ThreeYRevenueGrowthPerShare { get; set; }

        [JsonProperty("fiveYNetIncomeGrowthPerShare")]
        public decimal? FiveYNetIncomeGrowthPerShare { get; set; }

        [JsonProperty("threeYNetIncomeGrowthPerShare")]
        public decimal? ThreeYNetIncomeGrowthPerShare { get; set; }

        [JsonProperty("fiveYShareholdersEquityGrowthPerShare")]
        public decimal? FiveYShareholdersEquityGrowthPerShare { get; set; }

        [JsonProperty("threeYShareholdersEquityGrowthPerShare")]
        public decimal? ThreeYShareholdersEquityGrowthPerShare { get; set; }

        [JsonProperty("income")]
        public PeriodData<Dictionary<string, IncomeStatement>> Income { get; set; }

        [JsonProperty("balance")]
        public PeriodData<Dictionary<string, BalanceSheet>> Balance { get; set; }

        [JsonProperty("cashflow")]
        public PeriodData<Dictionary<string, CashFlowStatement>> CashFlow { get; set; }

        /// <summary>Ratios and per share values, in the reported currency.</summary>
        [JsonProperty("keydata")]
        public PeriodData<KeyData> KeyData { get; set; }

        [JsonProperty("segments")]
        public Segments Segments { get; set; }
    }

    /// <summary>Values by period. Annual also contains the "TTM" period.</summary>
    public class PeriodData<T>
    {
        [JsonProperty("annual")]
        public Dictionary<string, T> Annual { get; set; }

        [JsonProperty("quarterly")]
        public Dictionary<string, T> Quarterly { get; set; }
    }

    /// <summary>Income statement of one period, in one currency.</summary>
    public class IncomeStatement
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("revenue")]
        public decimal? Revenue { get; set; }

        [JsonProperty("costOfRevenue")]
        public decimal? CostOfRevenue { get; set; }

        [JsonProperty("grossProfit")]
        public decimal? GrossProfit { get; set; }

        [JsonProperty("researchAndDevelopmentExpenses")]
        public decimal? ResearchAndDevelopmentExpenses { get; set; }

        [JsonProperty("generalAndAdministrativeExpenses")]
        public decimal? GeneralAndAdministrativeExpenses { get; set; }

        [JsonProperty("sellingAndMarketingExpenses")]
        public decimal? SellingAndMarketingExpenses { get; set; }

        [JsonProperty("sellingGeneralAndAdministrativeExpenses")]
        public decimal? SellingGeneralAndAdministrativeExpenses { get; set; }

        [JsonProperty("otherExpenses")]
        public decimal? OtherExpenses { get; set; }

        [JsonProperty("operatingExpenses")]
        public decimal? OperatingExpenses { get; set; }

        [JsonProperty("costAndExpenses")]
        public decimal? CostAndExpenses { get; set; }

        [JsonProperty("netInterestIncome")]
        public decimal? NetInterestIncome { get; set; }

        [JsonProperty("interestIncome")]
        public decimal? InterestIncome { get; set; }

        [JsonProperty("interestExpense")]
        public decimal? InterestExpense { get; set; }

        [JsonProperty("depreciationAndAmortization")]
        public decimal? DepreciationAndAmortization { get; set; }

        [JsonProperty("ebitda")]
        public decimal? Ebitda { get; set; }

        [JsonProperty("ebit")]
        public decimal? Ebit { get; set; }

        [JsonProperty("nonOperatingIncomeExcludingInterest")]
        public decimal? NonOperatingIncomeExcludingInterest { get; set; }

        [JsonProperty("operatingIncome")]
        public decimal? OperatingIncome { get; set; }

        [JsonProperty("totalOtherIncomeExpensesNet")]
        public decimal? TotalOtherIncomeExpensesNet { get; set; }

        [JsonProperty("incomeBeforeTax")]
        public decimal? IncomeBeforeTax { get; set; }

        [JsonProperty("incomeTaxExpense")]
        public decimal? IncomeTaxExpense { get; set; }

        [JsonProperty("netIncomeFromContinuingOperations")]
        public decimal? NetIncomeFromContinuingOperations { get; set; }

        [JsonProperty("netIncomeFromDiscontinuedOperations")]
        public decimal? NetIncomeFromDiscontinuedOperations { get; set; }

        [JsonProperty("otherAdjustmentsToNetIncome")]
        public decimal? OtherAdjustmentsToNetIncome { get; set; }

        [JsonProperty("netIncome")]
        public decimal? NetIncome { get; set; }

        [JsonProperty("netIncomeDeductions")]
        public decimal? NetIncomeDeductions { get; set; }

        [JsonProperty("bottomLineNetIncome")]
        public decimal? BottomLineNetIncome { get; set; }

        [JsonProperty("eps")]
        public decimal? Eps { get; set; }

        [JsonProperty("epsDiluted")]
        public decimal? EpsDiluted { get; set; }

        [JsonProperty("weightedAverageShsOut")]
        public decimal? WeightedAverageShsOut { get; set; }

        [JsonProperty("weightedAverageShsOutDil")]
        public decimal? WeightedAverageShsOutDil { get; set; }

        [JsonProperty("revenueFmp")]
        public decimal? RevenueFmp { get; set; }

        [JsonProperty("operatingIncomeFmp")]
        public decimal? OperatingIncomeFmp { get; set; }

        [JsonProperty("netIncomeFmp")]
        public decimal? NetIncomeFmp { get; set; }

        [JsonProperty("epsDilutedFmp")]
        public decimal? EpsDilutedFmp { get; set; }

        [JsonProperty("ebitdaFmp")]
        public decimal? EbitdaFmp { get; set; }

        [JsonProperty("depreciationAndAmortizationExpense")]
        public decimal? DepreciationAndAmortizationExpense { get; set; }

        [JsonProperty("unusualItems")]
        public decimal? UnusualItems { get; set; }

        [JsonProperty("incomeSource")]
        public string IncomeSource { get; set; }

        [JsonProperty("incomeFiling")]
        public string IncomeFiling { get; set; }

        [JsonProperty("marketCap")]
        public decimal? MarketCap { get; set; }

        [JsonProperty("enterpriseValue")]
        public decimal? EnterpriseValue { get; set; }
    }

    /// <summary>Balance sheet of one period, in one currency.</summary>
    public class BalanceSheet
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("cashAndCashEquivalents")]
        public decimal? CashAndCashEquivalents { get; set; }

        [JsonProperty("shortTermInvestments")]
        public decimal? ShortTermInvestments { get; set; }

        [JsonProperty("cashAndShortTermInvestments")]
        public decimal? CashAndShortTermInvestments { get; set; }

        [JsonProperty("netReceivables")]
        public decimal? NetReceivables { get; set; }

        [JsonProperty("accountsReceivables")]
        public decimal? AccountsReceivables { get; set; }

        [JsonProperty("otherReceivables")]
        public decimal? OtherReceivables { get; set; }

        [JsonProperty("inventory")]
        public decimal? Inventory { get; set; }

        [JsonProperty("prepaids")]
        public decimal? Prepaids { get; set; }

        [JsonProperty("otherCurrentAssets")]
        public decimal? OtherCurrentAssets { get; set; }

        [JsonProperty("totalCurrentAssets")]
        public decimal? TotalCurrentAssets { get; set; }

        [JsonProperty("propertyPlantEquipmentNet")]
        public decimal? PropertyPlantEquipmentNet { get; set; }

        [JsonProperty("goodwill")]
        public decimal? Goodwill { get; set; }

        [JsonProperty("intangibleAssets")]
        public decimal? IntangibleAssets { get; set; }

        [JsonProperty("goodwillAndIntangibleAssets")]
        public decimal? GoodwillAndIntangibleAssets { get; set; }

        [JsonProperty("longTermInvestments")]
        public decimal? LongTermInvestments { get; set; }

        [JsonProperty("taxAssets")]
        public decimal? TaxAssets { get; set; }

        [JsonProperty("otherNonCurrentAssets")]
        public decimal? OtherNonCurrentAssets { get; set; }

        [JsonProperty("totalNonCurrentAssets")]
        public decimal? TotalNonCurrentAssets { get; set; }

        [JsonProperty("otherAssets")]
        public decimal? OtherAssets { get; set; }

        [JsonProperty("totalAssets")]
        public decimal? TotalAssets { get; set; }

        [JsonProperty("totalPayables")]
        public decimal? TotalPayables { get; set; }

        [JsonProperty("accountPayables")]
        public decimal? AccountPayables { get; set; }

        [JsonProperty("otherPayables")]
        public decimal? OtherPayables { get; set; }

        [JsonProperty("accruedExpenses")]
        public decimal? AccruedExpenses { get; set; }

        [JsonProperty("shortTermDebt")]
        public decimal? ShortTermDebt { get; set; }

        [JsonProperty("capitalLeaseObligationsCurrent")]
        public decimal? CapitalLeaseObligationsCurrent { get; set; }

        [JsonProperty("taxPayables")]
        public decimal? TaxPayables { get; set; }

        [JsonProperty("deferredRevenue")]
        public decimal? DeferredRevenue { get; set; }

        [JsonProperty("otherCurrentLiabilities")]
        public decimal? OtherCurrentLiabilities { get; set; }

        [JsonProperty("totalCurrentLiabilities")]
        public decimal? TotalCurrentLiabilities { get; set; }

        [JsonProperty("longTermDebt")]
        public decimal? LongTermDebt { get; set; }

        [JsonProperty("capitalLeaseObligationsNonCurrent")]
        public decimal? CapitalLeaseObligationsNonCurrent { get; set; }

        [JsonProperty("deferredRevenueNonCurrent")]
        public decimal? DeferredRevenueNonCurrent { get; set; }

        [JsonProperty("deferredTaxLiabilitiesNonCurrent")]
        public decimal? DeferredTaxLiabilitiesNonCurrent { get; set; }

        [JsonProperty("otherNonCurrentLiabilities")]
        public decimal? OtherNonCurrentLiabilities { get; set; }

        [JsonProperty("totalNonCurrentLiabilities")]
        public decimal? TotalNonCurrentLiabilities { get; set; }

        [JsonProperty("otherLiabilities")]
        public decimal? OtherLiabilities { get; set; }

        [JsonProperty("capitalLeaseObligations")]
        public decimal? CapitalLeaseObligations { get; set; }

        [JsonProperty("totalLiabilities")]
        public decimal? TotalLiabilities { get; set; }

        [JsonProperty("treasuryStock")]
        public decimal? TreasuryStock { get; set; }

        [JsonProperty("preferredStock")]
        public decimal? PreferredStock { get; set; }

        [JsonProperty("commonStock")]
        public decimal? CommonStock { get; set; }

        [JsonProperty("retainedEarnings")]
        public decimal? RetainedEarnings { get; set; }

        [JsonProperty("additionalPaidInCapital")]
        public decimal? AdditionalPaidInCapital { get; set; }

        [JsonProperty("accumulatedOtherComprehensiveIncomeLoss")]
        public decimal? AccumulatedOtherComprehensiveIncomeLoss { get; set; }

        [JsonProperty("otherTotalStockholdersEquity")]
        public decimal? OtherTotalStockholdersEquity { get; set; }

        [JsonProperty("totalStockholdersEquity")]
        public decimal? TotalStockholdersEquity { get; set; }

        [JsonProperty("totalEquity")]
        public decimal? TotalEquity { get; set; }

        [JsonProperty("minorityInterest")]
        public decimal? MinorityInterest { get; set; }

        [JsonProperty("totalLiabilitiesAndTotalEquity")]
        public decimal? TotalLiabilitiesAndTotalEquity { get; set; }

        [JsonProperty("totalInvestments")]
        public decimal? TotalInvestments { get; set; }

        [JsonProperty("totalDebt")]
        public decimal? TotalDebt { get; set; }

        [JsonProperty("netDebt")]
        public decimal? NetDebt { get; set; }

        [JsonProperty("tangibleBookValue")]
        public decimal? TangibleBookValue { get; set; }
    }

    /// <summary>Cash flow statement of one period, in one currency.</summary>
    public class CashFlowStatement
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("netIncome")]
        public decimal? NetIncome { get; set; }

        [JsonProperty("depreciationAndAmortization")]
        public decimal? DepreciationAndAmortization { get; set; }

        [JsonProperty("deferredIncomeTax")]
        public decimal? DeferredIncomeTax { get; set; }

        [JsonProperty("stockBasedCompensation")]
        public decimal? StockBasedCompensation { get; set; }

        [JsonProperty("changeInWorkingCapital")]
        public decimal? ChangeInWorkingCapital { get; set; }

        [JsonProperty("accountsReceivables")]
        public decimal? AccountsReceivables { get; set; }

        [JsonProperty("inventory")]
        public decimal? Inventory { get; set; }

        [JsonProperty("accountsPayables")]
        public decimal? AccountsPayables { get; set; }

        [JsonProperty("otherWorkingCapital")]
        public decimal? OtherWorkingCapital { get; set; }

        [JsonProperty("otherNonCashItems")]
        public decimal? OtherNonCashItems { get; set; }

        [JsonProperty("netCashProvidedByOperatingActivities")]
        public decimal? NetCashProvidedByOperatingActivities { get; set; }

        [JsonProperty("investmentsInPropertyPlantAndEquipment")]
        public decimal? InvestmentsInPropertyPlantAndEquipment { get; set; }

        [JsonProperty("acquisitionsNet")]
        public decimal? AcquisitionsNet { get; set; }

        [JsonProperty("purchasesOfInvestments")]
        public decimal? PurchasesOfInvestments { get; set; }

        [JsonProperty("salesMaturitiesOfInvestments")]
        public decimal? SalesMaturitiesOfInvestments { get; set; }

        [JsonProperty("otherInvestingActivities")]
        public decimal? OtherInvestingActivities { get; set; }

        [JsonProperty("netCashProvidedByInvestingActivities")]
        public decimal? NetCashProvidedByInvestingActivities { get; set; }

        [JsonProperty("netDebtIssuance")]
        public decimal? NetDebtIssuance { get; set; }

        [JsonProperty("longTermNetDebtIssuance")]
        public decimal? LongTermNetDebtIssuance { get; set; }

        [JsonProperty("shortTermNetDebtIssuance")]
        public decimal? ShortTermNetDebtIssuance { get; set; }

        [JsonProperty("netStockIssuance")]
        public decimal? NetStockIssuance { get; set; }

        [JsonProperty("netCommonStockIssuance")]
        public decimal? NetCommonStockIssuance { get; set; }

        [JsonProperty("commonStockIssuance")]
        public decimal? CommonStockIssuance { get; set; }

        [JsonProperty("commonStockRepurchased")]
        public decimal? CommonStockRepurchased { get; set; }

        [JsonProperty("netPreferredStockIssuance")]
        public decimal? NetPreferredStockIssuance { get; set; }

        [JsonProperty("netDividendsPaid")]
        public decimal? NetDividendsPaid { get; set; }

        [JsonProperty("commonDividendsPaid")]
        public decimal? CommonDividendsPaid { get; set; }

        [JsonProperty("preferredDividendsPaid")]
        public decimal? PreferredDividendsPaid { get; set; }

        [JsonProperty("otherFinancingActivities")]
        public decimal? OtherFinancingActivities { get; set; }

        [JsonProperty("netCashProvidedByFinancingActivities")]
        public decimal? NetCashProvidedByFinancingActivities { get; set; }

        [JsonProperty("effectOfForexChangesOnCash")]
        public decimal? EffectOfForexChangesOnCash { get; set; }

        [JsonProperty("netChangeInCash")]
        public decimal? NetChangeInCash { get; set; }

        [JsonProperty("cashAtEndOfPeriod")]
        public decimal? CashAtEndOfPeriod { get; set; }

        [JsonProperty("cashAtBeginningOfPeriod")]
        public decimal? CashAtBeginningOfPeriod { get; set; }

        [JsonProperty("operatingCashFlow")]
        public decimal? OperatingCashFlow { get; set; }

        [JsonProperty("capitalExpenditure")]
        public decimal? CapitalExpenditure { get; set; }

        [JsonProperty("freeCashFlow")]
        public decimal? FreeCashFlow { get; set; }

        [JsonProperty("incomeTaxesPaid")]
        public decimal? IncomeTaxesPaid { get; set; }

        [JsonProperty("interestPaid")]
        public decimal? InterestPaid { get; set; }

        [JsonProperty("operatingCashFlowFmp")]
        public decimal? OperatingCashFlowFmp { get; set; }

        [JsonProperty("capitalExpenditureFmp")]
        public decimal? CapitalExpenditureFmp { get; set; }

        [JsonProperty("stockBasedCompensationFmp")]
        public decimal? StockBasedCompensationFmp { get; set; }

        [JsonProperty("commonDividendsPaidFmp")]
        public decimal? CommonDividendsPaidFmp { get; set; }

        [JsonProperty("commonStockRepurchasedFmp")]
        public decimal? CommonStockRepurchasedFmp { get; set; }

        [JsonProperty("netCashProvidedByInvestingActivitiesFmp")]
        public decimal? NetCashProvidedByInvestingActivitiesFmp { get; set; }

        [JsonProperty("netCashProvidedByFinancingActivitiesFmp")]
        public decimal? NetCashProvidedByFinancingActivitiesFmp { get; set; }

        [JsonProperty("effectOfForexChangesOnCashFmp")]
        public decimal? EffectOfForexChangesOnCashFmp { get; set; }

        [JsonProperty("netChangeInCashFmp")]
        public decimal? NetChangeInCashFmp { get; set; }

        [JsonProperty("cashAtBeginningOfPeriodFmp")]
        public decimal? CashAtBeginningOfPeriodFmp { get; set; }

        [JsonProperty("cashAtEndOfPeriodFmp")]
        public decimal? CashAtEndOfPeriodFmp { get; set; }

        [JsonProperty("cashFlowSource")]
        public string CashFlowSource { get; set; }

        [JsonProperty("cashFlowFiling")]
        public string CashFlowFiling { get; set; }

        [JsonProperty("adjustedFCF")]
        public decimal? AdjustedFCF { get; set; }

        [JsonProperty("ownersEarnings")]
        public decimal? OwnersEarnings { get; set; }
    }

    /// <summary>Ratios of one period, as fractions (0.25 is 25%).</summary>
    public class KeyData
    {
        [JsonProperty("evToSales")]
        public decimal? EvToSales { get; set; }

        [JsonProperty("evToEBITDA")]
        public decimal? EvToEBITDA { get; set; }

        [JsonProperty("netDebtToEBITDA")]
        public decimal? NetDebtToEBITDA { get; set; }

        [JsonProperty("currentRatio")]
        public decimal? CurrentRatio { get; set; }

        [JsonProperty("returnOnAssets")]
        public decimal? ReturnOnAssets { get; set; }

        [JsonProperty("returnOnTangibleAssets")]
        public decimal? ReturnOnTangibleAssets { get; set; }

        [JsonProperty("returnOnEquity")]
        public decimal? ReturnOnEquity { get; set; }

        [JsonProperty("returnOnInvestedCapital")]
        public decimal? ReturnOnInvestedCapital { get; set; }

        [JsonProperty("returnOnCapitalEmployed")]
        public decimal? ReturnOnCapitalEmployed { get; set; }

        [JsonProperty("salesGeneralAndAdministrativeToRevenue")]
        public decimal? SalesGeneralAndAdministrativeToRevenue { get; set; }

        [JsonProperty("researchAndDevelopementToRevenue")]
        public decimal? ResearchAndDevelopementToRevenue { get; set; }

        [JsonProperty("stockBasedCompensationToRevenue")]
        public decimal? StockBasedCompensationToRevenue { get; set; }

        [JsonProperty("intangiblesToTotalAssets")]
        public decimal? IntangiblesToTotalAssets { get; set; }

        [JsonProperty("cashConversionCycle")]
        public decimal? CashConversionCycle { get; set; }

        [JsonProperty("freeCashFlowToEquity")]
        public decimal? FreeCashFlowToEquity { get; set; }

        [JsonProperty("freeCashFlowToFirm")]
        public decimal? FreeCashFlowToFirm { get; set; }

        [JsonProperty("tangibleAssetValue")]
        public decimal? TangibleAssetValue { get; set; }

        [JsonProperty("grossProfitMargin")]
        public decimal? GrossProfitMargin { get; set; }

        [JsonProperty("ebitMargin")]
        public decimal? EbitMargin { get; set; }

        [JsonProperty("ebitdaMargin")]
        public decimal? EbitdaMargin { get; set; }

        [JsonProperty("operatingProfitMargin")]
        public decimal? OperatingProfitMargin { get; set; }

        [JsonProperty("pretaxProfitMargin")]
        public decimal? PretaxProfitMargin { get; set; }

        [JsonProperty("netProfitMargin")]
        public decimal? NetProfitMargin { get; set; }

        [JsonProperty("receivablesTurnover")]
        public decimal? ReceivablesTurnover { get; set; }

        [JsonProperty("payablesTurnover")]
        public decimal? PayablesTurnover { get; set; }

        [JsonProperty("inventoryTurnover")]
        public decimal? InventoryTurnover { get; set; }

        [JsonProperty("quickRatio")]
        public decimal? QuickRatio { get; set; }

        [JsonProperty("cashRatio")]
        public decimal? CashRatio { get; set; }

        [JsonProperty("debtToAssetsRatio")]
        public decimal? DebtToAssetsRatio { get; set; }

        [JsonProperty("debtToEquityRatio")]
        public decimal? DebtToEquityRatio { get; set; }

        [JsonProperty("debtToCapitalRatio")]
        public decimal? DebtToCapitalRatio { get; set; }

        [JsonProperty("freeCashFlowOperatingCashFlowRatio")]
        public decimal? FreeCashFlowOperatingCashFlowRatio { get; set; }

        [JsonProperty("debtServiceCoverageRatio")]
        public decimal? DebtServiceCoverageRatio { get; set; }

        [JsonProperty("interestCoverageRatio")]
        public decimal? InterestCoverageRatio { get; set; }

        [JsonProperty("shortTermOperatingCashFlowCoverageRatio")]
        public decimal? ShortTermOperatingCashFlowCoverageRatio { get; set; }

        [JsonProperty("operatingCashFlowCoverageRatio")]
        public decimal? OperatingCashFlowCoverageRatio { get; set; }

        [JsonProperty("capitalExpenditureCoverageRatio")]
        public decimal? CapitalExpenditureCoverageRatio { get; set; }

        [JsonProperty("dividendPaidAndCapexCoverageRatio")]
        public decimal? DividendPaidAndCapexCoverageRatio { get; set; }

        [JsonProperty("dividendPayoutRatio")]
        public decimal? DividendPayoutRatio { get; set; }

        [JsonProperty("dividendYield")]
        public decimal? DividendYield { get; set; }

        [JsonProperty("bookValuePerShare")]
        public decimal? BookValuePerShare { get; set; }

        [JsonProperty("tangibleBookValuePerShare")]
        public decimal? TangibleBookValuePerShare { get; set; }

        [JsonProperty("shareholdersEquityPerShare")]
        public decimal? ShareholdersEquityPerShare { get; set; }

        [JsonProperty("freeCashFlowPerShare")]
        public decimal? FreeCashFlowPerShare { get; set; }

        [JsonProperty("dividendPerShare")]
        public decimal? DividendPerShare { get; set; }

        [JsonProperty("adjustedFCFMargin")]
        public decimal? AdjustedFCFMargin { get; set; }

        [JsonProperty("adjustedFCFYield")]
        public decimal? AdjustedFCFYield { get; set; }

        [JsonProperty("ownersMargin")]
        public decimal? OwnersMargin { get; set; }

        [JsonProperty("ownersYield")]
        public decimal? OwnersYield { get; set; }
    }

    public class Segments
    {
        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("product")]
        public PeriodData<SegmentRevenue> Product { get; set; }

        [JsonProperty("geographic")]
        public PeriodData<SegmentRevenue> Geographic { get; set; }
    }

    /// <summary>Revenue by segment name.</summary>
    public class SegmentRevenue
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("data")]
        public Dictionary<string, decimal?> Data { get; set; }
    }
}
