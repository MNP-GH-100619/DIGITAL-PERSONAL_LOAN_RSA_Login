using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LmsPersonal.V1.Models.Properties
{
    public class LoanCancelPoperties
    {
        [JsonProperty("LoanID")]
        public int LOAN_ID { get; set; }

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("BranchID")]
        public int Branch_ID { get; set; }

        [JsonProperty("Application_ID")]
        public string Application_ID { get; set; }

        [JsonProperty("Customer_id")]
        public string Customer_id { get; set; }

        [JsonProperty("Reason_Comment")]
        public string Reason_Comment { get; set; }
    }
}
