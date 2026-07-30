using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class NachApprovalProperties
    {
        [JsonProperty("ApplicationId")]
        public string ApplicationId { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("Branch")]
        public string Branch { get; set; }

        [JsonProperty("CustomerId")]
        public string CustomerId { get; set; }

        [JsonProperty("LoanAmount")]
        public string LoanAmount { get; set; }

        [JsonProperty("Tenure")]
        public string Tenure { get; set; }

        [JsonProperty("InterestRate")]
        public string InterestRate { get; set; }

        [JsonProperty("BankDetails")]
        public string BankDetails { get; set; }

        [JsonProperty("Status")]
        public string Status { get; set; }
    }
    public class NachApprovalLoadProperties
    {
        [JsonProperty("ApplicationId")]
        public string ApplicationId { get; set; }
    }
}
