using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class NachApprovalResponse : BaseResponse
    {
        public List<NachApprovalProperties> NachApprovalList;
    }

    public class NachApprovalUpdateResponse : BaseResponse
    {
        
    }
    public class NachApprovalLoadResponse : BaseResponse
    {
        
            public List<NachApprovalLoadProperties> NachApprovalLoadList;
    }
    public class NACHResendResponse : BaseResponse
    {
        public string outputMessage { get; set; }
    }
}
