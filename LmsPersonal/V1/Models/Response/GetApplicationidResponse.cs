using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class GetApplicationidResponse:BaseResponse
    {
        public string application_id { get; set; }
    }
}
