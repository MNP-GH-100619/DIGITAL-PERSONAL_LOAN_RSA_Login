using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Request
{
   
    public class LoginRequest
    {
        #region Declaration
       
        [JsonProperty("EncryptedText")]
        public string ENCRYPTED_TEXT { get; set; }

        [JsonProperty("EncryptedTextPwd")]
        public string ENCRYPTED_TEXT_PWD { get; set; }
        #endregion


       // [Required(ErrorMessage = "User id is required")]
      //  [StringLength(10, ErrorMessage = Invalid.validName)]
       // [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid User id")]
        [JsonProperty("EmployeeID")]
        public string employeeID { get; set; }

       // [Required(ErrorMessage = "Password is required")]
        [JsonProperty("Password")]
        public string password { get; set; }

       // [Required(ErrorMessage = "Form Mode is required")]
       // [Range(1, (double)LoginFormMode.MaxValue, ErrorMessage = "please use valid employee id")]
        [JsonProperty("FormMode")]
        public LoginFormMode formMode { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
       // [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int branchID { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.siganture)]
        [JsonProperty("Signature")]
        public string siganture { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
    }

}
