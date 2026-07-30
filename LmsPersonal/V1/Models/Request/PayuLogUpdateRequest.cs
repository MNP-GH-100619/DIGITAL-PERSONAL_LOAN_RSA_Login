using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{

    public class PayuLogUpdateRequest
    {
        #region Declaration



        [Required(ErrorMessage = "Payu Transaction ID is required")]
        [StringLength(20, ErrorMessage = Invalid.validName)]
        [JsonProperty("PayuTraID")]
        public string PAYU_TRA_ID { get; set; }

        [Required(ErrorMessage = "Status ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, 2, ErrorMessage = "Please use valid status id")]
        [JsonProperty("Status")]
        public int STATUS { get; set; }
        #endregion

    }

    public class PayuTransIdRequest
    {
        public string payu_transId { get; set; }
    }

    public class defaultparam
    {
        public int flag { get; set; }
    }
    public class LoanIdrequest
    {
        public string loanID { get; set; }
    }
}
