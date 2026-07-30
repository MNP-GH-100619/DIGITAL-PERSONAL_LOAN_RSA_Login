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
   
    public class DisbursementDetailsRequest
    {
        #region Declaration


        //[Required(ErrorMessage = "From Date is required")]
        [JsonProperty("FromDate")]
        public DateTime FROM_DATE { get; set; }

        //[Required(ErrorMessage = "To Date is required")]
        [JsonProperty("ToDate")]
        public DateTime TO_DATE { get; set; }

        [JsonProperty("flag")]
        public int flag { get; set; }


        
        #endregion

    }

}
