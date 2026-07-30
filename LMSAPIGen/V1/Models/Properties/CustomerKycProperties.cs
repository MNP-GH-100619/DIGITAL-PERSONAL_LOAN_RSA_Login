using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CustomerKycProperties
    {

    }
    public class GetCustomerKycDtlsForVerificationProperties
    {
        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }
        [JsonProperty("AadharNo")]
        public string AadharNo { get; set; }
        [JsonProperty("PANNo")]
        public string PANNo { get; set; }

    }
    public class GetPhotoDtlsForVerificationProperties
    {
        public byte[] Cust_photo { get; set; }
        public byte[] pan_photo { get; set; }
        public byte[] aadhar_photo1 { get; set; }
        public byte[] aadhar_photo2 { get; set; }
    }

}
