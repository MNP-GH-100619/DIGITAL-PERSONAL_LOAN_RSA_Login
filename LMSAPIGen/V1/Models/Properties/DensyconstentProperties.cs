using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;


namespace LMSAPIGen.V1.Models.Properties
{
    public class DensyconstentProperties
    {
        [JsonPropertyName("id")]
        public int id { get; set; }
        [JsonPropertyName("tittle")]

        public string tittle { get; set; }
        [JsonPropertyName("tittle_content")]

        public string tittle_content { get; set; }
        [JsonPropertyName("deny_allow_status")]

        public int deny_allow_status { get; set; }


    }
    public class DenyconstentTittleProperties
    {
        [JsonPropertyName("id")]

        public int id { get; set; }
        [JsonPropertyName("deny_allow_status")]

        public int deny_allow_status { get; set; }
    }
}
