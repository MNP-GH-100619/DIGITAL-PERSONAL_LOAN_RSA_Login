using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class ExternalRequest0
    {

        [JsonProperty("CustomerID")]
        public string CustomerID { get; set; }

        [JsonProperty("CustomerName")]
        public string CustomerName { get; set; }

        [JsonProperty("CustomerPhoto")]
        public string CustomerPhoto { get; set; }

        [JsonProperty("PANPhoto")]

        public string PANPhoto { get; set; }


        [JsonProperty("AadharPhotoFrontTop")]
        public string AadharPhoto1 { get; set; }

        [JsonProperty("AadharPhotoFrontBottom")]

        public string AadharPhoto2 { get; set; }

        [JsonProperty("AadharPhotoBack")]

        public string AadharPhoto3 { get; set; }

      

        public string Status_id { get; set; }

        //public DateTime Enterdate { get; set; }
        public string Identityid { get; set; }
        public string Remarks { get; set; }
        public string EnterBy { get; set; }
        public List<AadharDataRequest> AadharData { get; set; }
        public List<PanDataRequest> PanData { get; set; }


    }

    public class AadharDataRequest
    {
        [JsonProperty("AadharNo")]
        public string AadharNo { get; set; }

        [JsonProperty("District")]
        public string District { get; set; }

        [JsonProperty("Country")]
        public string Country { get; set; }

        [JsonProperty("Locality")]
        public string Locality { get; set; }

        [JsonProperty("PinCode")]
        public string Pincode { get; set; }
        [JsonProperty("State")]
        public string State { get; set; }


    }
    public class PanDataRequest
    {

        //[JsonProperty("Gender")]
        //public string Gender { get; set; }
        //[JsonProperty("Issalaried")]
        //public string Issalaried { get; set; }

        //[JsonProperty("IssueDate")]
        //public string Issuedate { get; set; }
        //[JsonProperty("MobileNumber")]
        //public string Mobileno { get; set; }
        [JsonProperty("PANNo")]
        public string PANNo { get; set; }
        [JsonProperty("PANCustomerName")]
        public string PANCustomerName { get; set; }

    }
    public class kycimagerequest
    {
        public string customer_id { get; set; }
    }

    public class UpdatedKycDetailsrequest
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string Status { get; set; }
    }

    public class KycDetailsrequest
    {
        public string fromdate { get; set; }
        public string todate { get; set; }
    }
    //public class UpdatedKycDetailsrequestforreject
    //{
    //    public string fromdate { get; set; }
    //    public string todate { get; set; }
    //    //public string Status { get; set; }
    //}

}
