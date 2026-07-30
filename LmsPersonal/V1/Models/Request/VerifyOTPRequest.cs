using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class VerifyOTPRequest
    {
        public string mobile { get; set; }
        public string OTP { get; set; }
    }
}
