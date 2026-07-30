using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.Models.Request
{
    public class NewMafilLoginRequest
    {

         
        public string employeeID { get; set; }
 
        public string password { get; set; }

        
        public LoginFormMode formMode { get; set; }

        
        public int branchID { get; set; }

       
        public string siganture { get; set; }

        
        public int PRODUCT_ID { get; set; }

    }
}
