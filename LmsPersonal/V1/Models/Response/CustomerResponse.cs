using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class CustomerResponse : BaseResponse
    {
        public string outputmessage { get; set; }
    }
    public class GetCustomerKycDtlsForVerificationResponse : BaseResponse
    {
        public List<GetCustomerKycDtlsForVerificationProperties> custList { get; set; }
    }
    public class GetPhotoDtlsForVerificationResponse : BaseResponse
    {
        public List<GetPhotoDtlsForVerificationProperties> custphotoList { get; set; }
    }
    public class GetKycDtlsResponse : BaseResponse
    {
        public string outputmessage { get; set; }
    }
    
}
