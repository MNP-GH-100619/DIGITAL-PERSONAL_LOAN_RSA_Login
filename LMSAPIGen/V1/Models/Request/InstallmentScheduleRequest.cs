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
   
    public class InstallmentScheduleRequest
    {
        #region Declaration
        //[Required(ErrorMessage = "ROI is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid ROI")]
        [JsonProperty("ROI")]
        public string ROI { get; set; }

        //[Required(ErrorMessage = "Loan Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Loan Amount")]
        [JsonProperty("LoanAmt")]
        public string LOAN_AMT { get; set; }

        //[Required(ErrorMessage = "Scheme ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme id")]
        [JsonProperty("SchemeID")]
        public string SCHEME_ID { get; set; }

        //[Required(ErrorMessage = "Tenure details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Tenure details")]
        //[StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("TenureDtls")]
        public string TENURE_DTLS { get; set; }



      //  [Required(ErrorMessage = "Tenure is required")]
       // [RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
        [JsonProperty("Tenure")]
        public string TENURE { get; set; }
        #endregion

    }
    public class getDetailsForAgreementRequest
    {
      //  [Required(ErrorMessage = "Loan Amount is required")]
      //  [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Loan Amount")]
        [JsonProperty("LoanAmt")]
        public string LOAN_AMT { get; set; }
        public string TENURE { get; set; }
      //  [Required(ErrorMessage = "ROI is required")]
       // [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid ROI")]
        [JsonProperty("ROI")]
        public string ROI { get; set; }
        [JsonProperty("Customerid")]
        public string customerid { get; set; }
    }

}
