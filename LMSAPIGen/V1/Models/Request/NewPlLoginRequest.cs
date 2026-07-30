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
    public class NewPlLoginRequest
    {
        public string emp_code { get; set; }
    }
    public class NewMafilLoginRequest
    {
        
        public string employeeID { get; set; }

       
        public string password { get; set; }

        public string langId { get; set; }
        public string device_id { get; set; }
        public string Flag { get; set; }


        public string formMode { get; set; }

        
        public string branchID { get; set; }

       
        public string siganture { get; set; }
       
        public string ProductID { get; set; }


    }
    public class MafilRequest
    {

        public string employeeID { get; set; }

        public string password { get; set; }


        public LoginFormMode formMode { get; set; }


        public int branchID { get; set; }


        public string siganture { get; set; }


        public int PRODUCT_ID { get; set; }

         


    }
    public class MafilRequestNew
    {
        public string uid { get; set; }

        public string pass { get; set; }

        public string langId { get; set; }
        public string device_id { get; set; }

    }



}
