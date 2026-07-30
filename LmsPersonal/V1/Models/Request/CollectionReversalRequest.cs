using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.Models.Request
{
    public class CollectionReversalRequest
    {
        #region Declaration
        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        [Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.branchID)]
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }

        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.Product)]
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }


        [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.LoanNo)]
        [StringLength(25, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }


       // [Required(ErrorMessage = "Transaction Id is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid transaction id")]
       // [JsonProperty("TransID")]
        public int TRANS_ID { get; set; }

        [Required(ErrorMessage = "Transaction date is required")]
        [JsonProperty("TransDate")]
        public DateTime TRANS_DATE { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid amount")]
        [JsonProperty("TransAmt")]
        public decimal TRANS_AMT { get; set; }


        [Required(ErrorMessage = "Enterd By is required")]
        [JsonProperty("EnteredBy")]
        public string ENTERED_BY { get; set; }

        [Required(ErrorMessage = "Remarks Id is required")]
        [JsonProperty("Remark_ID")]
        public int REMARKS_ID { get; set; }

        //  [Required(ErrorMessage = "Remarks text is required")]
        [JsonProperty("Remark_Text")]
        public string REMARKS_TEXT { get; set; }
        #endregion

    }
    public class collectionReversalDocUploadRequest
    {
        public string loan_id { get; set; }
        public int trans_id { get; set; }
        public string attachment { get; set; }
        public string USERID { get; set; }
        public string ATTACHEMENTNAME { get; set; }
        public string ATTACHEMENT_EXT { get; set; }
        public string ATTACHEMENT_TYPE { get; set; }
        public string REQUESTED_NAME { get; set; }



    }
    public class GetcollectionReversalDocUploadRequest
    {
        public string loan_id { get; set; }
        public string trans_id { get; set; }
        //public string attachment { get; set; }
        //public string USERID { get; set; }
        //public string ATTACHEMENTNAME { get; set; }
        //public string ATTACHEMENT_EXT { get; set; }
        //public string ATTACHEMENT_TYPE { get; set; }
        //public string REQUESTED_NAME { get; set; }
        ////  public string attachment { get; set; }


    }
}
