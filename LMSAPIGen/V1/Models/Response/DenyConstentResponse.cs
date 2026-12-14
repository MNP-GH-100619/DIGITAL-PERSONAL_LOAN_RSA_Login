using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace LMSAPIGen.V1.Models.Response
{
    public class DenyConstentResponse:BaseResponse
    {
        public string msg { get; set; }
    }
    public class GetDenyConstentResponse : BaseResponse
    {

        [JsonPropertyName("denyList")]
        public List<DensyconstentProperties> DenyList { get; set; }
        [JsonPropertyName("cust_status")]

        public int cust_status { get; set; }
    }
}
