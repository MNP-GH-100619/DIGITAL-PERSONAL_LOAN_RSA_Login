using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class CollectionTypeProperties
    {
        [JsonProperty("TypeID")]
        public string TYPE_ID { get; set; }
        [JsonProperty("TypeName")]
        public string TYPE_NAME { get; set; }       
    }

}
