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
   
    public class ManualEntryRequest
    {
        #region Declaration
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

     
        //[Required(ErrorMessage = "Loan ID is required")]        
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

      //  [Required(ErrorMessage = "Input details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
       // [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("InputStr")]
        public string INPUT_STR { get; set; }

        #endregion

    }
    public class ManualEntryDataRequest
    {
        #region Declaration
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }


        //[Required(ErrorMessage = "Trans ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid trans id")]
        [JsonProperty("TransID")]
        public int TRANS_ID { get; set; }

       // [Required(ErrorMessage = "Input details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
       // [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("InputStr")]
        public string INPUT_STR { get; set; }

        #endregion

    }

}
