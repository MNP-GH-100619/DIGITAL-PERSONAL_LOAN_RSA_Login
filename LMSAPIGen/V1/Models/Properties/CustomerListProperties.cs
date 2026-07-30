using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerListProperties
    {
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("MaxPreApprovedAmt")]
        public decimal MAXPREAPPROVEDAMOUNT { get; set; }      
        [JsonProperty("MaxTenure")]
        public int MAXTENURE { get; set; }
        [JsonProperty("MaxROI")]
        public decimal MAXROI { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

    }
}
