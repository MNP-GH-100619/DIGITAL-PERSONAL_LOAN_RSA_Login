using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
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
        public string firmID { get; set; }
        public string productID { get; set; }
        public string flag { get; set; }

    }
   
}
