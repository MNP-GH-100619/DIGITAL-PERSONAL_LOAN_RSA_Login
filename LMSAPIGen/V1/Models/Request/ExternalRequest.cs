using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class ExternalRequest
    {
        public string aadhaarNo { get; set; }
        public string consent { get; set; }
    }
    public class ExternalRequest1
    {
        public string otp { get; set; }
        public string aadhaarNo { get; set; }
        public string requestId { get; set; }
        public string consent { get; set; }

    }
    public class ExternalRequest2
    {
        public string image1B64 { get; set; }
        public string image2B64 { get; set; }
      

    }
    public class ExternalRequest3
    {
       
            public string pan { get; set; }
            public string aadhaarLastFour { get; set; }
            public string dob { get; set; }
            public string name { get; set; }
            public string address { get; set; }
            public string getContactDetails { get; set; }
            public string PANStatus { get; set; }
            public string isSalaried { get; set; }
            public string isDirector { get; set; }
            public string isSoleProp { get; set; }
            public string consent { get; set; }
        


    }
    public class ExternalRequest4
    {
        public string name1 { get; set; }
        public string name2 { get; set; }
        public string type { get; set; }
        public string preset { get; set; }
        public bool allowPartialMatch { get; set; }
        public bool suppressReorderPenalty { get; set; }
    }
    public class ExternalRequest5
    {

        public string fileBase64 { get; set; }
        public string responseType { get; set; }
        public string responseFormat { get; set; }
        public bool requiredConfidence { get; set; }
        public bool requiredOcr { get; set; }
        public string maskAadhaarImage { get; set; }
        public ClientData clientData { get; set; }
    }
    public class ClientData
    {
        public string caseId { get; set; }
    }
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

}
