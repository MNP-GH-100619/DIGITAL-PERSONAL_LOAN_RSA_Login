using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class DueListProperties
    {
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("Phone1")]
        public string PHONE1 { get; set; }
        [JsonProperty("LoanDate")]
        public string LOAN_DATE { get; set; }
        [JsonProperty("DueDate")]
        public string Due_DATE { get; set; }
        [JsonProperty("DueAmt")]
        public decimal DUEAMOUNT { get; set; }
        [JsonProperty("LoanBal")]
        public decimal LOAN_BALANCE { get; set; }
        [JsonProperty("DebtorsBal")]
        public decimal DEBTORS_BALANCE { get; set; }
        [JsonProperty("LoanAmt")]
        public decimal LOANAMOUNT { get; set; }

    }
}
