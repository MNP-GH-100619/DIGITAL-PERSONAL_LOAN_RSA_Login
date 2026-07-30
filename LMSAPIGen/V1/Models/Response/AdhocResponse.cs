using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class AdhocResponse:BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class AdhocChargeResponse:BaseResponse
    {
        public List<AdhocChargeProperties> chargeProperties { get; set; }
    }
}
