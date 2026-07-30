using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class AppNewLoginResponse:BaseResponse
    {
        public List<AppLoginProperties> customerdetails { get; set; }
        public string token {  get; set; }
    }
}
