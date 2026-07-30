using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Utilities;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class PayuUpdateProperties
    {

        [JsonProperty("LoanDate")]
        [JsonConverter(typeof(DateFormatConverter), "dd-MMM-yyyy")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }      
        [JsonProperty("Amount")]
        public decimal amount { get; set; }       
    }

}
