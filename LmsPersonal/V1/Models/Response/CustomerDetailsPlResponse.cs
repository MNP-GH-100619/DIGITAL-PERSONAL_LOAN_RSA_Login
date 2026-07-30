using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;

namespace LMSAPI.V1.Models.Response
{
    public class CustomerDetailsPlResponse : BaseResponse
    {
        public List<CustomerDetailsPlProperties> customerDtlsList;       
    }
    public class CustDtlsResponse : BaseResponse
    {
        public List<CustDtlsProperties> customerDtlsList;
    }
    public class CustomerDetailsGetResponse : BaseResponse
    {
        public List<CustomerDetailsGetProperties> customerDtlsGetList;
    }
}
