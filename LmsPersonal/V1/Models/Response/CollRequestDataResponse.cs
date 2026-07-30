using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class CollRequestDataResponse : BaseResponse
    {
        public List<CollRequestDataProperties> collReqDataList { get; set; }
    }
    public class LoanClosureApprovalResponse : BaseResponse
    {

        public string outputMessage { get; set; }
    }

}
