using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class DenyConstentResponse: BaseResponse
    {
        public string msg { get; set; }
       
    }
    public class GetDenyConstentResponse : BaseResponse
    {
        [JsonPropertyName("denyList")] 

        public List<DensyconstentProperties> DenyList { get; set; }
        public int cust_status { get; set; }
    }


}
