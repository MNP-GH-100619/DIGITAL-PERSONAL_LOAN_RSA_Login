using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class Login1Response : BaseResponse
    {
    }
    public class LoginuserdetailsResponse1 : BaseResponse
    {
        public List<ProductMasterProperties1> productList { get; set; }
        public List<FirmMasterProperties1> firmList { get; set; }
        public List<ReportDetails1Properties> reportList { get; set; }
    }
    
}
