using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class SchemeDataProperties
    {

        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }
        [JsonProperty("SchemeName")]
        public string SCHEME_NAME { get; set; }     
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }      
        [JsonProperty("ROI")]
        public decimal ROI { get; set; }
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }     
    }

}
