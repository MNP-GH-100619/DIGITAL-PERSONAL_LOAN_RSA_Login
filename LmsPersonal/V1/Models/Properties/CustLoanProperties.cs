using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class CustLoanProperties
    {

        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("Classification")]
        public string CLASSIFICATION { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("Tenure")]
        public decimal TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
        public decimal Net_Outstanding { get; set; }
        public string Maturity_Date { get; set; }
        [JsonProperty("LoanStatus")]
        public string LoanStatus { get; set; }
        public decimal DISBURSED_AMOUNT { get; set; }
    }
}
