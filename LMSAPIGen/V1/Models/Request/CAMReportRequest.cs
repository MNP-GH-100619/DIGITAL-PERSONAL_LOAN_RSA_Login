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
   
    public class CAMReportRequest
    {
        #region Declaration

        //[Required(ErrorMessage = "Loan ID is required")]
        [JsonProperty("LoanID")]
        public string LoanId { get; set; }

        #endregion

    }

}
