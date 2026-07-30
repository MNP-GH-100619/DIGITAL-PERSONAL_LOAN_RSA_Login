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
   
    public class ApplicationDetailsGetRequest
    {
        #region Declaration

        //[Required(ErrorMessage = "Scheme details is required")]
      //  [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Scheme details")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeDtls")]
        public string SCHEME_DTLS { get; set; }

        //[Required(ErrorMessage = "Requested Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid requested amount")]
        [JsonProperty("AmountReq")]
        public decimal AMOUNT_REQ { get; set; }

        //[Required(ErrorMessage = "Interest Rate is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Interest Rate")]
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }

        //[Required(ErrorMessage = "Scheme ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme id")]
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }


        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

      
        #endregion

    }

}
