using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LmsPersonal.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class GSTDetailsResponse : BaseResponse
    {
        public string calculatedGST { get; set; }
    }

    public class GetPaymentModeResponse : BaseResponse
    {
        public List<GetpaymentModesProperties> paymentModes { get; set; }
    }
}
