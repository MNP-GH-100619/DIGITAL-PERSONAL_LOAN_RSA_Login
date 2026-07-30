using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class SMSDataResponse : BaseResponse
    {
        public int outStatus { get; set; }
        public string outputMessage { get; set; }
    }
    public class SendOTPResponse : BaseResponse
    {
        public string OTP { get; set; }
    }
}
