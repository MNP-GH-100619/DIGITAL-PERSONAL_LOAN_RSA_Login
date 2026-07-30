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
    public class CollRequestDataRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public string Product_ID { get; set; }


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("BranchID")]
        public string BRANCH_ID { get; set; }

        //[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "Please use valid enter by")]
        public string UserId { get; set; }
        public string FunctionID { get; set; }

    }
    public class CollReversalApprovalRequest
    {
        //#region Declaration
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        //[StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


        // [Required(ErrorMessage = "Request Id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid request id")]
        [JsonProperty("ReqID")]
        public int REQ_ID { get; set; }

        //[Required(ErrorMessage = "Approve status is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, 1, ErrorMessage = "Please use valid status")]
        [JsonProperty("ApproveStatus")]
        public int APPROVE_STATUS { get; set; }

        //[Required(ErrorMessage = "Enterd By is required")]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        // [Required(ErrorMessage = "Remark ID is required")]
        // [JsonProperty("Approved_remark_id")]
        public string APPROVED_REMARK_ID { get; set; }

        // [Required(ErrorMessage = "Remark Text is required")]
        [JsonProperty("Approved_remark_text")]
        public string APPROVED_REMARKS_TEXT { get; set; }
    }
}

