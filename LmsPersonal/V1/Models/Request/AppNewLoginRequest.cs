using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class AppNewLoginRequest
    {
        public string cust_Id { get; set; }
        public string password { get; set; }


        public string dev_Id { get; set; }
        public string lang_Id { get; set; }
    }
}
