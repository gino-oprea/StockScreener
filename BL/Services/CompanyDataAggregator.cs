using BL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using BL.Utils;
using BL.OnlineDataHelpers;
using BL.RoicAI;
using BL.DeepValueHunter;


namespace BL.Services
{
    public class CompanyDataAggregator
    {
        private string workingFolder = AppSettings.Current.WorkingDirectory;

        private Company company;
        public CompanyDataAggregator() 
        {
            company = new Company();
        }
        public Company GetCompany(string tickerSymbol, int discountedInterestRate = 13)
        {
            try
            {
                company = new Company();                

                GetFinancialData(tickerSymbol);

                GetGeneralInfo(tickerSymbol);
                if (company.CurrentPrice == null && tickerSymbol.Contains("-"))
                    GetGeneralInfo(tickerSymbol.Replace("-", "."));//retry with different ticker               

                company.Ticker = tickerSymbol;

                company.CalculateValues(discountedInterestRate);

                if (company.MarketCap == null && company.SharesOutstanding != null && company.CurrentPrice != null)
                    company.MarketCap = company.SharesOutstanding * company.CurrentPrice;

                return company;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private void GetGeneralInfo(string tickerSymbol)
        {
            var httpRes = HttpReq.GetUrlHttpClientAsync($"https://finviz.com/stock?t={tickerSymbol}&p=d", null, "GET", null, null, false).Result;
            string generalDetails = httpRes.Result;
            if (!string.IsNullOrEmpty(generalDetails))
                FinvizHelper.GetCompanyGeneralInfo(generalDetails, company);
        }
        private void GetFinancialData(string tickerSymbol)
        {
            var ticker = tickerSymbol.ToUpper();
            List<string> existingTickers = new List<string>();
            if (Directory.Exists(workingFolder))
            {
                // Get all first-level child folders
                var childFolders = Directory.GetDirectories(workingFolder).ToList();

                var companyFolder = childFolders.FirstOrDefault(f => Path.GetFileName(f) == ticker);
                if (companyFolder != null)
                {                    
                    //each data source has its own raw model and an adapter that converts it to Company
                    switch (AppSettings.Current.DataSource)
                    {
                        case DataSource.DeepValueHunter:
                            DeepValueHunterCompany deepValueHunterCompany = MapJsonToDeepValueHunterCompany(companyFolder, ticker);
                            CompanyDeepValueHunterAdapter.MergeCompanyFromDeepValueHunter(deepValueHunterCompany, company);
                            break;
                        case DataSource.RoicAI:
                            RoicAiCompany roicAiCompany = MapJsonToRoicAiCompany(companyFolder, ticker);
                            CompanyRoicAiAdapter.MergeCompanyFromRoicAi(roicAiCompany, company);
                            break;
                    }
                }
            }            
        }                    

        private DeepValueHunterCompany MapJsonToDeepValueHunterCompany(string companyFolder, string ticker)
        {
            return GetJsonToModel<DeepValueHunterCompany>(Path.Combine(companyFolder, $"{ticker}_financials.json"));
        }

        private RoicAiCompany MapJsonToRoicAiCompany(string companyFolder, string ticker)
         {
            RoicAiCompany roicAiCompany = new RoicAiCompany();


            roicAiCompany.Profile = GetJsonToModel<List<CompanyProfile>>(Path.Combine(companyFolder, $"{ticker}_profile.json")).FirstOrDefault();
            roicAiCompany.IncomeStatements = GetJsonToModel<List<IncomeStatement_Periodical>>(Path.Combine(companyFolder, $"{ticker}_income_statement.json"));
            roicAiCompany.BalanceSheets = GetJsonToModel<List<BalanceSheet_Periodical>>(Path.Combine(companyFolder, $"{ticker}_balance_sheet.json"));
            roicAiCompany.CashFlowStatements = GetJsonToModel<List<CashFlowStatement_Periodical>>(Path.Combine(companyFolder, $"{ticker}_cash_flow_statement.json"));
            roicAiCompany.PerShareData = GetJsonToModel<List<PerShareData_Periodical>>(Path.Combine(companyFolder, $"{ticker}_per_share_data.json"));
            roicAiCompany.ProfitabilityRatios = GetJsonToModel<List<ProfitabilityRatios_Periodical>>(Path.Combine(companyFolder, $"{ticker}_profitability_ratios.json"));
            roicAiCompany.ValuationMultiples = GetJsonToModel<List<ValuationMultiples_Periodical>>(Path.Combine(companyFolder, $"{ticker}_valuation_multiples.json"));           

            return roicAiCompany;
        }        
       
        private T GetJsonToModel<T>(string jsonFile)
        {
            if (!File.Exists(jsonFile))
                return default;

            
            using (StreamReader r = new StreamReader(jsonFile))
            {
                string json = r.ReadToEnd();
                T model = JsonConvert.DeserializeObject<T>(json);
                return model;
            }
        }
    }
}
