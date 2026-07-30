using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Models.Properties
{
    public class CollectionDtlDataProperties
    {
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }       
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }       
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
        [JsonProperty("TraDate")]
        [JsonConverter(typeof(DateFormatConverter), "dd-MMM-yyyy")]
        public DateTime TRA_DT { get; set; }
    }
}
