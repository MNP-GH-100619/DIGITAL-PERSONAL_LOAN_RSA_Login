using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class BulkUploadResponse : BaseResponse
    {
       
    }
    public class CustomerUploadResponse : BaseResponse
    {
        public List<CustomerUploadProperties> custloanProperties { get; set; }
    }
    public class CollectionBulkResponse : BaseResponse
    {
        public List<CollectionBulkProperties> bulkProperties { get; set; }
        public string outputMessage { get; set; }
    }
}
