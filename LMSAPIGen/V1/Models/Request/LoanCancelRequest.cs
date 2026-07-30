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
    public class LoanCancelRequest
    {
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        //[Required(ErrorMessage = "Loan ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Loan ID")]
        [JsonProperty("LoanID")]
        public int LOAN_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.branchID)]
        //[JsonProperty("BranchID")]
        //public int Branch_ID { get; set; }

       // [Required(ErrorMessage = "User ID is required")]
        [JsonProperty("UserID")]
        public string Request_UserID { get; set; }

      //  [Required(ErrorMessage = "comment is required")]
        [JsonProperty("Reason")]
        public string Reason_ForCancel { get; set; }
    }
}
