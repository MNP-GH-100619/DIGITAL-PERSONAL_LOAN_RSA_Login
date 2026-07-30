using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.Models.Response
{
    public class NewLoginResponse : BaseResponse
    {
        public string PASSWORD { get; set; }
    }
    public class LoginResponse1 : BaseResponse
    {

        public LoginResponse1()
        {

        }
        public LoginStatus loginStatus { get; set; }
        public int firmID { get; set; }
        public int productID { get; set; }
        public int branchID { get; set; }
        public string firmName { get; set; }
        public string employeeName { get; set; }
        public string branchName { get; set; }
        public string token { get; set; }
        public string loginKey { get; set; }
        public string empCode { get; set; }
        public List<RoleFunctionProperties> rolefunctionList { get; set; }
    }
    public class LogoutResponse1 : BaseResponse
    {
    }
    public class ValidationResponse: BaseResponse
    {
        public ValidationResponse()
        {
            isDataAvailable = false;
        }
        public bool isDataAvailable { get; set; }
        public int flag { get; set; }
    }
    public class EmployeeLoginResponse1 :BaseResponse
    {
        public LoginStatus loginStatus { get; set; }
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
