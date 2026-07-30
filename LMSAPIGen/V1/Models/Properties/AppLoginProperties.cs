using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
   
    public class AppLoginProperties
    {
        [JsonProperty("customer_id")]
        public string customer_id { get; set; }

        [JsonProperty("customer_name")]
        public string customer_name { get; set; }
       

    }
}
