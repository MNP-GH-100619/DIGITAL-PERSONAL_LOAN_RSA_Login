using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class SoaResponse : BaseResponse
    {
        public List<SoaProperties> DataList;
    }
    public class BounceChargeResponse : BaseResponse
    {
        public List<BounceChargeProperties> DataList;
    }
    public class GetChargeDtlResponse : BaseResponse
    {
        public List<GetChargeDtlProperties> DataList;
    }
}
