using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class ReportsResponse1 : BaseResponse
    {
    }
    public class GetReportResponse1 : BaseResponse
    {
        public List<GetReportProperties1> resultset { get; set; }
    }
}
