using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class CustomerListResponse: BaseResponse
    {
        public List<CustomerListProperties> customerList;
        public string PHONE_NO { get; set; }
    }
}
