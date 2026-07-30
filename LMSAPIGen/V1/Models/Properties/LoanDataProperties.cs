using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanDataProperties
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
    }

}
