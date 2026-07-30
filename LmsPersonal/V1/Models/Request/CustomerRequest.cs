using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
    public class CustomerRequest
    {
        #region Declaration

        [JsonProperty("CustomerID")]
        public string CustomerID { get; set; }

        [JsonProperty("AadharNo")]
        public string AadharNo { get; set; }

        [JsonProperty("PANNo")]
        public string PANNo { get; set; }

        [JsonProperty("CustomerPhoto")]
        public string CustomerPhoto { get; set; }
        [JsonProperty("PANPhoto")]
        public string PANPhoto { get; set; }
        [JsonProperty("AadharPhoto1")]
        public string AadharPhoto1 { get; set; }
        [JsonProperty("AadharPhoto2")]
        public string AadharPhoto2 { get; set; }
        [JsonProperty("EnterBy")]
        public string EnterBy { get; set; }

        #endregion
        public class GetPhotoDtlsForVerificationRequest
        {
            public string Customerid { get; set; }
        }
        public class GetCustomerKycDtlsForVerificationRequest
        {
            public string From_dt { get; set; }
            public string To_dt { get; set; }
        }
    }
}
