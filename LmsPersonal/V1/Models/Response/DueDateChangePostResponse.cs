using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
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
