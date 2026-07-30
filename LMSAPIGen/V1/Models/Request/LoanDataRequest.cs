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
    public class LoanDataRequest
    {

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        //[StringLength(Constants.Ints.keyLength, ErrorMessage = Invalid.validName)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        //[StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string Loan_ID { get; set; }

        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid waiver amount")]
        [JsonProperty("waiveramount")]
        public decimal WAIVER_AMOUNT { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        [JsonProperty("Cur_Date")]
        public string Cur_Date { get; set; }



    }
}
