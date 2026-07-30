using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class Login1Request
    {
    }
    public class LoginUserDetailsRequest1
    {
        public LoginUserDetailsRequest1()
        {
        }
        public string employeeID { get; set; }
        public int firmID { get; set; }
        public int productID { get; set; }
        public int flag { get; set; }

    }
}
