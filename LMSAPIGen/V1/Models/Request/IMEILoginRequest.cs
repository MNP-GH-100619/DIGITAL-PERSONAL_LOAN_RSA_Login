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
   
    public class IMEILoginRequest
    {
        #region Declaration
        //[Required(ErrorMessage = "IMEI No is required")]
       // [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid IMEI No")]
        [JsonProperty("IMEINo")]
        public string IMEI_NO { get; set; }

       // [Required(ErrorMessage = "MAC Address is required")]
       // [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
        //[RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid MAC Address")]
        [JsonProperty("MacAddress")]
        public string MAC_ADDRESS { get; set; }

     //   [Required(ErrorMessage = "IP Address is required")]
       // [StringLength(Constants.Ints.nameLength, ErrorMessage = Invalid.validName)]
       // [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid IP Address")]
        [JsonProperty("IPAddress")]
        public string IP_ADDRESS { get; set; }

        //[Required(ErrorMessage = "Customer ID is required")]
       // [StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

       // [Required(ErrorMessage = "Transaction type is required")]
       // [StringLength(50, ErrorMessage = Invalid.validName)]
        [JsonProperty("TranType")]
        public string TRAN_TYPE { get; set; }
        #endregion

    }

}
