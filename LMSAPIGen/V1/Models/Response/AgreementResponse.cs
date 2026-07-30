using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class AgreementResponse: BaseResponse
    {
        public string AgreementDetails { get; set; }
        public int Flag { get; set; }
    }
    public class getDetailsForAgreementResponse : BaseResponse
    {
        public decimal totintchg { get; set; }
        public decimal upfrontchg { get; set; }
        public decimal otherschg { get; set; }
        public decimal netdisbamt { get; set; }
        public decimal totamttobepaid { get; set; }
        public decimal apr { get; set; }
        public string repayfreqpr { get; set; }
        public decimal noofrepay { get; set; }
        public decimal annualpenalchg { get; set; }
        public decimal processfeert { get; set; }
    }
    public class GetAgreementDetailsResponse : BaseResponse
    {
        public string url { get; set; }
    }
}
