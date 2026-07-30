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
   
    public class TopupRequest
    {
        #region Declaration
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        //[Required(ErrorMessage = "Loan ID is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid loan id")]      
        [JsonProperty("LoanID")]
        public int LOAN_ID { get; set; }


        //[Required(ErrorMessage = "Topup Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Topup Amount")]
        [JsonProperty("TopupAmount")]
        public decimal TOPUP_AMOUNT { get; set; }

        //[Required(ErrorMessage = "Scheme ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme id")]
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }



        //[Required(ErrorMessage = "Tenure is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid tenure")]
        [JsonProperty("Tenure")]
        public int TENURE { get; set; }

        //[Required(ErrorMessage = "Scheme details is required")]
      //  [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Scheme details")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeDtls")]
        public string SCHEME_DTLS { get; set; }

        #endregion

    }

}
