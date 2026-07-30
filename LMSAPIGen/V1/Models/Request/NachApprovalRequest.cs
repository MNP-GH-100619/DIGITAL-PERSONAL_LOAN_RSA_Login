using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class NachApprovalRequest
    {
      //  [Required(ErrorMessage = "Applicationid is required")]
        public string Applicationid { get; set; }
    }
    public class NachApprovalUpdateRequest
    {
      //  [Required(ErrorMessage = "Application Id is required")]
        public string Applicationid { get; set; }

       // [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
    }
    public class NachApprovalLoad
    {

       // [Required(ErrorMessage = "Status is required")]
        public string Status { get; set; }
    }
    public class NachresendRequest
    {
        #region Declaration
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        //[Required(ErrorMessage = "Loan Amount is required")]
        // [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Loan Amount")]
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }

        // [Required(ErrorMessage = "Scheme ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme id")]
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }

        //[Required(ErrorMessage = "Interest Rate is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Interest Rate")]
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }

        //[Required(ErrorMessage = "Scheme details is required")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeDtls")]
        public string SCHEME_DTLS { get; set; }

        // [Required(ErrorMessage = "Payment details is required")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTL { get; set; }

        // [Required(ErrorMessage = "Type ID is required")]
        // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid type id")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }
        #endregion

    }
}
