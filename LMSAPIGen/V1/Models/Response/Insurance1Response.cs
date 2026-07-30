using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class Insurance1Response : BaseResponse
    {
        public string InsuranceDetails { get; set; }
    }
    public class GetInsuranceResponse : BaseResponse
    {
        public List<GetInsuranceProperties> Insurancelist;
    }
}
