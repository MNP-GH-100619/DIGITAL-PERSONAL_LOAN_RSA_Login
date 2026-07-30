using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Utilities;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class InstallmentScheduleProperties
    {

        [JsonProperty("DueDate")]
        [JsonConverter(typeof(DateFormatConverter), "dd-MMM-yyyy")]
        public DateTime DUE_DATE { get; set; }
        [JsonProperty("InstallmentNo")]
        public string INSTALLMENT_NO { get; set; }     
        [JsonProperty("InstallmentAmount")]
        public decimal INSTALLMENT_AMOUNT { get; set; }      
        [JsonProperty("PrincipalAmount")]
        public decimal PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("OpeningBalance")]
        public decimal opening_balance { get; set; }
    }

}
