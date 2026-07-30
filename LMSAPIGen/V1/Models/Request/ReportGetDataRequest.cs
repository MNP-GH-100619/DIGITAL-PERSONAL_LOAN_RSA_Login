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
    public class ReportGetDataRequest
    {
    }
    public class DueListrequest
    {
        //[Required(ErrorMessage = "Branch ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid Branch ID")]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

       // [Required(ErrorMessage = "From Date is required")]
        [JsonProperty("FromDate")]
        public string FROM_DATE { get; set; }

       // [Required(ErrorMessage = "To Date is required")]
        [JsonProperty("ToDate")]
        public string TO_DATE { get; set; }

        [JsonProperty("ProductId")]
        public int productId { get; set; }
    }

    public class CustomerOutstandingListrequest
    {
        //[Required(ErrorMessage = "Branch ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = "Please use valid Branch ID")]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

       // [Required(ErrorMessage = "Date is required")]
        [JsonProperty("fromDate")]
        public string FromDATE { get; set; }       

        [JsonProperty("ProductId")]
        public int productId { get; set; }
    }
    public class DisbursementReportrequest
    {

       // [Required(ErrorMessage = "From Date is required")]
        [JsonProperty("FromDate")]
        public string FROM_DATE { get; set; }

       // [Required(ErrorMessage = "To Date is required")]
        [JsonProperty("ToDate")]
        public string TO_DATE { get; set; }

        [JsonProperty("Typeid")]
        public int Typeid { get; set; }


    }
    public class WeeklyReturnReportrequest
    {

       // [Required(ErrorMessage = "From Date is required")]
        [JsonProperty("FromDate")]
        public string FROM_DATE { get; set; }




    }

    public class ArbitrationReportrequest
    {
        [JsonProperty("ProductId")]
        public int productId { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        //[Required(ErrorMessage = "Loan No is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid loan no")]
        [JsonProperty("LoanNo")]
        public string LOAN_NO { get; set; }


    }
}
