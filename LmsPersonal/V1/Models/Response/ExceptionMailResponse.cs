using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class ExceptionMailResponse : BaseResponse
    {
    }
     
    public class SmsAndMailResponse : BaseResponse
{

}
    public class Customer_OTPResponse : BaseResponse
    {
        //public string OTP { get; set; }
        public string message { get; set; }
    }
}
