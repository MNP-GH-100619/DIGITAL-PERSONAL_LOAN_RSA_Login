using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerDetailsProperties
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("ApprovedAmt")]
        public decimal APPROVED_AMT { get; set; }      
        [JsonProperty("OutstandingAmt")]
        public decimal OUTSTANDING_AMT { get; set; }
        [JsonProperty("TopupAmt")]
        public decimal TOPUP_AMT { get; set; }
        [JsonProperty("SchemeDtls")]
        public string SCHEME_DTLS { get; set; }
        [JsonProperty("EsignFlag")]
        public int ESIGN_FLAG { get; set; }

        [JsonProperty("CustomerPhone")]
        public string Customer_Phone { get; set; }


        [JsonProperty("CustomerBank")]
        public string Customer_Bank { get; set; }

        [JsonProperty("BankVerifiedFlag")]
        public string BankVerifiedFlag { get; set; }
        [JsonProperty("BounceCharge")]
        public decimal BounceCharge { get; set; }

        [JsonProperty("OverDueInt")]
        public decimal OverDueInt { get; set; }

    }

    public class SchemeDetailsProperties
    {
        [JsonProperty("ROI")]
        public decimal ROI { get; set; }
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("CalculationType")]
        public int CALCULATION_TYPE { get; set; }
        [JsonProperty("ProcessingFee")]
        public decimal PROCESSING_FEE { get; set; }
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }
    }
}
