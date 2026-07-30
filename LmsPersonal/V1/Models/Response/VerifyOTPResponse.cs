using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;


namespace LmsPersonal.V1.Models.Response
{
    public class VerifyOTPResponse : BaseResponse
    {
        public List<OTPCustomerTemplateProperties> customerTemplateList { get; set; }
        public List<OTPCustomerProperties> customerList { get; set; }
        public List<OTPCustomerDetailProperties> customerDetailList { get; set; }
        public List<OTPIdentityProperties> customerIdentityList { get; set; }
        public List<OTPNeftCustomerProperties> neftCustomerList { get; set; }
    }

    public class VerifyAgreementOTPResponse : BaseResponse
    {
        public string message { get; set; }
    }
}
