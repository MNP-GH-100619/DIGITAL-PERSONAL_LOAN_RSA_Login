using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class LoandataProperties1
    {
        [JsonProperty("TotalOtherCharges")]
        public decimal TOTAL_OTHER_CHARGES { get; set; }
        [JsonProperty("TotalOverDue")]
        public decimal TOTAL_OVERDUE { get; set; }
        [JsonProperty("TotalInterest")]
        public decimal TOTAL_INTEREST { get; set; }
        [JsonProperty("TotalPrinciple")]
        public decimal TOTAL_PRINCIPLE { get; set; }
        [JsonProperty("TotalPayable")]
        public decimal TOTAL_PAYABLE { get; set; }
        [JsonProperty("TotalOutstanding")]
        public decimal TOTAL_OUTSTANDING { get; set; }
        [JsonProperty("SettlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }
        [JsonProperty("waiveramt")]
        public decimal waiver_amount { get; set; }

        [JsonProperty("Forclosureamount")]
        public decimal Forclosureamount { get; set; }
        [JsonProperty("LateFee")]
        public decimal LateFee { get; set; }

        [JsonProperty("Total")]
        public decimal Total { get; set; }
        [JsonProperty("asset_sale_price")]
        public decimal asset_sale_price { get; set; }

        [JsonProperty("linkedloanid")]
        public string linkedloanid { get; set; }

    }
}
