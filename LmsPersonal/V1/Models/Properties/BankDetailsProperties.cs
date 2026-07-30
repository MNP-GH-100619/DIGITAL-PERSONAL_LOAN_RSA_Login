using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class BankDetailsProperties
    {
        [JsonProperty("ifsccode")]
        public string IFSC_CODE { get; set; }
        [JsonProperty("beneficiaryAccount")]
        public string BENEFICIARY_ACCOUNT { get; set; }
        [JsonProperty("beneficiary_bank")]
        public string beneficiary_bank { get; set; }
        [JsonProperty("branch_id")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("branch_name")]
        public string branch_name { get; set; }
        
    }

}
