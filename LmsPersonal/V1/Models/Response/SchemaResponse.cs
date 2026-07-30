using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class SchemaResponse:BaseResponse
    {
        public int SCHEME_ID { get; set; }
        public string message { get; set; }


    }
    public class GetSchemaResponse : BaseResponse
    {
        public List<SchemaProperties> schemalist { get; set; }

    }

}
