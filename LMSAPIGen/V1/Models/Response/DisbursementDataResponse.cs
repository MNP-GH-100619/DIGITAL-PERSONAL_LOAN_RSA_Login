using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class DisbursementDataResponse : BaseResponse
    {
        public List<DisbursementDataProperties> disbursementList;        
    }
    public class DisbursementReportDataResponse : BaseResponse
    {
        public List<DisbursementReportDataProperties> disbursementreportList;
    }
    public class WeeklyReturnReportDataResponse : BaseResponse
    {
        public List<WeeklyReturnReportDataProperties> weeklyreturnreportList;
    }
    public class ArbitrationReportDataResponse : BaseResponse
    {
        public List<ArbitrationReportDataProperties> arbitrationreportList;
    }
}
