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
   
    public class LoanGetDataRequest
    {
        #region Declaration


       // [Required(ErrorMessage = "Loan ID is required")]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid Loan ID")]
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }

        [Required(ErrorMessage = "Type ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1,5, ErrorMessage = "Please use valid type id")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }

        #endregion

    }

}
