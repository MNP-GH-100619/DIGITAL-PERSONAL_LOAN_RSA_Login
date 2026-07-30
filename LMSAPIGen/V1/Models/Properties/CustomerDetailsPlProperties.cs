using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerDetailsPlProperties
    {
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("Name")]
        public string NAME { get; set; }
        [JsonProperty("HouseName")]
        public string HOUSE_NAME { get; set; }      
        [JsonProperty("AddressLine2")]
        public string ADDRESS_LINE_2 { get; set; }
        [JsonProperty("AddressLine3")]
        public string ADDRESS_LINE_3 { get; set; }
        [JsonProperty("Pincode")]
        public string PINCODE { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }      
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("mother")]
        public string mother { get; set; }
        [JsonProperty("father")]
        public string father { get; set; }
        [JsonProperty("stateid")]
        public int stateid { get; set; }

    }
    public class CustDtlsProperties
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


    }
    public class CustomerDetailsGetProperties
    {
        [JsonProperty("phone")]
        public string phone1 { get; set; }
        [JsonProperty("mobile")]
        public string mobile { get; set; }
        [JsonProperty("mother")]
        public string mother { get; set; }
        [JsonProperty("father")]
        public string father { get; set; }
        [JsonProperty("house")]
        public string house { get; set; }
        [JsonProperty("locality")]
        public string locality { get; set; }
        [JsonProperty("pinserial")]
        public string pinserial { get; set; }
        [JsonProperty("pincode")]
        public string pincode { get; set; }
        [JsonProperty("stateid")]
        public int stateid { get; set; }

        [JsonProperty("languageid")]
        public int languageid { get; set; }
        [JsonProperty("Name")]
        public string Name { get; set; }
        [JsonProperty("State")]
        public string state { get; set; }
        [JsonProperty("PostOffice")]
        public string PostOffice { get; set; }
        [JsonProperty("district")]
        public string district { get; set; }
        [JsonProperty("address")]
        public string address { get; set; }
    }
}
