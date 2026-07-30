using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class NewPlLoginResponse:BaseResponse
    {
        public int ROLE_ID { get; set; }
    }
    public class GetLoginDataResponse : BaseResponse
    {
        // public List<getlogindataproperties> loglist{ get; set; }
        public int EMP_CODE { get; set; }
        public string EMP_NAME { get; set; }
        public int BRACH_ID { get; set; }
        public string BRANCH_NAME { get; set; }

        public int FIRM_ID { get; set; }
        public string FIRM_NAME { get; set; }
        public int ACCESS_ID { get; set; }
        public int POST_ID { get; set; }
        public int ROLE_ID { get; set; }
        public string LOGIN_STATUS { get; set; }
        public string token { get; set; }
        public string loginKey { get; set; }
        public string message { get; set; }


    }
}
