using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class ProductMasterResponse : BaseResponse
    {
        public List<ProductMasterProperties> productList { get; set; }
        public List<CommonMasterProperties1> statusList { get; set; }
        public List<CommonMasterProperties1> loanSanctionTypeList { get; set; }
        public List<CommonMasterProperties1> securityTypeList { get; set; }
        public List<CommonMasterProperties1> productTypeList { get; set; }
    }
    public class CommonMasterReponse1 : BaseResponse
    {
        public List<CommonMasterProperties1> commonDataList { get; set; }
    }
}
