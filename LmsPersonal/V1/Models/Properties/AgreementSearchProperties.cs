using LmsPersonal.V1.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class AgreementSearchProperties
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
    public class GetLoansForAgreementDownloadProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
    }
}
