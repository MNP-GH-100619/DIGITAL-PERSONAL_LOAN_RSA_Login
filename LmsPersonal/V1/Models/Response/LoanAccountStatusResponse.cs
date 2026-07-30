using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class LoanAccountStatusResponse : BaseResponse
    {
        public string Message { get; set; }
    }
    public class ApprovalResponse : BaseResponse
    {
        public string Message { get; set; }

    }
    public class GetRequestDataResponse : BaseResponse
    {
        public string Message { get; set; }
        public List<LoanAccountStatusPropertes> loanlist { get; set; }

    }
    public class GetDashBoardDataResponse : BaseResponse
    {
        public string Message { get; set; }
        public List<DashBoardPropertes> dashboardlist { get; set; }

    }
   
}
