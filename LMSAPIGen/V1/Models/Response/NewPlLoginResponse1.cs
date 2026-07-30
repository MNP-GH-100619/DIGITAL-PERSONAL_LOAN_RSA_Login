using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class NewPlLoginResponse1 : BaseResponse
    {
        public int ROLE_ID { get; set; }
    }
    public class NewMafilLoginResponse1 : BaseResponse
    {
        public int EMP_CODE { get; set; }
        public string EMP_NAME { get; set; }
        public int BRACH_ID { get; set; }
        public string BRANCH_NAME { get; set; }

        public int FIRM_ID { get; set; }
        public string FIRM_NAME { get; set; }
        public int ACCESS_ID { get; set; }
        public int POST_ID { get; set; }
        public int rolE_ID { get; set; }
        public int LOGIN_STATUS { get; set; }
        public string token { get; set; }
        public string loginKey { get; set; }
        public string message { get; set; }

    }
    public class MafilLoginResponse1 : BaseResponse
    {
        public int loginStatus { get; set; }
        public int firmID { get; set; }
        public string firmName { get; set; }
        public int empCode { get; set; }
        public string employeeName { get; set; }
        public int branchID { get; set; }
        public string branchName { get; set; }
        public int accessID { get; set; }
        public int roleID { get; set; }
        public int postID { get; set; }
        public string token { get; set; }
        public string mobileNumber { get; set; }
        public string loginKey { get; set; }


    }
}
