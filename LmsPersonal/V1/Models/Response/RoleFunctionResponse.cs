using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
namespace LMSAPI.V1.Models.Response
{
    public class RoleFunctionResponse : BaseResponse
    {      
        public List<RoleProperties> roleList { get; set; }
        public List<FunctionProperties> functionList { get; set; }
        public List<CommonMasterProperties> statusList { get; set; }
        public List<RoleProperties> roleFnList { get; set; }

      
    }

    public class AddcustomerAddressDtlsResponse : BaseResponse
    {
       public string outputmsg { get; set; }
    }
}
