using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class AppNewLoginResponse:BaseResponse
    {
        public List<AppLoginProperties> customerdetails { get; set; }

        [JsonProperty("token")]
        public string token { get; set; }
    }
}
