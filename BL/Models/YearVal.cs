using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Models
{
    [Serializable]
    public class YearVal
    {
        public int Year { get; set; }
        public decimal? Value { get; set; }
        public decimal? Growth { get; set; }

        /// <summary>Trailing twelve months, always the last value of a list.</summary>
        public bool IsTTM { get; set; }

        /// <summary>A TTM that is not newer than the last fiscal year, so averaging it would count that year twice.</summary>
        public bool ExcludedFromAverages { get; set; }

        public string Label => IsTTM ? "TTM" : Year.ToString();
    }
}
