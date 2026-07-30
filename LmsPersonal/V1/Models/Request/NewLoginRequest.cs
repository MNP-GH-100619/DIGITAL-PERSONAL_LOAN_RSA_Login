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
    public class NewLoginRequest
    {
        //public int empcode { get; set; }
        public string password { get; set; }
    }
    public class LoginRequest1
    {
        public LoginRequest1()
        {
        }

        [Required(ErrorMessage = "User id is required")]
        [StringLength(10, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid User id")]
        [JsonProperty("EmployeeID")]
        public string employeeID { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [JsonProperty("Password")]
        public string password { get; set; }

        [Required(ErrorMessage = "Form Mode is required")]
        [Range(1, (double)LoginFormMode.MaxValue, ErrorMessage = "please use valid employee id")]
        [JsonProperty("FormMode")]
        public LoginFormMode formMode { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int branchID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.siganture)]
        [JsonProperty("Signature")]
        public string siganture { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


    }
    public class EmployeeLoginRequest1
    {
        [Required(ErrorMessage = "Employee id is required")]
        [Range(1, int.MaxValue, ErrorMessage = "please use valid employee id")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Invalid employee id")]
        public int employeeID { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string password { get; set; }

        [Required(ErrorMessage = "Form Mode is required")]
        [Range(1, (double)LoginFormMode.MaxValue, ErrorMessage = "please use valid employee id")]
        public LoginFormMode formMode { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        public int branchID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.siganture)]
        public string siganture { get; set; }

    }

    public class LogoutRequest1
    {
        //[Required(ErrorMessage = Required.empCode)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.empCode)]
        //public string employeeCode { get; set; }

        [Required(ErrorMessage = "Employee code is required")]
        [StringLength(6, ErrorMessage = Invalid.validName)]
        [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid employee code")]
        public string employeeID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.token)]
        public string token { get; set; }
    }
    public class ValidationRequest
    {
        public string userContextObj { get; set; }
    }
}
