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
    public class InstallmentRequest
    {
        public DateTime getDate;
    }

    //----------------------------create ach debit ---------------------------------

    public class CreateACHDebitRequest
    {
        public int amount { get; set; }
        public string mandate { get; set; }
    }


    //-----------------------------get payment modes---------------------------------
    public class GeneralRequests
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

       //// [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }

        //[Required(ErrorMessage = "flag is required")]
        public int flag { get; set; }

    }

    public class CommonMasterRequests
    {
       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
       // [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.CommonDataType)]
      //  [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.CommonDataType)]

        [JsonProperty("CommonDataTypeID")]
        public string COMMON_DATA_TYPE_ID { get; set; }



    }

    public class FirmRequests
    {
       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        [JsonProperty("ProductID")]
        public int ProductID { get; set; }
    }


    //-----------------------------------------------AddInstCollection--------------------------------------
    public class CollectionRequest
    {
        #region Declaration
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

       // [Required(ErrorMessage = "Loan ID is required")]
        // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public int LOAN_ID { get; set; }


       // [Required(ErrorMessage = "Collection Amount is required")]
        // [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Collection Amount")]
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }

       // [Required(ErrorMessage = "Payment details is required")]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
        //[StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }

        public string presented_id { get; set; }
        public DateTime presented_date { get; set; }
        public DateTime due_date { get; set; }
        public string enter_by { get; set; }
        public string sponser_bank { get; set; }
        public string utility_code { get; set; }

        #endregion

    }

    //*************************************check bounce************************************
    //----------------------------------get loan data--------------------------------------------
    public class LoanSearchRequests
    {
        [JsonProperty("SearchType")]
        public string SEARCH_TYPE { get; set; }
        [JsonProperty("SearchData")]
        public string SEARCH_DATA { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]

        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


    }
    public class SubAccountSearchRequests
    {
       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
      //  [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int Firm_ID { get; set; }

        //   [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
       // [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("BranchID")]
        public int Branch_ID { get; set; }


       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.AccountNo)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.AccountNo)]

        [JsonProperty("AccountNo")]
        public int Account_No { get; set; }

    }

    //--------------------------------------instrument realisation---------------------------------------
    public class InstrumentRealisationRequests
    {
        #region Declaration
       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
       // [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]

        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }

       //// [Required(ErrorMessage = "Module id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid module id")]

        [JsonProperty("moduleID")]
        public int MODULE_ID { get; set; }


       // [Required(ErrorMessage = "Loan details is required")]
        [JsonProperty("LoanDetails")]
        public string LOAN_DETAILS { get; set; }

       // [Required(ErrorMessage = "User Id is required")]
        [JsonProperty("UserID")]
        public string USER_ID { get; set; }
        #endregion

    }
    public class GetMandateIDRequest
    {
        [JsonProperty("LoanNo")]
        public string LoanNo { get; set; }
    }
}
