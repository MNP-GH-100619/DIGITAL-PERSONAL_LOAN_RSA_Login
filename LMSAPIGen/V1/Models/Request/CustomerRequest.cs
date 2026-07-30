using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Request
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

    }
    public class GetPhotoDtlsForVerificationRequest
    {
        public string Customerid { get; set; }
    }

    public class AddcustomerAddressDtlsRequest
    {

        public string pan { get; set; }
        public string name { get; set; }
        public string gender { get; set; }
        public string aadharnum { get; set; }
        public string dob { get; set; }
        public string building_name { get; set; }
        public string locality { get; set; }
        public string street_name { get; set; }
        public string pincode { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string mobile_num { get; set; }
        public string customer_id { get; set; }
    }
    public class GetCustomerKycDtlsForVerificationRequest
    {
        public string From_dt { get; set; }
        public string To_dt { get; set; }
    }
}
