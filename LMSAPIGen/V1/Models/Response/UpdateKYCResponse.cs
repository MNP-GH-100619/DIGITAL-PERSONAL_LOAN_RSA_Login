using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class UpdateKYCResponse : BaseResponse
    {
    }
    public class KYCReportResponse : BaseResponse
    {
        public List<KYCReportProperties> KYClist { get; set; }
    }
    public class KYCReportPhotoResponse : BaseResponse
    {
        public List<KYCReportPhotoProperties> KYClist { get; set; }

    }
    public class ThirdPartyInfoResponse : BaseResponse
    {
        public List<ThirdPartyInfoProperties> pldatalist { get; set; }

    }
}
