using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class ExternalResponse0 : BaseResponse
    {
       
            public string outputmsg { get; set; }
       
    }
    public class ExternalKycResponse : BaseResponse
    {
        public List<ExternalProperties> ExternalDetails;
    }
    public class ExternalKycImageResponse : BaseResponse
    {
        public List<ExternalImageProperties> ExternalImageDetails;
    }
    public class ExternalKycReportResponse : BaseResponse
    {
        public List<ExternalReportProperties> ExternalReport;
    }
    //public class ExternalKycReportResponsereject : BaseResponse
    //{
    //    public List<ExternalReportPropertiesReject> ExternalReport;
    //}
}
