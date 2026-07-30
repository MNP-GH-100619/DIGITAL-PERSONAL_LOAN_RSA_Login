using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Models.Properties
{
    public class LoanSearchProperties
    {
        

        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }       
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        [JsonConverter(typeof(DateFormatConverter), "dd-MMM-yyyy")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("ApplId")]
        public string APPL_ID { get; set; }
    }
}
