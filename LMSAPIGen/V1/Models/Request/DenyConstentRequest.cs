using LMSAPIGen.V1.Models.Properties;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;


namespace LMSAPIGen.V1.Models.Request
{
    public class DenyConstentRequest
    {
        [JsonPropertyName("cust_id")]
        public string cust_id { get; set; }
        [JsonPropertyName("denyAllowList")]
        public List<DenyconstentTittleProperties> DenyAllowList { get; set; }


        //[Required]
        //public string cust_id { get; set; }
        //[Required]
        //public int Location_Access { get; set; }
        //[Required]
        //public int Sms_Access { get; set; }
        //[Required]
        //public int Camera_Access { get; set; }
        //[Required]
        //public int Notification_Access { get; set; }
        //[Required]
        //public int Mail_Access { get; set; }
        //[Required]
        //public int Contact_Access { get; set; }
        //[Required]
        //public string Updated_Date { get; set; }
    }
    public class GetDenyConstentRequest
    {

        [JsonPropertyName("cust_id")]

        public string cust_id { get; set; }

    }
}
