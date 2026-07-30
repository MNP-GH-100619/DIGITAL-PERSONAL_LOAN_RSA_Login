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
   
    public class PayuLogRequest
    {
        #region Declaration

        //[Required(ErrorMessage = "Loan ID is required")]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public int LOAN_ID { get; set; }

        //[JsonProperty("TraDt")]
        ////   [JsonConverter(typeof(DateFormatConverter), "dd-MM-yyyy")]
        //public DateTime TRA_DT { get; set; }

        //[Required(ErrorMessage = "Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Amount")]
        [JsonProperty("Amount")]
        public decimal AMOUNT { get; set; }


        //[Required(ErrorMessage = "Status ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1,2, ErrorMessage = "Please use valid status id")]
        //[JsonProperty("Status")]
        //public int STATUS { get; set; }


        //[JsonProperty("TraStartTime")]
        ////   [JsonConverter(typeof(DateFormatConverter), "dd-MM-yyyy")]
        //public DateTime TRA_START_TIME { get; set; }


        //[JsonProperty("TraEndTime")]
        ////   [JsonConverter(typeof(DateFormatConverter), "dd-MM-yyyy")]
        //public DateTime TRA_END_TIME { get; set; }


        //[Required(ErrorMessage = "Order ID is required")]
        //[StringLength(20, ErrorMessage = Invalid.validName)]
        [JsonProperty("OrderID")]
        public string ORDER_ID { get; set; }

        //[Required(ErrorMessage = "Payu Transaction ID is required")]
        //[StringLength(20, ErrorMessage = Invalid.validName)]
        [JsonProperty("PayuTraID")]
        public string PAYU_TRA_ID { get; set; }
        [JsonProperty("GST")]
       // [Required(ErrorMessage = " GST is required")]
        public long gst { get; set; }

        [JsonProperty("Cess")]
       // [Required(ErrorMessage = " Cess is required")]
        public long cess { get; set; }

        [JsonProperty("PayAmount")]
       // [Required(ErrorMessage = " PayAmount is required")]
        public long payamt { get; set; }

        [JsonProperty("PaymentMode")]
        //[Required(ErrorMessage = " PaymentMode is required")]
        public int paymentmode { get; set; }
        #endregion

    }

    public class defaultparam
    {
        public int flag { get; set; }
    }

    public class LoanIdrequest
    {
       public string loanID { get; set; }
    }

    public class PayuTransIdRequest
    {
        public string payu_transId { get; set; }
    }
}
