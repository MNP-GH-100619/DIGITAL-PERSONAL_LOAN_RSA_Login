using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class EligibleCustomerProperties
    {
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("CustCount")]
        public int CUST_COUNT { get; set; }      
        [JsonProperty("ApprovedAmount")]
        public decimal APPROVED_AMOUNT { get; set; }       
    }
}
