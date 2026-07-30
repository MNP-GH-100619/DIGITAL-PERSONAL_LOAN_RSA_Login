using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class ClosedLoanProperties
    {
        [JsonProperty("value_dt")]
        public string value_dt { get; set; }
        [JsonProperty("loan_no")]
        public string loan_no { get; set; }
    }
    public class LoanIdProperties
    {
        public string Loan_Id { get; set; }
    }
}
