using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class OverSightResponse : BaseResponse
    {
        
    }
    public class GetDashboardDetailsResponse : BaseResponse
    {
        public List<GetDashboardDetailsProperties> DataList;
    }
    public class GetDashboardDetailsByLoanNoResponse : BaseResponse
    {
        public List<GetDashboardDetailsByLoanNoProperties> DataList;
        public List<GetDocumentDetailsByLoanNoProperties> DocList;
        public List<GetDocumentDetailsHistoryProperties> DocListhis;
    }

}
