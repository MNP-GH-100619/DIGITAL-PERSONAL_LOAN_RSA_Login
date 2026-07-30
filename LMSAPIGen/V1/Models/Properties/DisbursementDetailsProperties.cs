using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class DisbursementDetailsProperties
    {
        [JsonProperty("LoanCount")]
        public int LOAN_COUNT { get; set; }  
        [JsonProperty("PreApprovedAmt")]
        public decimal PREAPPROVEDAMOUNT { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }       
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }

    }
}
