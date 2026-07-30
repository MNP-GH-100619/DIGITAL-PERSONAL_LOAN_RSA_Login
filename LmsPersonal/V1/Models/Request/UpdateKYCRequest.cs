using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class UpdateKYCRequest
    {
        [JsonProperty("CustomerID")]
        public string CustomerID { get; set; }
      
        [JsonProperty("PANPhoto")]
        public string PANPhoto { get; set; }
        [JsonProperty("AadharPhoto1")]
        public string AadharPhoto1 { get; set; }
        [JsonProperty("AadharPhoto2")]
        public string AadharPhoto2 { get; set; }
        [JsonProperty("STATUS")]
        public string STATUS_ID { get; set; }
        [JsonProperty("REMARKS")]
        public string REMARKS { get; set; }

    }
    public class KYCReportRequest
    {
        public string Fromdate { get; set; }
        public string Todate { get; set; }
        public int Status { get; set; }
    }
    public class KycReportPhotoRequest
    {
        public string CUST_ID { get; set; }
    }
}
