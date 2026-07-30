using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class DisbursementDataProperties
    {
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("PreApprovedAmt")]
        public decimal PREAPPROVEDAMOUNT { get; set; }      
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

    }
    public class DisbursementReportDataProperties
    {
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("OutStanding")]
        public decimal OutStanding { get; set; }
    }
    public class WeeklyReturnReportDataProperties
    {

        [JsonProperty("OutStanding")]
        public decimal OutStanding { get; set; }
        [JsonProperty("COLLECTION_AMOUNT")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("billingamount")]
        public decimal billingamount { get; set; }
        [JsonProperty("InterestRecvd")]
        public decimal InterestRecvd { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal InterestAmount { get; set; }
        [JsonProperty("DisbursedAmount")]
        public decimal DisbursedAmount { get; set; }

    }

    public class ArbitrationReportDataProperties
    {

        [JsonProperty("CustomerName")]
        public string customername { get; set; }
        [JsonProperty("Address")]
        public string Address { get; set; }
        [JsonProperty("loanid")]
        public string loan_id { get; set; }
        [JsonProperty("loan")]
        public string loan { get; set; }
        [JsonProperty("loanamount")]
        public decimal loanAmount { get; set; }
        [JsonProperty("loandate")]
        public DateTime loandate { get; set; }
        [JsonProperty("interestrate")]
        public decimal interest_rate { get; set; }
        [JsonProperty("outstandingdue")]
        public decimal outstandingdue { get; set; }
        [JsonProperty("settlement")]
        public decimal settlement { get; set; }
        [JsonProperty("emi")]
        public decimal emi { get; set; }
        [JsonProperty("stateid")]
        public int STATE_ID { get; set; }
        [JsonProperty("statename")]
        public string STATE_NAME { get; set; }
        [JsonProperty("branchid")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("branchname")]
        public string BRANCH_NAME { get; set; }

    }
}
