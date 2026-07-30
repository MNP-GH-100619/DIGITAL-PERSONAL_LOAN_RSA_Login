using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class OutstandingDataResponse : BaseResponse
    {
        public List<OutstandingDataProperties> outstandingDataList;
    }
    public class CustomerOutstandingDataResponse : BaseResponse
    {
        public List<CustomerOutstandingDataProperties> custoutstandingDataList;
    }
}
