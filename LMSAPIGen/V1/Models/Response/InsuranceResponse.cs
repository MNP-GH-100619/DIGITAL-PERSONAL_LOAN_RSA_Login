using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace LMSAPIGen.V1.Models.Response
{
    public class InsuranceResponse : BaseResponse
    {
        public decimal insuranceAmt;
    }
    public class InsurancePostResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
    public class GetSchemeResponse : BaseResponse
    {
        public string data { get; set; }
    }
}
