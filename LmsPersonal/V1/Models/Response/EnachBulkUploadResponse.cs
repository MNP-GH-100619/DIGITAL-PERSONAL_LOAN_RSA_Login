using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class EnachBulkUploadResponse : BaseResponse
    {
        public List<EnachBulkUploadProperties> DataList;
    }
    public class EnachDuplicationResponse : BaseResponse
    {
        // public string mandate_id { get; set; }
        public List<EnachDuplicationlist> DataList;
    }
    public class EnachDuplicationinsertResponse : BaseResponse
    {
        public string message;
    }
    public class EnachDuplicationReportResponse : BaseResponse
    {
        public List<EnachBulkReportProperties> DataList;
    }
}
