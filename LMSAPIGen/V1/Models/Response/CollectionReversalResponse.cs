using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class CollectionReversalResponse
    {
        public string outputMessage { get; set; }

    }
    public class CollectionReversalDocUploadResponse : BaseResponse
    {

        public string Message { get; set; }
    }
    public class GetCollectionReversalDocUploadResponse : BaseResponse
    {

        public List<dataProperties> SettlementList;
    }
}
