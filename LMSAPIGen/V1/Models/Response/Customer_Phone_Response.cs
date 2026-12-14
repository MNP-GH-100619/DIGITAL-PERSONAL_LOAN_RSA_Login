using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class Customer_Phone_Response
    {
        [JsonPropertyName("cust_id")]

        public string Cust_id { get; set; }
    }  
}
