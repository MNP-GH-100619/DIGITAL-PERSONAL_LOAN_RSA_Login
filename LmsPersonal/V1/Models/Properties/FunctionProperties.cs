using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPI.V1.Models.Properties
{
    public class FunctionProperties
    {
        [JsonProperty("FunctionID")]
        public int FUNCTION_ID { get; set; }
        [JsonProperty("FunctionName")]
        public string FUNCTION_NAME { get; set; }
        [JsonProperty("Stage")]
        public string STAGE { get; set; }

    }
}
