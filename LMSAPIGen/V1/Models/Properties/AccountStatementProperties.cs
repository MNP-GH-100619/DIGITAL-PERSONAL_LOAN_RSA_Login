using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Models.Properties
{
    public class AccountStatementProperties
    {
        [JsonProperty("Transid")]
        public int TRANSID { get; set; }

        [JsonProperty("Tradt")]
        [JsonConverter(typeof(DateFormatConverter), "dd-MMM-yyyy")]
        public DateTime TRADT { get; set; }
        [JsonProperty("Descr")]
        public string DESCR { get; set; }
        [JsonProperty("Debit")]
        public decimal DEBIT { get; set; }
        [JsonProperty("Credit")]
        public decimal CREDIT { get; set; }
        [JsonProperty("Balance")]
        public decimal BALANCE { get; set; }
    }
}
