using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class OverSightRequest
    {
       
    }
    public class GetDashboardDetailsRequest
    {
        [JsonProperty("FromDate")]
        public string FromDate { get; set; }
        [JsonProperty("Flag")]
        public string flag { get; set; }
      

    }
    public class GetDashboardDetailsByLoanNoRequest
    {
        [JsonProperty("LoanNo")]
        public string loanno { get; set; }
    }
    public class UpdateOverSightVerifyDtlsRequest
    {
        [JsonProperty("LoanNo")]
        public string loanno { get; set; }
        [JsonProperty("VerifyBy")]
        public string verifyby { get; set; }
        [JsonProperty("Remarks")]
        public string remarks { get; set; }
        [JsonProperty("VerifyStatus")]
        public int verifystatus { get; set; }
    }
    public class UpdateOverSightDocumentsRequest
    {

        [JsonProperty("CustomerID")]
        public string CustomerID { get; set; }
        [JsonProperty("CustomerPhoto")]
        public string CustomerPhoto { get; set; }
        [JsonProperty("PANPhoto")]
        public string PANPhoto { get; set; }
        [JsonProperty("AadharPhotoFront")]
        public string AadharPhotoFront { get; set; }
        [JsonProperty("AadharPhotoBack")]
        public string AadharPhotoBack { get; set; }
        [JsonProperty("Statusid")]
        public string Status_id { get; set; }
        [JsonProperty("EnterBy")]
        public string EnterBy { get; set; }       
        [JsonProperty("LoanID")]
        public string LoanID { get; set; }

    }
}
