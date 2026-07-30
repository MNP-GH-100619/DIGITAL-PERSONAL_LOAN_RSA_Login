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
    public class CalculateInsuranceRequest
    {
        #region Declaration


        //[Required(ErrorMessage = "Loan Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Loan Amount")]
        [JsonProperty("LoanAmt")]
        public decimal LOAN_AMT { get; set; }



        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustomerID")]
        public string CustomerId { get; set; }


        //[Required(ErrorMessage = "Tenure is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }

        //[Required(ErrorMessage = "Date of Birth is required")]
        [JsonProperty("DOB")]
        public DateTime DOB { get; set; }


        #endregion
    }

    public class GetSchemeRequest
    {
        #region Declaration



        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustomerID")]
        public string CustomerId { get; set; }


        //[Required(ErrorMessage = "Tenure is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = Invalid.tenure)]
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }


        [JsonProperty("OtherDtls")]
        public string OtherDtls { get; set; }


        #endregion
    }
}
