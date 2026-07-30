using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class OutstandingDataProperties
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("MaxPreApprovedAmt")]
        public decimal MAXPREAPPROVEDAMOUNT { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("Phone1")]
        public string PHONE1 { get; set; }
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }
        [JsonProperty("Period")]
        public int PERIOD { get; set; }      
       

    }
    public class CustomerOutstandingDataProperties
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }

        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanBalance")]
        public decimal LOAN_BALANCE { get; set; }
        [JsonProperty("DebtBalance")]
        public decimal DEBT_BALANCE { get; set; }

    }
}
