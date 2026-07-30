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
   
    public class WhatsappRequest
    {
        #region Declaration


        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        [JsonProperty("PhoneNo")]
        //[StringLength(Constants.Ints.mobileNumberLength, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.numberFormat, ErrorMessage = "Please use valid phone no")]
        public string PHONENO { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("AgreeStatus")]
        public int AGREE_STATUS { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.status)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = Invalid.Status)]
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }


        #endregion

    }

    public class getCustDataRequest
    {



        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("custID")]
        public string custID { get; set; }

        [JsonProperty("flag")]
        public string flag { get; set; }
      
    }

    public class getCustDataRequest1
    {



        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("custID")]
        public string custID { get; set; }

        [JsonProperty("flag")]
        public int flag { get; set; }

    }

    public class getCustDetailsRequest
    {
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("custID")]
        public string custID { get; set; }
    }

}
