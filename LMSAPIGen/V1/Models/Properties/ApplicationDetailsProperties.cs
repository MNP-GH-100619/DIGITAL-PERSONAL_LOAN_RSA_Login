using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ApplicationDetailsProperties
    {
        [JsonProperty("ProcessingFee")]
        public decimal PROCESSING_FEE_AMOUNT { get; set; }
        [JsonProperty("GSTAmt")]
        public decimal GST_AMT { get; set; }
        [JsonProperty("NetAmount")]
        public decimal NET_AMOUNT { get; set; }
        [JsonProperty("EMIAmt")]
        public decimal EMI_AMT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("TotalPayable")]
        public decimal TOTAL_PAYABLE { get; set; }
    }

}
