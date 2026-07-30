using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class AppNewLoginRequest
    {
        public string cust_Id { get; set; }
        public string password { get; set; }


        public string dev_Id { get; set; }
        public string lang_Id { get; set; }
    }
    //public class AppNewLoginRequest
    //{
    //    public string data { get; set; }
    //    public string iv { get; set; }


    //    public string key { get; set; }
    //    // public string lang_Id { get; set; }
    //}

}
