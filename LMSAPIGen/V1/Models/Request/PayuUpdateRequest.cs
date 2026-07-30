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
   
    public class PayuUpdateRequest
    {
        #region Declaration
       
        //[Required(ErrorMessage = "Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Amount")]
        [JsonProperty("TranAmt")]
        public decimal TRAN_AMT { get; set; }


        //[Required(ErrorMessage = "Tenure details is required")]
        //[StringLength(100, ErrorMessage = Invalid.validName)]
        [JsonProperty("PayuTraID")]
        public string PAYU_TRA_ID { get; set; }

        #endregion

    }

}
