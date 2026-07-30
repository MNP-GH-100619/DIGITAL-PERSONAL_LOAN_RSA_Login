using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class DueDateChangePostResponse :BaseResponse
    {
        public string outputMessage { get; set; }

    }
    public class SchemeidResponse : BaseResponse
    {
        public List<SchemaroiProperties> schemalist { get; set; }



    }

}
