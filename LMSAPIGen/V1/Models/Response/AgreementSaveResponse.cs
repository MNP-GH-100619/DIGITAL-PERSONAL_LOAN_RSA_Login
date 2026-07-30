using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class AgreementSaveResponse:BaseResponse
    {
    }
    public class getLanguageDetailsResponse : BaseResponse
    {
        public List<getlanguageDetails> resultset { get; set; }
    }
    public class getLoanTenureResponse : BaseResponse
    {
        public int tenure { get; set; }
    }
    public class getLoanDetailsRespose : BaseResponse
    {
        public List<getLoanIdDetailsProp> resultset { get; set; }
    }
    public class Agreement_Status_Response : BaseResponse
    {
        public string message { get; set; }
    }
}
