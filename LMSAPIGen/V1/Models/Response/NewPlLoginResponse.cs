using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Response
{
    public class NewPlLoginResponse : BaseResponse
    {
        public int ROLE_ID { get; set; }
    }
    public class NewMafilLoginResponse : BaseResponse
    {
        

       
        //public LoginStatus LOGIN_STATUS { get; set; }
        public string token { get; set; }
        //public string loginKey { get; set; }
        public string message { get; set; }
        public string customerid { get; set; }
        public string customername { get; set; }
        //public string custlang { get; set; }
        //public string uniquesessid { get; set; }
        //public string requestid { get; set; }
        //public string status { get; set; }
        //public string status1 { get; set; }
        //public string result { get; set; }
        //public string mpinstatus { get; set; }





    }
    public class NewnewMafilLoginResponse : BaseResponse
    {
        public LoginStatus LOGIN_STATUS { get; set; }
        public string token { get; set; }
        public string loginKey { get; set; }
        public string message { get; set; }
        public string customerid { get; set; }
        public string customername { get; set; }
        public string custlang { get; set; }
        public string uniquesessid { get; set; }
        public string requestid { get; set; }
        public string status { get; set; }
        // public string status1 { get; set; }
        public string result { get; set; }
        public string mpinstatus { get; set; }


    }

    public class MafilLoginResponse : BaseResponse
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
    public class NewMafilResponce  
    {
        //public LoginStatus LOGIN_STATUS { get; set; }
        public string token { get; set; }
       // public string loginKey { get; set; }
        public string message { get; set; }
        public string customerid { get; set; }
        public string customername { get; set; }
       // public string custlang { get; set; }
       // public string uniquesessid { get; set; }
       // public string requestid { get; set; }
       // public string status { get; set; }
       ////public string status1 { get; set; }
       // public string result { get; set; }
       // public string mpinstatus { get; set; }

    }

    public class NewmafResponce
    {
        public string token { get; set; }
    }

    public class GenerateTokenResponse : BaseResponse
    {
        public string Token { get; set; }
        public string Message { get; set; }
    }



}
