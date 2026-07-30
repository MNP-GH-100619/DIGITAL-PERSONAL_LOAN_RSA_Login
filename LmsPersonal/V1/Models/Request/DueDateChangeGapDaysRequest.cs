using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class DueDateChangeGapDaysRequest
    {
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("DueDate")]
        public string DUE_DATE { get; set; }

        [JsonProperty("DUE_DAY")]
        public int DUE_DAY { get; set; }
    }
    public class SchemeidRequest
    {
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
    }
}
